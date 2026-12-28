#!/usr/bin/env python3
"""1.0.2 sürümüne derleme bağlar, 9 dilde "Bu sürümde neler var" notunu ve inceleme notundaki reklam cümlesini girer.

2026-12-18 yasin "Bağla ve gir", 2026-12-19 "Backhand'li en yeni" (= 1.0.2 (279), ea113d1).
Ortam: ASC_*, SURUM, DERLEME (build numarası), SADECE (dil kodları). --kuru: yalnız okur.
İncelemeye GÖNDERMEZ (reviewSubmissions yok). Şifreleme beyanı gibi kutulara dokunmaz.
Günlük herkese açık repoda: inceleme notunun tamamı YAZDIRILMAZ, yalnız reklam satırının bulunup bulunmadığı.
"""
import argparse
import os
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc, durum_of, DUZENLENEBILIR  # noqa: E402

KLASOR = Path(__file__).resolve().parents[2] / "store_listing" / "whats_new_1.0.2"


def main():
    ap = argparse.ArgumentParser(); ap.add_argument("--kuru", action="store_true"); a = ap.parse_args()
    surum, derleme, uyg = os.environ["SURUM"], os.environ["DERLEME"], os.environ["ASC_APP_ID"]
    sadece = [x.strip() for x in os.environ["SADECE"].split(",") if x.strip()]
    notlar = {loc: (KLASOR / f"{loc}.txt").read_text().strip() for loc in sadece}
    ek = (KLASOR / "_inceleme_ek.txt").read_text().strip()   # 2026-12-27: notun sonuna eklenecek tek cümle
    print(f"Yerel: {len(notlar)} dil notu ({', '.join(f'{k} {len(v)}' for k, v in notlar.items())})")

    asc = Asc()
    surumler = asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
    v = next((s for s in surumler if s["attributes"]["versionString"] == surum), None)
    if not v or durum_of(v) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} düzenlenebilir değil")
    print(f"Hedef: {surum} ({durum_of(v)})")

    # Derleme (DERLEME=BEKLE: numara henüz yok, yalnız kuru koşuda atlanır)
    if derleme == "BEKLE":
        if not a.kuru:
            raise SystemExit("DERLEME numarası yok, hiçbir şey yazılmadı")
        print("Derleme: numara bekleniyor, atlandı")
    else:
        bl = asc.hepsi(f"/v1/builds?filter[app]={uyg}&filter[version]={derleme}&filter[preReleaseVersion.version]={surum}&limit=10")
        if len(bl) != 1:
            raise SystemExit(f"{surum} ({derleme}) için {len(bl)} derleme bulundu")
        b = bl[0]; at = b["attributes"]
        print(f"Derleme {surum} ({derleme}): {at.get('processingState')}, süresi doldu mu: {at.get('expired')}, "
              f"yüklenme {at.get('uploadedDate')}, şifreleme beyanı: {at.get('usesNonExemptEncryption')}")
        if at.get("processingState") != "VALID" or at.get("expired"):
            raise SystemExit("Derleme bağlanabilir değil")
        simdiki = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/relationships/build").get("data")
        print(f"Şu an bağlı derleme: {simdiki['id'] if simdiki else 'yok'}")
        if simdiki and simdiki["id"] == b["id"]:
            print("  Zaten bağlı")
        else:
            print(f"  {derleme} bağlanacak")
            if not a.kuru:
                asc.istek("PATCH", f"/v1/appStoreVersions/{v['id']}/relationships/build", {"data": {"type": "builds", "id": b["id"]}})
                print("  Bağlandı")


    # What's New
    loklar = {l["attributes"]["locale"]: l for l in asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}
    for loc in sadece:
        l = loklar.get(loc)
        if not l:
            print(f"  {loc}: ASC'de dil yok, ATLANDI"); continue
        once = (l["attributes"].get("whatsNew") or "").strip()
        if once == notlar[loc]:
            print(f"  {loc}: not zaten aynı"); continue
        print(f"  {loc}: not {'boş' if not once else str(len(once)) + ' karakter'} -> {len(notlar[loc])} karakter")
        if not a.kuru:
            asc.istek("PATCH", f"/v1/appStoreVersionLocalizations/{l['id']}", {"data": {"type": "appStoreVersionLocalizations",
                "id": l["id"], "attributes": {"whatsNew": notlar[loc]}}})
            son = (asc.istek("GET", f"/v1/appStoreVersionLocalizations/{l['id']}")["data"]["attributes"].get("whatsNew") or "").strip()
            print(f"  {loc}: girildi, geri okundu {'AYNI' if son == notlar[loc] else 'FARKLI'}")

    # İnceleme notu: yalnız sonuna EK cümlesi (2026-12-27, v3). Notun tamamı yazdırılmaz (depo herkese açık).
    rd = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/appStoreReviewDetail", izin=(200, 404))
    rd = rd.get("data") if rd else None
    if not rd:
        print("İnceleme ayrıntısı yok: ek girilmedi")
    else:
        at_ = rd["attributes"]; n = at_.get("notes") or ""
        print(f"İnceleme notu: {len(n)} karakter, ek {'zaten var' if ek in n else 'yok'}")
        if ek not in n and os.environ.get("INCELEME_EK") != "1":
            print("  İnceleme notuna dokunulmuyor (INCELEME_EK yok): ek eksik olsa da yazılmaz")
        elif ek not in n:
            yeni_n = n.rstrip() + "\n\n" + ek
            print(f"  Ek girilecek ({len(n)} -> {len(yeni_n)} karakter)")
            if not a.kuru:
                asc.istek("PATCH", f"/v1/appStoreReviewDetails/{rd['id']}", {"data": {"type": "appStoreReviewDetails",
                    "id": rd["id"], "attributes": {"notes": yeni_n}}})
                son = asc.istek("GET", f"/v1/appStoreReviewDetails/{rd['id']}")["data"]["attributes"].get("notes") or ""
                print(f"  İnceleme notu geri okundu {'AYNI' if son == yeni_n else 'FARKLI'} (baştaki eski kısım {'aynen duruyor' if son.startswith(n.rstrip()) else 'DEĞİŞMİŞ'})")
        # Okunur, değiştirilmez: değerler yazdırılmaz, yalnız dolu/boş
        for k_ in ["contactFirstName", "contactLastName", "contactPhone", "contactEmail"]:
            print(f"  İletişim {k_}: {'dolu' if at_.get(k_) else 'BOŞ'}")
        print(f"  Giriş hesabı gerekli mi (demoAccountRequired): {at_.get('demoAccountRequired')}")
    print(f"Yayın türü (releaseType): {v['attributes'].get('releaseType')}")
    try:
        infolar = asc.hepsi(f"/v1/apps/{uyg}/appInfos?limit=10")
        for inf in infolar:
            st = inf["attributes"].get("appStoreState") or inf["attributes"].get("state")
            try:
                yd = asc.istek("GET", f"/v1/appInfos/{inf['id']}/ageRatingDeclaration").get("data") or {}
                bos = [k for k, val in (yd.get("attributes") or {}).items() if val is None]
                print(f"Yaş anketi ({st}): {len(bos)} soru boş" + (f": {', '.join(bos)}" if bos else ""))
            except SystemExit as e:
                print(f"Yaş anketi ({st}) okunamadı: {str(e)[:120]}")
    except SystemExit as e:
        print(f"Uygulama bilgisi okunamadı: {str(e)[:120]}")
    print("İncelemeye GÖNDERİLMEDİ.")


if __name__ == "__main__":
    main()
