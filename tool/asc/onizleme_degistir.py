#!/usr/bin/env python3
"""App Store önizlemesini (App Preview) her dilde yenisiyle DEĞİŞTİRİR.

2026-12-20 (yasin: "Değiştir"): 18 Aralık'ta eklenen iPhone kurgusu A_<dil>.mp4, bulutta çekilen
A_<dil>_bulut.mp4 ile değiştirilir. Yalnız IPHONE_67 setindeki A_<dil>.mp4 adlı önizleme silinir; setteki öteki
önizlemeler (ör. tr/en'nin eski önizlemeleri) silinmez. Yeni video önce yüklenir, Apple işleyip COMPLETE dedikten
sonra eskisi silinir ve yeni video eskisinin sırasına konur. İşlenmezse eskisi yerinde kalır.
Kapak karesi: POSTER (varsayılan 00:00:00:18). İncelemeye GÖNDERMEZ (reviewSubmissions yok).

Ortam: onizleme.py ile aynı. --kuru: yalnız okur ve ne yapacağını yazar.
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
# 2026-12-28 (yasin: "Değiştir", v3 yeni müzikli kurgu): eski = A_<dil>_bulut.mp4, yeni = A_<dil>_v3.mp4
ESKI = os.environ.get("ESKI_EK", "")
YENI = os.environ.get("YENI_EK", "_bulut")
KOD = {"tr": "tr", "en-US": "en", "da": "da", "id": "id", "ja": "ja", "ko": "ko", "ms": "ms", "th": "th", "zh-Hant": "zh-Hant"}


def ad_of(p):
    return p["attributes"].get("fileName") or ""


def durum(p):
    at = p["attributes"]
    return (at.get("videoDeliveryState") or at.get("assetDeliveryState") or {}).get("state", "?")


def yukle(asc, set_id, f, poster):
    b = f.read_bytes()
    j = asc.istek("POST", "/v1/appPreviews", {"data": {"type": "appPreviews",
        "attributes": {"fileName": f.name, "fileSize": len(b), "mimeType": "video/mp4", "previewFrameTimeCode": poster},
        "relationships": {"appPreviewSet": {"data": {"type": "appPreviewSets", "id": set_id}}}}})
    pid = j["data"]["id"]
    for op in j["data"]["attributes"].get("uploadOperations") or []:
        bas, uz = op["offset"], op["length"]
        h = {x["name"]: x["value"] for x in op.get("requestHeaders", [])}
        for deneme in range(4):
            r = requests.request(op["method"], op["url"], data=b[bas:bas + uz], headers=h, timeout=300)
            if r.status_code < 300:
                break
            time.sleep(5 * (deneme + 1))
        if r.status_code >= 300:
            raise SystemExit(f"{f.name}: parça yüklenemedi: {r.status_code}")
    asc.istek("PATCH", f"/v1/appPreviews/{pid}", {"data": {"type": "appPreviews", "id": pid,
        "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(b).hexdigest()}}})
    return pid


def main():
    ap = argparse.ArgumentParser(); ap.add_argument("--kuru", action="store_true"); a = ap.parse_args()
    surum = os.environ["SURUM"]; uyg = os.environ["ASC_APP_ID"]
    klasor = Path(os.environ["ONIZLEME_KLASOR"]); poster = os.environ.get("POSTER", "00:00:00:18")
    sadece = [x.strip() for x in os.environ.get("SADECE", "").split(",") if x.strip()]
    for loc in sadece:
        assert (klasor / f"A_{KOD[loc]}{YENI}.mp4").is_file(), f"A_{KOD[loc]}{YENI}.mp4 yok"
    print(f"Yerel: {len(sadece)} yeni video bulundu")

    asc = Asc()
    hedef = [s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
             if s["attributes"]["versionString"] == surum]
    if not hedef or durum_of(hedef[0]) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} düzenlenebilir değil: {[durum_of(s) for s in hedef]}")
    v = hedef[0]; print(f"Hedef: {surum} ({durum_of(v)})")
    loklar = {l["attributes"]["locale"]: l for l in asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}

    is_ = {}   # loc -> (set_id, eski_id, sira, yeni_id)
    for loc in sadece:
        lok = loklar.get(loc)
        if not lok:
            print(f"  {loc}: ASC'de bu dil yok, ATLANDI"); continue
        setler = {s["attributes"]["previewType"]: s for s in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/appPreviewSets?limit=50")}
        s = setler.get(TIP)
        if not s:
            print(f"  {loc}: {TIP} seti yok, ATLANDI"); continue
        var = asc.hepsi(f"/v1/appPreviewSets/{s['id']}/appPreviews?limit=50")
        print(f"  {loc}: {TIP}: {[ad_of(p) + ' ' + durum(p) for p in var]}")
        eski_ad, yeni_ad = f"A_{KOD[loc]}{ESKI}.mp4", f"A_{KOD[loc]}{YENI}.mp4"
        eski = [i for i, p in enumerate(var) if ad_of(p) == eski_ad]
        yeni = [p for p in var if ad_of(p) == yeni_ad]
        sira = eski[0] if eski else len(var)
        eski_id = var[eski[0]]["id"] if eski else None
        if yeni:
            print(f"  {loc}: {yeni_ad} zaten yüklü, yalnız eskisi silinecek/sıralanacak")
            is_[loc] = (s["id"], eski_id, sira, yeni[0]["id"]); continue
        print(f"  {loc}: {yeni_ad} yüklenecek; {eski_ad if eski_id else 'eski yok'} işlendikten sonra silinecek, sıra {sira + 1}")
        if a.kuru:
            continue
        if len(var) >= 3 and eski_id:   # yer yoksa eskisini önce sil
            asc.istek("DELETE", f"/v1/appPreviews/{eski_id}"); print(f"  {loc}: yer açmak için eskisi önce silindi"); eski_id = None
        pid = yukle(asc, s["id"], klasor / yeni_ad, poster)
        print(f"  {loc}: yüklendi ({pid})")
        is_[loc] = (s["id"], eski_id, sira, pid)

    if a.kuru:
        print("KURU: hiçbir şey değişmedi."); return
    print("İşlenme bekleniyor (en çok 25 dk)...")
    son = time.time() + 25 * 60; bekle = dict(is_); biten = {}
    while bekle and time.time() < son:
        for loc, (_, _, _, pid) in list(bekle.items()):
            st = durum(asc.istek("GET", f"/v1/appPreviews/{pid}")["data"])
            if st in ("COMPLETE", "FAILED"):
                biten[loc] = st; bekle.pop(loc); print(f"  {loc}: {st}")
        if bekle:
            time.sleep(30)
    degisen, kalan = [], []
    for loc, (sid, eski_id, sira, pid) in is_.items():
        if biten.get(loc) != "COMPLETE":
            print(f"  {loc}: yeni video {biten.get(loc, 'işleniyor')}, eskisi YERİNDE bırakıldı"); kalan.append(loc); continue
        if eski_id:
            asc.istek("DELETE", f"/v1/appPreviews/{eski_id}")
        ids = [p["id"] for p in asc.hepsi(f"/v1/appPreviewSets/{sid}/appPreviews?limit=50") if p["id"] != pid]
        ids.insert(min(sira, len(ids)), pid)
        asc.istek("PATCH", f"/v1/appPreviewSets/{sid}/relationships/appPreviews",
                  {"data": [{"type": "appPreviews", "id": i} for i in ids]})
        son_hal = asc.hepsi(f"/v1/appPreviewSets/{sid}/appPreviews?limit=50")
        print(f"  {loc}: son hal {[ad_of(p) + ' ' + durum(p) for p in son_hal]}")
        degisen.append(loc)
    print("Özet: değişen", degisen, "eskisi kalan", kalan)
    print("İncelemeye GÖNDERİLMEDİ.")


if __name__ == "__main__":
    main()
