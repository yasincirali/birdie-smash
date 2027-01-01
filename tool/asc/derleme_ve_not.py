#!/usr/bin/env python3
"""1.0.2 taslağına yeni derlemeyi bağlar, 10 dilde sürüm notunu ve inceleme notundaki TEK Tüy cümlesini yeniler.

2026-12-27 yasin "bunları tf e gönderdikten sonra appstore connect review sayfasını da güncel bilgilerle doldur",
2027-01-01 "çıkan sonraki bir versiyonu da App Store Connect'e bağlayıp". Ortam: ASC_*, ASC_APP_ID, SURUM, DERLEME.
Yazmadan önce: derleme hazır mı, sürüm notları bilinen önceki metin mi, eski Tüy cümlesi notta tam bir kez mi.
Sonra hepsini geri okur; başka her şeyin (açıklama, görsel, video, yayın ayarı, iletişim, paketler, fiyat) aynı kaldığını karşılaştırır.
İncelemeye GÖNDERMEZ. Günlük herkese açık: inceleme notu YAZDIRILMAZ. --kuru yalnız okur.
"""
import argparse
import os
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import en_gb_ekle as gb  # noqa: E402
import tuy_aciklama as tuy  # noqa: E402

gb.YENI = None   # fotoğraf bütün dilleri (en-GB dahil) kapsasın
KOK = Path(__file__).resolve().parents[2] / "store_listing"
ESKI_CUMLE = "Feathers are the in-game currency, also earned by playing, and are spent on gear upgrades and cosmetic items."
YENI_CUMLE = ("Feathers are the in-game currency. Feathers bought in packs can only be spent on cosmetic items; gear and upgrades need "
              "Feathers earned by playing. The shop says this above the packs. Feathers bought before this version keep working everywhere.")


def oku(klasor):
    return {f.stem: f.read_text(encoding="utf-8").strip() for f in sorted((KOK / klasor).glob("*.txt"))}


def inceleme(asc, vid):
    return asc.istek("GET", f"/v1/appStoreVersions/{vid}/appStoreReviewDetail")["data"]


def hepsi(asc, uyg, surum, bilgi):
    """Değişmesi beklenenler ayrı, geri kalan her şey tek sözlükte."""
    v, f = gb.fotograf(asc, uyg, surum, bilgi)
    notlar = {k[:-6]: (f[k].pop("whatsNew") or "").strip() for k in list(f) if k.endswith(" metin")}
    derleme = f.pop("derleme")
    rd = inceleme(asc, v["id"])
    f["inceleme ayrıntısı (not hariç)"] = tuy.parmak({k: x for k, x in rd["attributes"].items() if k != "notes"})
    urunler = {u["attributes"]["productId"]: u for u in asc.hepsi(f"/v1/apps/{uyg}/inAppPurchasesV2?limit=50")}
    f.update({"satın alma: " + k: x for k, x in tuy.fotograf(asc, uyg, urunler).items()})
    for p, u in urunler.items():
        f["satın alma taslak: " + p] = [(s["attributes"]["state"], tuy.yalin(tuy.diller(asc, s["id"]))) for s in tuy.surumler(asc, u["id"])]
    fi = asc.istek("GET", f"/v1/appPriceSchedules/{uyg}/manualPrices?limit=200", izin=(200, 404))
    f["uygulama fiyatı"] = tuy.parmak([[d["id"], d.get("attributes")] for d in fi.get("data", [])])
    return v, derleme, notlar, rd, f


def calis(asc, uyg, surum, no, kuru):
    yeni, onceki = oku("whats_new_1.0.2"), oku("whats_new_onceki")
    assert len(yeni) == 10 and set(yeni) == set(onceki) and all(0 < len(t) <= 4000 for t in yeni.values())
    bilgi = [i for i in asc.hepsi(f"/v1/apps/{uyg}/appInfos")
             if (i["attributes"].get("state") or i["attributes"].get("appStoreState")) in gb.DUZENLENEBILIR][0]
    v, derleme, notlar, rd, once = hepsi(asc, uyg, surum, bilgi)
    print(f"{surum}: {once['durum']}, yayın {once['sürüm']['releaseType']}, bağlı derleme {derleme and derleme[1]}, diller {sorted(notlar)}")
    bl = asc.hepsi(f"/v1/builds?filter[app]={uyg}&filter[version]={no}&filter[preReleaseVersion.version]={surum}&limit=10")
    if len(bl) != 1:
        raise SystemExit(f"{surum} ({no}): {len(bl)} derleme bulundu; dokunulmadı.")
    at = bl[0]["attributes"]
    print(f"Derleme {no}: {at.get('processingState')}, yüklenme {at.get('uploadedDate')}, süresi doldu {at.get('expired')}, "
          f"şifreleme beyanı {at.get('usesNonExemptEncryption')}")
    if at.get("processingState") != "VALID" or at.get("expired"):
        raise SystemExit("Derleme bağlanabilir değil; dokunulmadı.")
    if set(notlar) != set(yeni):
        raise SystemExit(f"Dil kümesi farklı: {sorted(set(notlar) ^ set(yeni))}; dokunulmadı.")
    for l in sorted(yeni):
        hal = "yeni" if notlar[l] == yeni[l] else "bilinen önceki" if notlar[l] == onceki[l] else "BİLİNMEYEN"
        print(f"  not {l}: {hal}, {len(notlar[l])} -> {len(yeni[l])} karakter")
        if hal == "BİLİNMEYEN":
            raise SystemExit(f"{l} sürüm notu bilinen metin değil; dokunulmadı.")
    n = rd["attributes"].get("notes") or ""
    hazir = n.count(YENI_CUMLE) == 1 and ESKI_CUMLE not in n
    hedef_n = n if hazir else n.replace(ESKI_CUMLE, YENI_CUMLE)
    print(f"İnceleme notu: {len(n)} karakter, eski Tüy cümlesi {n.count(ESKI_CUMLE)} kez, yenisi {n.count(YENI_CUMLE)} kez, sonrası {len(hedef_n)} karakter")
    if not hazir and (n.count(ESKI_CUMLE) != 1 or YENI_CUMLE in n) or len(hedef_n) > 4000:
        raise SystemExit("İnceleme notu beklenen hâlde değil; dokunulmadı.")
    if kuru:
        print("KURU: hiçbir şey değişmedi. İncelemeye GÖNDERİLMEDİ.")
        return 0

    if not derleme or derleme[0] != bl[0]["id"]:
        asc.istek("PATCH", f"/v1/appStoreVersions/{v['id']}/relationships/build", {"data": {"type": "builds", "id": bl[0]["id"]}})
    vl = gb.surum_dilleri(asc, v)
    for l, t in yeni.items():
        if notlar[l] != t:
            asc.istek("PATCH", f"/v1/appStoreVersionLocalizations/{vl[l]['id']}", {"data": {"type": "appStoreVersionLocalizations",
                "id": vl[l]["id"], "attributes": {"whatsNew": t}}})
    if not hazir:
        asc.istek("PATCH", f"/v1/appStoreReviewDetails/{rd['id']}", {"data": {"type": "appStoreReviewDetails",
            "id": rd["id"], "attributes": {"notes": hedef_n}}})

    _, d2, n2, rd2, sonra = hepsi(asc, uyg, surum, bilgi)
    hata = [l for l in yeni if n2.get(l) != yeni[l]]
    print("\nGeri okuma:")
    print(f"  bağlı derleme: {d2 and d2[1]} {'ok' if d2 and d2[0] == bl[0]['id'] else 'FARKLI'}")
    print(f"  sürüm notu: {len(yeni) - len(hata)}/10 dil aynı", hata or "")
    inc = (rd2["attributes"].get("notes") or "") == hedef_n
    print(f"  inceleme notu: {'ok, yalnız Tüy cümlesi değişti' if inc else 'FARKLI'}")
    f = tuy.fark(once, sonra)
    print("  geri kalan her şey:", "AYNI" if not f else f"FARK {f}", f"({len(once)} alan)")
    print("İncelemeye GÖNDERİLMEDİ.")
    return 0 if d2 and d2[0] == bl[0]["id"] and not hata and inc and not f else 1


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    sys.exit(calis(gb.Asc(), os.environ["ASC_APP_ID"], os.environ["SURUM"], os.environ["DERLEME"], ap.parse_args().kuru))
