#!/usr/bin/env python3
"""Mağaza ekran görüntülerini App Store Connect'teki düzenlenebilir sürüme dil dil yükler.

2026-12-16 (yasin: "appstoreconnect api ile bağlı yeni ssleri de her dil için doğru görselleri ekle yeni sürüm
için ama review e gönderme"). Kaynak: store_listing/gorsel/<dil>/{6.9,6.5}/01..07.jpg.
  6.9 (1320x2868) -> APP_IPHONE_67, 6.5 (1284x2778) -> APP_IPHONE_65.
Her dilin bu iki setindeki eski görseller silinir, yenileri sırayla yüklenir. Başka setlere (iPad, 6.1 ...),
metinlere ve sürüm durumuna DOKUNMAZ. İncelemeye GÖNDERMEZ (reviewSubmissions çağrısı yok).
App Store'da olmayan dil eklenmez, yalnız raporlanır.

Ortam: ASC_KEY_ID, ASC_ISSUER_ID, ASC_KEY_CONTENT, ASC_APP_ID, SURUM (örn. 1.0.2), SADECE (isteğe bağlı,
virgüllü ASC dil kodları; boşsa hepsi).
--kuru: yalnız okur ve ne yapacağını yazar.
"""
import argparse
import hashlib
import os
import sys
import time
from pathlib import Path

import jwt  # PyJWT
import requests

API = "https://api.appstoreconnect.apple.com"
KOK = Path(__file__).resolve().parents[2]
GORSEL = KOK / "store_listing" / "gorsel"
BOYUT = {"6.9": ("APP_IPHONE_67", (1320, 2868)), "6.5": ("APP_IPHONE_65", (1284, 2778))}
# Eski 6.1 seti (1.0 görselleri) kalırsa 6.1" iPhone'larda eski kareler görünür; boşalınca Apple 6.9/6.5'i küçültür.
ESKI_SIL = {"APP_IPHONE_61"}
DUZENLENEBILIR = {"PREPARE_FOR_SUBMISSION", "DEVELOPER_REJECTED", "REJECTED", "METADATA_REJECTED",
                  "INVALID_BINARY"}


def durum_of(s):
    at = s["attributes"]
    return at.get("appVersionState") or at.get("appStoreState")


def klasor(locale):
    """ASC dil kodu -> store_listing/gorsel klasörü (yoksa None)."""
    if (GORSEL / locale).is_dir():
        return locale
    kisa = locale.split("-")[0]
    if kisa == "zh":
        return "zh-Hant" if locale in ("zh-Hant", "zh-HK", "zh-TW") else None
    return kisa if (GORSEL / kisa).is_dir() else None


class Asc:
    def __init__(self):
        self._tok, self._exp = None, 0
        self.s = requests.Session()

    def _token(self):
        if time.time() > self._exp - 60:
            simdi = int(time.time())
            self._exp = simdi + 15 * 60
            self._tok = jwt.encode(
                {"iss": os.environ["ASC_ISSUER_ID"], "iat": simdi, "exp": self._exp, "aud": "appstoreconnect-v1"},
                os.environ["ASC_KEY_CONTENT"], algorithm="ES256",
                headers={"kid": os.environ["ASC_KEY_ID"], "typ": "JWT"})
        return self._tok

    def istek(self, yontem, yol, govde=None, izin=(200, 201, 204)):
        for deneme in range(4):
            r = self.s.request(yontem, API + yol, json=govde, headers={"Authorization": "Bearer " + self._token()})
            if r.status_code in (429, 500, 502, 503) and deneme < 3:
                time.sleep(5 * (deneme + 1))
                continue
            break
        if r.status_code not in izin:
            raise SystemExit(f"{yontem} {yol} -> {r.status_code}\n{r.text[:20000]}")
        return r.json() if r.content else {}

    def hepsi(self, yol):
        veri, sonraki = [], yol
        while sonraki:
            j = self.istek("GET", sonraki)
            veri += j.get("data", [])
            n = j.get("links", {}).get("next")
            sonraki = n[len(API):] if n else None
        return veri


def yukle(asc, set_id, dosya):
    b = dosya.read_bytes()
    j = asc.istek("POST", "/v1/appScreenshots", {"data": {"type": "appScreenshots",
        "attributes": {"fileName": dosya.name, "fileSize": len(b)},
        "relationships": {"appScreenshotSet": {"data": {"type": "appScreenshotSets", "id": set_id}}}}})
    sid = j["data"]["id"]
    for op in j["data"]["attributes"].get("uploadOperations") or []:
        bas, uz = op["offset"], op["length"]
        h = {x["name"]: x["value"] for x in op.get("requestHeaders", [])}
        r = requests.request(op["method"], op["url"], data=b[bas:bas + uz], headers=h)
        if r.status_code >= 300:
            raise SystemExit(f"parça yüklenemedi ({dosya}): {r.status_code}")
    asc.istek("PATCH", f"/v1/appScreenshots/{sid}", {"data": {"type": "appScreenshots", "id": sid,
        "attributes": {"uploaded": True, "sourceFileChecksum": hashlib.md5(b).hexdigest()}}})
    return sid


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    a = ap.parse_args()
    surum = os.environ.get("SURUM", "").strip()
    uyg = os.environ["ASC_APP_ID"]

    # Yerel dosyaları baştan doğrula: her dil x boy için 7 kare, doğru piksel.
    from PIL import Image
    yerel = {}
    for d in sorted(p.name for p in GORSEL.iterdir() if p.is_dir()):
        for boy, (_, olcu) in BOYUT.items():
            fl = sorted((GORSEL / d / boy).glob("*.jpg"))
            assert len(fl) == 7, f"{d}/{boy}: {len(fl)} kare"
            for f in fl:
                assert Image.open(f).size == olcu, f"{f}: {Image.open(f).size} != {olcu}"
            yerel[(d, boy)] = fl
    print(f"Yerel: {len({d for d, _ in yerel})} dil x 2 boy x 7 kare doğrulandı")

    asc = Asc()
    surumler = asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
    for s in surumler:
        at = s["attributes"]
        print(f"Sürüm {at['versionString']}: {at.get('appStoreState') or at.get('appVersionState')}")
    hedef = [s for s in surumler if s["attributes"]["versionString"] == surum] if surum else \
        [s for s in surumler if durum_of(s) in DUZENLENEBILIR]
    if not hedef:
        acik = [s for s in surumler if durum_of(s) in DUZENLENEBILIR]
        if not surum or acik:
            raise SystemExit(f"{surum or 'Sürüm'} bulunamadı; açık sürüm: "
                             f"{[s['attributes']['versionString'] for s in acik]}. Yüklenmedi.")
        if a.kuru:
            # Plan için yayındaki son sürümün dilleri gösterilir; yeni sürüm bunları kopyalar.
            print(f"[kuru] {surum} sürüm kaydı yok, açılacak (MANUAL yayın, not ve build'e dokunmadan)")
            v = surumler[0]
        else:
            v = asc.istek("POST", "/v1/appStoreVersions", {"data": {"type": "appStoreVersions",
                "attributes": {"platform": "IOS", "versionString": surum, "releaseType": "MANUAL"},
                "relationships": {"app": {"data": {"type": "apps", "id": uyg}}}}})["data"]
            print(f"{surum} sürüm kaydı açıldı (gönderilmedi)")
            time.sleep(15)  # ASC önceki sürümün dillerini ve görsellerini kopyalıyor
    else:
        v = hedef[0]
    durum = durum_of(v)
    print(f"Hedef: {v['attributes']['versionString']} ({durum})")
    if durum not in DUZENLENEBILIR and not a.kuru:
        raise SystemExit(f"Sürüm durumu {durum}: görseller değiştirilemez, dokunulmadı.")

    loklar = asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")
    asc_diller = {}
    for lok in loklar:
        asc_diller[lok["attributes"]["locale"]] = lok
    print("ASC dilleri:", ", ".join(sorted(asc_diller)))
    eslenen = set()
    ozet = []
    sadece = {x.strip() for x in os.environ.get("SADECE", "").split(",") if x.strip()}
    # örn. "5" ya da "1,6": yalnız o sıralardaki kareler değişir (2026-12-27: virgüllü liste), diğerleri ve sıra aynı kalır
    kareler = [x.strip() for x in os.environ.get("SADECE_KARE", "").split(",") if x.strip()]
    kare = ",".join(kareler)
    hata_kare = []
    for loc, lok in sorted(asc_diller.items()):
        if sadece and loc not in sadece:
            print(f"  {loc}: SADECE listesinde yok, dokunulmadı")
            eslenen.add(klasor(loc))
            continue
        d = klasor(loc)
        setler = {s["attributes"]["screenshotDisplayType"]: s for s in
                  asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/appScreenshotSets?limit=50")}
        digerleri = {t: len(asc.hepsi(f"/v1/appScreenshotSets/{s['id']}/appScreenshots?limit=50"))
                     for t, s in setler.items() if t not in {x for x, _ in BOYUT.values()}}
        if digerleri:
            print(f"  {loc}: dokunulmayan setler {digerleri}")
        if d and not kare:
            for t_ in ESKI_SIL & set(setler):
                print(f"  {loc}: eski {t_} seti siliniyor ({digerleri.get(t_)} kare)")
                if not a.kuru:
                    asc.istek("DELETE", f"/v1/appScreenshotSets/{setler[t_]['id']}")
        if not d:
            print(f"  {loc}: store_listing/gorsel'de karşılığı yok, ATLANDI")
            ozet.append((loc, None, digerleri))
            continue
        eslenen.add(d)
        for boy, (tip, _) in BOYUT.items():
            s = setler.get(tip)
            eski = asc.hepsi(f"/v1/appScreenshotSets/{s['id']}/appScreenshots?limit=50") if s else []
            if kare:
                for kare in kareler:
                    eski = asc.hepsi(f"/v1/appScreenshotSets/{s['id']}/appScreenshots?limit=50") if s else []
                    # 2026-12-18 (yasin: "9 dilde yükle"): yalnız bu sıradaki kare değişir, diğerleri ve sıra aynı kalır.
                    i = int(kare) - 1
                    if (len(eski) == 8 and (eski[7]["attributes"].get("fileName") or "").startswith(kare.zfill(2))
                            and (eski[i]["attributes"].get("fileName") or "").startswith(kare.zfill(2))):
                        # Yarıda kalan önceki koşudan sona eklenmiş kare: sil, sonra normal yola devam et
                        print(f"  {loc} <- {d}/{boy} ({tip}): önceki koşudan sonda kalan kare bulundu"
                              + (" (silinecek)" if a.kuru else ", siliniyor"))
                        if not a.kuru:
                            asc.istek("DELETE", f"/v1/appScreenshots/{eski[7]['id']}")
                        eski = eski[:7]
                    if len(eski) != 7:
                        print(f"  {loc} <- {d}/{boy} ({tip}): sette {len(eski)} kare var, 7 bekleniyordu, ATLANDI")
                        hata_kare.append(f"{loc}/{boy}")
                        continue
                    ad = eski[i]["attributes"].get("fileName") or ""
                    if not ad.startswith(kare.zfill(2)) or not yerel[(d, boy)][i].name.startswith(kare.zfill(2)):
                        print(f"  {loc} <- {d}/{boy} ({tip}): {kare}. sıradaki kare '{ad}', beklenen değil, ATLANDI")
                        hata_kare.append(f"{loc}/{boy}")
                        continue
                    print(f"  {loc} <- {d}/{boy} ({tip}): {kare}. kare değişecek "
                          f"(eski {eski[i]['attributes'].get('fileName')} -> {yerel[(d, boy)][i].name})")
                    if a.kuru:
                        continue
                    yeni = yukle(asc, s["id"], yerel[(d, boy)][i])
                    # Sıralama isteği setteki kareleri ekleyip çıkaramaz (409): önce 8 kareyi yeni sırasıyla diz
                    # (yeni kare i. sırada, eskisi en sonda), sonra eskisini sil.
                    idler = [e["id"] for e in eski]
                    idler = idler[:i] + [yeni] + idler[i + 1:] + [idler[i]]
                    asc.istek("PATCH", f"/v1/appScreenshotSets/{s['id']}/relationships/appScreenshots",
                              {"data": [{"type": "appScreenshots", "id": x} for x in idler]})
                    asc.istek("DELETE", f"/v1/appScreenshots/{eski[i]['id']}")
                    continue
                kare = ",".join(kareler)
                continue
            print(f"  {loc} <- {d}/{boy} ({tip}): eski {len(eski)} silinecek, 7 yüklenecek")
            if a.kuru:
                continue
            if not s:
                s = asc.istek("POST", "/v1/appScreenshotSets", {"data": {"type": "appScreenshotSets",
                    "attributes": {"screenshotDisplayType": tip},
                    "relationships": {"appStoreVersionLocalization": {"data": {
                        "type": "appStoreVersionLocalizations", "id": lok["id"]}}}}})["data"]
            for e in eski:
                asc.istek("DELETE", f"/v1/appScreenshots/{e['id']}")
            idler = [yukle(asc, s["id"], f) for f in yerel[(d, boy)]]
            asc.istek("PATCH", f"/v1/appScreenshotSets/{s['id']}/relationships/appScreenshots",
                      {"data": [{"type": "appScreenshots", "id": i} for i in idler]})
        ozet.append((loc, d, digerleri))

    eksik = sorted({d for d, _ in yerel} - eslenen)
    if eksik:
        print("App Store'da dili olmayan görsel klasörleri (dil eklenmedi):", ", ".join(eksik))

    # Doğrulama: işleme bitene kadar bekle, her set için sayı ve durum.
    print("\nDoğrulama:")
    son = time.time() + (0 if a.kuru else 600)
    hata = False
    for loc, d, digerleri in ozet:
        lok = asc_diller[loc]
        setler = {s["attributes"]["screenshotDisplayType"]: s for s in
                  asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/appScreenshotSets?limit=50")}
        parca = []
        for boy, (tip, _) in BOYUT.items():
            s = setler.get(tip)
            while True:
                ss = asc.hepsi(f"/v1/appScreenshotSets/{s['id']}/appScreenshots?limit=50") if s else []
                st = [((x["attributes"].get("assetDeliveryState") or {}).get("state")) for x in ss]
                if a.kuru or all(x == "COMPLETE" for x in st) or any(x == "FAILED" for x in st) or time.time() > son:
                    break
                time.sleep(10)
            adlar = [x["attributes"].get("fileName") for x in ss]
            tamam = sum(x == "COMPLETE" for x in st)
            if not a.kuru and d and (len(ss) != 7 or tamam != 7):
                hata = True
            parca.append(f"{boy}: {len(ss)} ({tamam} işlendi) {','.join(n[:2] for n in adlar if n)}")
        print(f"  {loc} [{d or '-'}] " + " | ".join(parca) + (f" | diğer {digerleri}" if digerleri else ""))
    if hata_kare:
        print("Atlanan setler:", ", ".join(hata_kare))
        hata = True
    print("İncelemeye GÖNDERİLMEDİ.")
    return 1 if hata else 0


if __name__ == "__main__":
    sys.exit(main())
