#!/usr/bin/env python3
"""App Store önizleme videolarını (App Preview) düzenlenebilir sürümün dillerine ekler.

2026-12-19 (yasin: "ok her dil için ilgili videoyu ekle review kısmına"). Kaynak: ONIZLEME_KLASOR/A_<dil>.mp4
(886x1920, 30 sn, 30 fps), her dilin iPhone 6.9" (IPHONE_67) önizleme setine EKLENİR. Var olan önizlemeler
silinmez, yeri değişmez; sette 3 önizleme varsa ya da aynı adlı dosya zaten yüklüyse o dil atlanır.
Kapak karesi: POSTER (varsayılan 00:00:00:18, açılış smaçı). İncelemeye GÖNDERMEZ (reviewSubmissions yok).

Ortam: ASC_KEY_ID, ASC_ISSUER_ID, ASC_KEY_CONTENT, ASC_APP_ID, SURUM, SADECE (virgüllü ASC dil kodları),
ONIZLEME_KLASOR. --kuru: yalnız okur, var olan önizleme setlerini ve ne yapacağını yazar.
"""
import argparse
import hashlib
import os
import sys
import time
from pathlib import Path

import requests

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc, durum_of, DUZENLENEBILIR  # noqa: E402

TIP = "IPHONE_67"
DOSYA = {"tr": "A_tr.mp4", "en-US": "A_en.mp4", "da": "A_da.mp4", "id": "A_id.mp4", "ja": "A_ja.mp4",
         "ko": "A_ko.mp4", "ms": "A_ms.mp4", "th": "A_th.mp4", "zh-Hant": "A_zh-Hant.mp4"}


def ad_of(p):
    return p["attributes"].get("fileName") or ""


def durum(p):
    at = p["attributes"]
    return (at.get("videoDeliveryState") or at.get("assetDeliveryState") or {}).get("state", "?")


def main():
    ap = argparse.ArgumentParser(); ap.add_argument("--kuru", action="store_true"); a = ap.parse_args()
    surum = os.environ["SURUM"]; uyg = os.environ["ASC_APP_ID"]
    klasor = Path(os.environ["ONIZLEME_KLASOR"]); poster = os.environ.get("POSTER", "00:00:00:18")
    sadece = [x.strip() for x in os.environ.get("SADECE", "").split(",") if x.strip()]
    for loc in sadece:
        f = klasor / DOSYA[loc]
        assert f.is_file(), f"{f} yok"
    print(f"Yerel: {len(sadece)} video bulundu")

    asc = Asc()
    surumler = asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
    hedef = [s for s in surumler if s["attributes"]["versionString"] == surum]
    if not hedef or durum_of(hedef[0]) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} düzenlenebilir değil: {[durum_of(s) for s in hedef]}")
    v = hedef[0]; print(f"Hedef: {surum} ({durum_of(v)})")
    loklar = {l["attributes"]["locale"]: l for l in asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}
    print("ASC dilleri:", ", ".join(sorted(loklar)))

    yuklenen, atlanan = [], []
    for loc in sadece:
        lok = loklar.get(loc)
        if not lok:
            print(f"  {loc}: ASC'de bu dil yok, ATLANDI"); atlanan.append(loc); continue
        setler = {s["attributes"]["previewType"]: s for s in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/appPreviewSets?limit=50")}
        for tip, s in sorted(setler.items()):
            var = asc.hepsi(f"/v1/appPreviewSets/{s['id']}/appPreviews?limit=50")
            print(f"  {loc}: mevcut {tip}: {len(var)} önizleme {[ad_of(p) + ' ' + durum(p) for p in var]}")
        f = klasor / DOSYA[loc]
        s = setler.get(TIP)
        var = asc.hepsi(f"/v1/appPreviewSets/{s['id']}/appPreviews?limit=50") if s else []
        if any(ad_of(p) == f.name for p in var):
            print(f"  {loc}: {f.name} zaten yüklü, ATLANDI"); atlanan.append(loc); continue
        if len(var) >= 3:
            print(f"  {loc}: {TIP} setinde 3 önizleme var, yer yok, ATLANDI"); atlanan.append(loc); continue
        print(f"  {loc}: {f.name} ({f.stat().st_size // 1024 // 1024} MB) {TIP} setine {len(var) + 1}. önizleme olarak eklenecek")
        if a.kuru:
            continue
        if not s:
            s = asc.istek("POST", "/v1/appPreviewSets", {"data": {"type": "appPreviewSets", "attributes": {"previewType": TIP},
                "relationships": {"appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations", "id": lok["id"]}}}}})["data"]
        b = f.read_bytes()
        j = asc.istek("POST", "/v1/appPreviews", {"data": {"type": "appPreviews",
            "attributes": {"fileName": f.name, "fileSize": len(b), "mimeType": "video/mp4", "previewFrameTimeCode": poster},
            "relationships": {"appPreviewSet": {"data": {"type": "appPreviewSets", "id": s["id"]}}}}})
        pid = j["data"]["id"]
        for op in j["data"]["attributes"].get("uploadOperations") or []:
            bas, uz = op["offset"], op["length"]
            h = {x["name"]: x["value"] for x in op.get("requestHeaders", [])}
            for deneme in range(4):
                r = requests.request(op["method"], op["url"], data=b[bas:bas + uz], headers=h, timeout=300)
                if r.status_code < 300: break
                time.sleep(5 * (deneme + 1))
            if r.status_code >= 300:
                raise SystemExit(f"{loc}: parça yüklenemedi: {r.status_code}")
        asc.istek("PATCH", f"/v1/appPreviews/{pid}", {"data": {"type": "appPreviews", "id": pid,
            "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(b).hexdigest()}}})
        yuklenen.append((loc, pid))
        print(f"  {loc}: yüklendi ({pid})")

    if yuklenen:
        print("İşlenme bekleniyor (en çok 20 dk)...")
        son = time.time() + 20 * 60; kalan = dict(yuklenen)
        while kalan and time.time() < son:
            time.sleep(30)
            for loc, pid in list(kalan.items()):
                p = asc.istek("GET", f"/v1/appPreviews/{pid}")["data"]
                st = durum(p)
                if st in ("COMPLETE", "FAILED"):
                    hata = (p["attributes"].get("videoDeliveryState") or {}).get("errors") or ""
                    print(f"  {loc}: {st} {hata}"); kalan.pop(loc)
        for loc in kalan:
            print(f"  {loc}: hâlâ işleniyor (Apple tarafında sürüyor)")
    print("Özet: yüklenen", [l for l, _ in yuklenen], "atlanan", atlanan)
    print("İncelemeye GÖNDERİLMEDİ.")


if __name__ == "__main__":
    main()
