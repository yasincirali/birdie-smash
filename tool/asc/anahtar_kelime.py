#!/usr/bin/env python3
"""Düzenlenebilir sürümün (SURUM) her dilindeki anahtar kelimeleri store_listing/<dil>/keywords.txt ile eşitler.

2026-12-17 (yasin: "Badminton kelimesi her dilde bu keywordlerin içerisinde yer almalı."). Yalnız keywords alanına
dokunur; açıklama, ad, görseller ve sürüm durumu aynı kalır. İncelemeye GÖNDERMEZ. MOD=kuru: farkı yazar, MOD=uygula: yazar.
"""
import os
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc, DUZENLENEBILIR, durum_of  # noqa: E402

KOK = Path(__file__).resolve().parents[2]
KLASOR = {"en-US": "en"}


def main():
    mod = os.environ.get("MOD", "kuru")
    surum = os.environ["SURUM"].strip()
    asc = Asc()
    srm = [s for s in asc.hepsi(f"/v1/apps/{os.environ['ASC_APP_ID']}/appStoreVersions?filter[platform]=IOS&limit=50")
           if s["attributes"]["versionString"] == surum]
    if not srm or durum_of(srm[0]) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} yok ya da düzenlenemez")
    loklar = asc.hepsi(f"/v1/appStoreVersions/{srm[0]['id']}/appStoreVersionLocalizations?limit=50")
    hata = 0
    for l in sorted(loklar, key=lambda x: x["attributes"]["locale"]):
        loc = l["attributes"]["locale"]
        f = KOK / "store_listing" / KLASOR.get(loc, loc) / "keywords.txt"
        if not f.exists():
            print(f"{loc}: dosya yok, dokunulmadı")
            continue
        yeni = f.read_text(encoding="utf-8").strip()
        assert len(yeni) <= 100 and "badminton" in yeni.lower(), (loc, len(yeni))
        eski = l["attributes"].get("keywords") or ""
        e, y = set(eski.split(",")), set(yeni.split(","))
        print(f"{loc}: {len(eski)} -> {len(yeni)} karakter | çıkan {sorted(e - y)} | eklenen {sorted(y - e)}")
        if mod != "uygula" or eski == yeni:
            continue
        asc.istek("PATCH", f"/v1/appStoreVersionLocalizations/{l['id']}", {"data": {
            "type": "appStoreVersionLocalizations", "id": l["id"], "attributes": {"keywords": yeni}}})
        geri = asc.istek("GET", f"/v1/appStoreVersionLocalizations/{l['id']}")["data"]["attributes"].get("keywords")
        print(f"   doğrulama: {'ok' if geri == yeni else 'FARKLI: ' + str(geri)}")
        hata += geri != yeni
    print("Kuru çalıştırma: hiçbir şey değişmedi." if mod != "uygula" else "Yazıldı.", "İncelemeye GÖNDERİLMEDİ.")
    sys.exit(1 if hata else 0)


if __name__ == "__main__":
    main()
