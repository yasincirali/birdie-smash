#!/usr/bin/env python3
"""App Store'da olmayan dilleri düzenlenebilir sürüme ekler (store_listing/<dil>/*.txt metinleriyle).

2026-12-16 (yasin "7 dili ekle"): da, id, ja, ko, ms, th, zh-Hant. Uygulama bilgisine ad, alt başlık, gizlilik
adresi; sürüme açıklama, anahtar kelime, tanıtım metni, destek adresi. Var olan dile (tr, en-US) DOKUNMAZ.
"Bu sürümde neler var" yazılmaz (yasin dolduracak). İncelemeye GÖNDERMEZ.
Görseller ayrıca: tool/asc/ekran_goruntuleri.py.

Ortam: ASC_KEY_ID, ASC_ISSUER_ID, ASC_KEY_CONTENT, ASC_APP_ID, SURUM, DILLER (virgüllü). --kuru: yalnız okur.
"""
import argparse
import os
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc, DUZENLENEBILIR, durum_of  # noqa: E402

KOK = Path(__file__).resolve().parents[2] / "store_listing"
SINIR = {"name": 30, "subtitle": 30, "keywords": 100, "promotional_text": 170, "description": 4000}


def oku(dil, ad):
    return (KOK / dil / f"{ad}.txt").read_text(encoding="utf-8").strip()


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    a = ap.parse_args()
    surum = os.environ["SURUM"].strip()
    diller = [d.strip() for d in os.environ["DILLER"].split(",") if d.strip()]
    uyg = os.environ["ASC_APP_ID"]

    metin = {}
    for d in diller:
        m = {k: oku(d, k) for k in list(SINIR) + ["privacy_url", "support_url"]}
        for k, s in SINIR.items():
            assert 0 < len(m[k]) <= s, f"{d}/{k}: {len(m[k])} karakter (sınır {s})"
        metin[d] = m
    print(f"Yerel metinler doğrulandı: {', '.join(diller)}")

    asc = Asc()
    v = [s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
         if s["attributes"]["versionString"] == surum]
    if not v or durum_of(v[0]) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} düzenlenebilir değil ya da yok; dokunulmadı.")
    v = v[0]
    bilgi = [i for i in asc.hepsi(f"/v1/apps/{uyg}/appInfos")
             if (i["attributes"].get("state") or i["attributes"].get("appStoreState")) in
             DUZENLENEBILIR | {"PREPARE_FOR_SUBMISSION"}]
    if not bilgi:
        raise SystemExit("Düzenlenebilir uygulama bilgisi (appInfo) yok; dokunulmadı.")
    bilgi = bilgi[0]

    v_lok = {x["attributes"]["locale"] for x in
             asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}
    b_lok = {x["attributes"]["locale"] for x in
             asc.hepsi(f"/v1/appInfos/{bilgi['id']}/appInfoLocalizations?limit=50")}
    print(f"Sürüm dilleri: {sorted(v_lok)} | uygulama bilgisi dilleri: {sorted(b_lok)}")

    for d in diller:
        m = metin[d]
        if d in b_lok:
            print(f"  {d}: uygulama bilgisinde zaten var, atlandı")
        else:
            print(f"  {d}: ad '{m['name']}', alt başlık '{m['subtitle']}' eklenecek")
            if not a.kuru:
                asc.istek("POST", "/v1/appInfoLocalizations", {"data": {"type": "appInfoLocalizations",
                    "attributes": {"locale": d, "name": m["name"], "subtitle": m["subtitle"],
                                   "privacyPolicyUrl": m["privacy_url"]},
                    "relationships": {"appInfo": {"data": {"type": "appInfos", "id": bilgi["id"]}}}}})
        # Uygulama bilgisine dil eklenince ASC sürüme boş bir dil kaydı açıyor (2026-12-16, 409 DUPLICATE):
        # boşsa doldur, doluysa (elle yazılmışsa) dokunma.
        mevcut = {x["attributes"]["locale"]: x for x in
                  asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}
        alanlar = {"description": m["description"], "keywords": m["keywords"],
                   "promotionalText": m["promotional_text"], "supportUrl": m["support_url"]}
        x = mevcut.get(d)
        if x and (x["attributes"].get("description") or "").strip():
            print(f"  {d}: sürümde dolu metin var, dokunulmadı")
        elif x:
            print(f"  {d}: sürümdeki boş dil kaydı dolduruluyor (açıklama {len(m['description'])} karakter)")
            if not a.kuru:
                asc.istek("PATCH", f"/v1/appStoreVersionLocalizations/{x['id']}", {"data": {
                    "type": "appStoreVersionLocalizations", "id": x["id"], "attributes": alanlar}})
        else:
            print(f"  {d}: açıklama {len(m['description'])}, anahtar {len(m['keywords'])}, "
                  f"tanıtım {len(m['promotional_text'])} karakter eklenecek")
            if not a.kuru:
                asc.istek("POST", "/v1/appStoreVersionLocalizations", {"data": {
                    "type": "appStoreVersionLocalizations", "attributes": dict(alanlar, locale=d),
                    "relationships": {"appStoreVersion": {"data": {"type": "appStoreVersions", "id": v["id"]}}}}})

    # Doğrulama: geri oku, metin birebir mi.
    print("\nDoğrulama:")
    hata = False
    vl = {x["attributes"]["locale"]: x["attributes"] for x in
          asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}
    bl = {x["attributes"]["locale"]: x["attributes"] for x in
          asc.hepsi(f"/v1/appInfos/{bilgi['id']}/appInfoLocalizations?limit=50")}
    for d in diller:
        m, x, y = metin[d], vl.get(d, {}), bl.get(d, {})
        esit = {"ad": y.get("name") == m["name"], "alt": y.get("subtitle") == m["subtitle"],
                "açıklama": (x.get("description") or "").strip() == m["description"],
                "anahtar": x.get("keywords") == m["keywords"],
                "tanıtım": (x.get("promotionalText") or "").strip() == m["promotional_text"]}
        if not a.kuru and not all(esit.values()):
            hata = True
        print(f"  {d}: " + " ".join(f"{k}={'ok' if e else 'FARKLI'}" for k, e in esit.items()))
    print("İncelemeye GÖNDERİLMEDİ.")
    return 1 if hata else 0


if __name__ == "__main__":
    sys.exit(main())
