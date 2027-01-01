#!/usr/bin/env python3
"""1.0.2 taslağına İngiltere İngilizcesi (en-GB) ekler.

2027-01-01 (yasin, dil stratejisi: "İkisiyle de başla"). Alt başlık, anahtar kelimeler ve açıklama store_listing/en-GB'den
(ASC'deki en-US açıklaması 1.0'dan kalma: "In English and Turkish", dört kort, backhand smaç yok, final sonrası video);
ad, gizlilik adresi, tanıtım, adresler ve "Bu sürümde neler var" ASC'deki en-US'ten OLDUĞU GİBİ kopyalanır.
Görseller: en-US'in iPhone 6.9/6.5 kareleri (yerel dosyanın MD5'i ASC'dekiyle aynı değilse durur), A_en_v3.mp4 önizlemesi,
başlık ve arama görselleri (en-US'teki aynı kütüphane görseline yerleşim). iPad seti yüklenmez: öteki 7 dildeki gibi.
en-GB dışında HİÇBİR ŞEYE yazmaz: her yazma isteği ya yeni en-GB kaydını açar ya da onun altındadır. Başta ve sonda
öteki dillerin metni, görsel ve önizleme listesi, bağlı derleme ve yayın ayarı okunur; fark varsa koşu kırmızı olur.
ACIKLAMA (virgüllü dil kodları, varsayılan BOŞ): yalnız yasin ayrıca evet derse, o dillerin AÇIKLAMASI
store_listing/aciklama_yeni/<dil>.txt ile değişir; ASC'deki metin bilinen eski metin değilse (elle değişmişse) durur.
İncelemeye GÖNDERMEZ. Yeniden çalıştırılabilir: dolu alanı/seti yeniden yazmaz.

Ortam: ASC_KEY_ID, ASC_ISSUER_ID, ASC_KEY_CONTENT, ASC_APP_ID, SURUM. --kuru: yalnız okur.
"""
import argparse
import hashlib
import json
import os
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc, BOYUT, DUZENLENEBILIR, GORSEL, KOK, durum_of, yukle as kare_yukle  # noqa: E402
from onizleme_degistir import ad_of, durum, yukle as video_yukle  # noqa: E402

YENI, KAYNAK = "en-GB", "en-US"
VIDEO = KOK / "store_listing" / "onizleme" / "A_en_v3.mp4"
SURUM_ALAN = ["description", "promotionalText", "supportUrl", "marketingUrl", "whatsNew"]
BILGI_ALAN = ["name", "privacyPolicyUrl"]
YARATICI = ("PRODUCT_PAGE_HEADER_ASSET", "APP_STORE_SEARCH_RESULTS_ASSET")
POSTER = "00:00:00:18"
BEKLE = 20


def yerel(ad):
    return (KOK / "store_listing" / YENI / f"{ad}.txt").read_text(encoding="utf-8").strip()


def setler(asc, lid, kaynak, tip):
    return {s["attributes"][tip]: s for s in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lid}/{kaynak}?limit=50")}


def kareler(asc, sid):
    return asc.hepsi(f"/v1/appScreenshotSets/{sid}/appScreenshots?limit=50")


def onizlemeler(asc, sid):
    return asc.hepsi(f"/v1/appPreviewSets/{sid}/appPreviews?limit=50")


def yerlesimler(asc, lid):
    out = {}
    for p in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lid}/placements?include=image&limit=200"):
        at = p["attributes"]
        gor = ((p.get("relationships") or {}).get("image") or {}).get("data") or {}
        if at.get("placementType") in YARATICI:
            out[(at["placementType"], at.get("placementGroup"))] = gor.get("id")
    return out


def surum_dilleri(asc, v):
    return {x["attributes"]["locale"]: x for x in
            asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50")}


def bilgi_dilleri(asc, b):
    return {x["attributes"]["locale"]: x for x in asc.hepsi(f"/v1/appInfos/{b['id']}/appInfoLocalizations?limit=50")}


def surum_bul(asc, uyg, surum):
    v = [s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
         if s["attributes"]["versionString"] == surum]
    if not v or durum_of(v[0]) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} düzenlenebilir değil: {[durum_of(x) for x in v]}. Dokunulmadı.")
    return v[0]


def fotograf(asc, uyg, surum, bilgi):
    """en-GB dışındaki her şeyin karşılaştırılabilir hâli."""
    v = surum_bul(asc, uyg, surum)
    yapi = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/build").get("data")
    f = {"sürüm": {k: v["attributes"].get(k) for k in ("versionString", "releaseType", "earliestReleaseDate", "copyright")},
         "durum": durum_of(v), "derleme": yapi and (yapi["id"], yapi["attributes"].get("version"))}
    for loc, x in surum_dilleri(asc, v).items():
        if loc == YENI:
            continue
        f[f"{loc} metin"] = {k: x["attributes"].get(k) for k in SURUM_ALAN + ["keywords"]}
        f[f"{loc} kareler"] = {t: [(k["id"], k["attributes"].get("sourceFileChecksum")) for k in kareler(asc, s["id"])]
                               for t, s in setler(asc, x["id"], "appScreenshotSets", "screenshotDisplayType").items()}
        f[f"{loc} önizleme"] = {t: [(p["id"], ad_of(p)) for p in onizlemeler(asc, s["id"])]
                                for t, s in setler(asc, x["id"], "appPreviewSets", "previewType").items()}
        f[f"{loc} başlık/arama"] = yerlesimler(asc, x["id"])
    for loc, x in bilgi_dilleri(asc, bilgi).items():
        if loc != YENI:
            f[f"{loc} bilgi"] = {k: x["attributes"].get(k) for k in BILGI_ALAN + ["subtitle"]}
    return v, f


def calis(asc, uyg, surum, kuru):
    alt, anahtar = yerel("subtitle"), yerel("keywords")
    assert 0 < len(alt) <= 30 and 0 < len(anahtar) <= 100, (len(alt), len(anahtar))
    bilgi = [i for i in asc.hepsi(f"/v1/apps/{uyg}/appInfos")
             if (i["attributes"].get("state") or i["attributes"].get("appStoreState")) in DUZENLENEBILIR]
    if not bilgi:
        raise SystemExit("Düzenlenebilir uygulama bilgisi yok; dokunulmadı.")
    bilgi = bilgi[0]
    v, once = fotograf(asc, uyg, surum, bilgi)
    print(f"Hedef {surum} ({once['durum']}), derleme {once['derleme'] and once['derleme'][1]}, yayın {once['sürüm']['releaseType']}")
    vl, bl = surum_dilleri(asc, v), bilgi_dilleri(asc, bilgi)
    print("Sürüm dilleri:", sorted(vl), "| bilgi dilleri:", sorted(bl))
    us, usb = vl[KAYNAK], bl[KAYNAK]["attributes"]
    metin = {k: us["attributes"].get(k) for k in SURUM_ALAN}
    for k in ("description", "supportUrl", "whatsNew"):
        if not (metin[k] or "").strip():
            raise SystemExit(f"en-US {k} boş; dokunulmadı.")
    metin = {k: d for k, d in metin.items() if d}
    metin["keywords"] = anahtar
    metin["description"] = yerel("description")
    assert 0 < len(metin["description"]) <= 4000
    # İstenirse öteki dillerin açıklaması: yazmadan önce hepsi doğrulanır.
    yeni_ac, yk = {}, KOK / "store_listing" / "aciklama_yeni"
    eski_md5 = json.loads((yk / "eski_md5.json").read_text(encoding="utf-8"))
    for loc, m in eski_md5.items():   # yalnız okur: canlı açıklama bilinen metin mi
        c = (vl[loc]["attributes"].get("description") or "") if loc in vl else ""
        print(f"  açıklama {loc}: {'bilinen eski metin' if hashlib.md5(c.encode()).hexdigest() == m else 'yeni metin' if c.strip() == (yk / f'{loc}.txt').read_text(encoding='utf-8').strip() else 'BİLİNMEYEN METİN'}")
    for loc in [d.strip() for d in os.environ.get("ACIKLAMA", "").split(",") if d.strip()]:
        t, c = (yk / f"{loc}.txt").read_text(encoding="utf-8").strip(), (vl[loc]["attributes"].get("description") or "").strip()
        if c == t:
            print(f"{loc} açıklama zaten yeni")
        elif hashlib.md5(c.encode()).hexdigest() != eski_md5[loc]:
            raise SystemExit(f"{loc} açıklaması beklenen eski metin değil (elle değişmiş olabilir); dokunulmadı.")
        else:
            yeni_ac[loc] = t
            print(f"{loc} açıklama değişecek: {len(c)} -> {len(t)} karakter")
    print("en-US'ten kopya:", {k: len(d) for k, d in metin.items() if k not in ("keywords", "description")}, "| anahtar", len(anahtar), "| alt", alt, "| açıklama", len(metin["description"]))

    # Kaynak kareler: yerel dosyalar ASC'deki en-US ile aynı mı.
    us_set = setler(asc, us["id"], "appScreenshotSets", "screenshotDisplayType")
    dosyalar = {}
    for boy, (tip, _) in BOYUT.items():
        fl = sorted((GORSEL / "en" / boy).glob("*.jpg"))
        md5 = [hashlib.md5(f.read_bytes()).hexdigest() for f in fl]
        uzak = [k["attributes"].get("sourceFileChecksum") for k in kareler(asc, us_set[tip]["id"])]
        if md5 != uzak:
            raise SystemExit(f"{tip}: yerel kareler ASC'deki en-US ile aynı değil ({len(md5)}/{len(uzak)}); dokunulmadı.")
        dosyalar[tip] = fl
    print("Kareler en-US ile birebir:", {t: len(f) for t, f in dosyalar.items()})
    us_on = setler(asc, us["id"], "appPreviewSets", "previewType")
    us_ad = [ad_of(p) for p in onizlemeler(asc, us_on["IPHONE_67"]["id"])] if "IPHONE_67" in us_on else []
    if us_ad != [VIDEO.name]:
        raise SystemExit(f"en-US önizlemesi beklenen değil: {us_ad}; dokunulmadı.")
    us_yer = yerlesimler(asc, us["id"])
    print("en-US önizleme:", us_ad, "| başlık/arama:", sorted(t for t, _ in us_yer))
    print(f"en-GB: bilgi {'VAR' if YENI in bl else 'yok'}, sürüm {'VAR' if YENI in vl else 'yok'}")
    if kuru:
        for loc in (YENI, KAYNAK):   # yalnız okur: kare ve videoların işlenme hâli
            if loc in vl:
                for t, ss in setler(asc, vl[loc]["id"], "appScreenshotSets", "screenshotDisplayType").items():
                    print(f"  {loc} {t}:", [(k["attributes"].get("assetDeliveryState") or {}).get("state") for k in kareler(asc, ss["id"])])
                for t, ss in setler(asc, vl[loc]["id"], "appPreviewSets", "previewType").items():
                    for q in onizlemeler(asc, ss["id"]):
                        a = q["attributes"]
                        print(f"  {loc} {t} {a.get('fileName')}: video {a.get('videoDeliveryState')} dosya {a.get('assetDeliveryState')} kare {a.get('previewFrameTimeCode')}")
        print("KURU: hiçbir şey değişmedi. İncelemeye GÖNDERİLMEDİ.")
        return 0

    if YENI not in bl:
        asc.istek("POST", "/v1/appInfoLocalizations", {"data": {"type": "appInfoLocalizations",
            "attributes": dict({k: usb[k] for k in BILGI_ALAN if usb.get(k)}, locale=YENI, subtitle=alt),
            "relationships": {"appInfo": {"data": {"type": "appInfos", "id": bilgi["id"]}}}}})
        print("en-GB bilgi eklendi")
    # Bilgiye dil eklenince ASC sürüme boş dil kaydı açıyor (dil_ekle.py, 2026-12-16).
    gb = surum_dilleri(asc, v).get(YENI)
    if not gb:
        gb = asc.istek("POST", "/v1/appStoreVersionLocalizations", {"data": {"type": "appStoreVersionLocalizations",
            "attributes": dict(metin, locale=YENI),
            "relationships": {"appStoreVersion": {"data": {"type": "appStoreVersions", "id": v["id"]}}}}})["data"]
    elif not (gb["attributes"].get("description") or "").strip():
        asc.istek("PATCH", f"/v1/appStoreVersionLocalizations/{gb['id']}", {"data": {
            "type": "appStoreVersionLocalizations", "id": gb["id"], "attributes": metin}})
    else:
        print("en-GB sürüm metni zaten dolu, yazılmadı")
    gid = gb["id"]

    var = setler(asc, gid, "appScreenshotSets", "screenshotDisplayType")
    for tip, fl in dosyalar.items():
        s = var.get(tip) or asc.istek("POST", "/v1/appScreenshotSets", {"data": {"type": "appScreenshotSets",
            "attributes": {"screenshotDisplayType": tip}, "relationships": {"appStoreVersionLocalization": {
                "data": {"type": "appStoreVersionLocalizations", "id": gid}}}}})["data"]
        dolu = [k["attributes"].get("sourceFileChecksum") for k in kareler(asc, s["id"])]
        beklenen = [hashlib.md5(f.read_bytes()).hexdigest() for f in fl]
        if dolu != beklenen[:len(dolu)]:
            raise SystemExit(f"en-GB {tip}: beklenmeyen kareler var, dokunulmadı")
        for f in fl[len(dolu):]:
            kare_yukle(asc, s["id"], f)
        print(f"en-GB {tip}: {len(fl) - len(dolu)} kare yüklendi")
    on = setler(asc, gid, "appPreviewSets", "previewType").get("IPHONE_67") or asc.istek("POST", "/v1/appPreviewSets", {
        "data": {"type": "appPreviewSets", "attributes": {"previewType": "IPHONE_67"}, "relationships": {
            "appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations", "id": gid}}}}})["data"]
    if not onizlemeler(asc, on["id"]):
        video_yukle(asc, on["id"], VIDEO, POSTER)
        print("en-GB önizleme yüklendi")
    gb_yer = yerlesimler(asc, gid)
    for (tur, grup), img in us_yer.items():
        if (tur, grup) not in gb_yer and img:
            asc.istek("POST", "/v1/appAssetLibraryPlacements", {"data": {"type": "appAssetLibraryPlacements",
                "attributes": {"placementType": tur, "placementGroup": grup}, "relationships": {
                    "image": {"data": {"type": "appAssetLibraryImages", "id": img}},
                    "appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations", "id": gid}}}}})
            print("en-GB yerleşim:", tur)

    for loc, t in yeni_ac.items():
        asc.istek("PATCH", f"/v1/appStoreVersionLocalizations/{vl[loc]['id']}", {"data": {
            "type": "appStoreVersionLocalizations", "id": vl[loc]["id"], "attributes": {"description": t}}})
        once[f"{loc} metin"]["description"] = t

    print("\nDoğrulama (geri okuma):")
    hata, son = [], time.time() + 25 * 60
    while True:
        ks = {t: kareler(asc, s["id"]) for t, s in setler(asc, gid, "appScreenshotSets", "screenshotDisplayType").items()}
        ps = onizlemeler(asc, on["id"])
        st = [((k["attributes"].get("assetDeliveryState") or {}).get("state")) for l in ks.values() for k in l] + [durum(p) for p in ps]
        if all(x == "COMPLETE" for x in st) or "FAILED" in st or time.time() > son:
            break
        time.sleep(BEKLE)
    x = surum_dilleri(asc, v)[YENI]["attributes"]
    y = bilgi_dilleri(asc, bilgi)[YENI]["attributes"]
    kontrol = {k: (x.get(k) or "").strip() == d.strip() for k, d in metin.items()}
    kontrol.update({k: y.get(k) == usb.get(k) for k in BILGI_ALAN}, subtitle=y.get("subtitle") == alt)
    for t, fl in dosyalar.items():
        kontrol["kare " + t] = [k["attributes"].get("sourceFileChecksum") for k in ks.get(t, [])] == \
            [hashlib.md5(f.read_bytes()).hexdigest() for f in fl]
    kontrol["önizleme"] = [ad_of(p) for p in ps] == [VIDEO.name]
    kontrol["işlendi"] = bool(st) and all(s == "COMPLETE" for s in st)
    kontrol["başlık/arama"] = yerlesimler(asc, gid) == us_yer
    for k, e in kontrol.items():
        print(f"  en-GB {k}: {'ok' if e else 'FARKLI'}")
        if not e:
            hata.append(k)
    _, sonra = fotograf(asc, uyg, surum, bilgi)
    for k in sorted(set(once) | set(sonra)):
        if once.get(k) != sonra.get(k):
            print(f"  DEĞİŞMEMELİYDİ: {k}")
            hata.append(k)
    print("Öteki diller, derleme ve yayın ayarı:", "AYNI" if not any(k in once for k in hata) else "FARK VAR")
    print("İncelemeye GÖNDERİLMEDİ.")
    return 1 if hata else 0


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    sys.exit(calis(Asc(), os.environ["ASC_APP_ID"], os.environ["SURUM"].strip(), ap.parse_args().kuru))
