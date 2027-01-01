#!/usr/bin/env python3
"""1.0.2'yi dört Tüy paketinin açıklama taslağıyla TEK gönderimde App Review'a yollar.

2027-01-02 yasin: "Güncel paket ile asc de paket oluştur açıklamaları güncel gir ve store a gönder".
Ortam: ASC_*, ASC_APP_ID, SURUM, DERLEME. --kuru: yalnız okur, inceleme notunu okuma anahtarıyla şifreleyip yazar (depo herkese açık).
Gönderim ancak şunlar doğruysa: bağlı derleme DERLEME, 10 dilde bilinen sürüm notu ve açıklama, açık başka gönderim yok, dört paket taslağı hazır.
Apple bir öğeyi kabul etmezse (eksik beyan, soru) cevaplamaz: eklenen öğeleri geri alır ve durur.
"""
import argparse
import base64
import os
import re
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import derleme_ve_not as dn  # noqa: E402
from derleme_ve_not import gb, tuy  # noqa: E402

ESKI_DIL = "It is available in English and Turkish; the language follows the device setting."
YENI_DIL = ("It is available in 9 languages (English, Turkish, Indonesian, Malay, Danish, Japanese, Korean, Traditional Chinese and Thai); "
            "the language follows the device setting.")
KAYIT = re.compile(r"Screen recording Attached\..*?(?=The app has no account registration)", re.S)   # ekte kayıt yok
HIZMET = "\nUnity Gaming Services ("
OLCUM = ("\nGameAnalytics: anonymous gameplay statistics (screens, buttons, match results, ad and shop steps); "
         "the player can turn it off in Settings > Share game statistics.")
KAPALI = ("COMPLETE", "CANCELING", "COMPLETING")


def not_guncelle(nt):
    """Yalnız eskimiş cümleler: dil sayısı, ekte olmayan ekran kaydı, hizmet listesinde eksik GameAnalytics. İkinci kez koşarsa değişmez."""
    nt = KAYIT.sub("", nt.replace(ESKI_DIL, YENI_DIL), count=1)
    return nt if OLCUM in nt else nt.replace(HIZMET, OLCUM + HIZMET, 1)


def sifrele(metin):
    from cryptography.fernet import Fernet
    from cryptography.hazmat.primitives import hashes, serialization
    from cryptography.hazmat.primitives.asymmetric import padding
    pub = serialization.load_pem_public_key((Path(__file__).parent / "okuma_anahtari.pub").read_bytes())
    k = Fernet.generate_key()
    a = pub.encrypt(k, padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None))
    return base64.b64encode(a).decode() + "." + Fernet(k).encrypt(metin.encode()).decode()


def aciklama(l):
    d = dn.KOK / "en-GB" / "description.txt" if l == "en-GB" else dn.KOK / "aciklama_yeni" / f"{l}.txt"
    return d.read_text(encoding="utf-8").strip()


def gonderimler(asc, uyg):
    return asc.hepsi(f"/v1/reviewSubmissions?filter[app]={uyg}&limit=50")


def ogeler(asc, gid):
    j = asc.istek("GET", f"/v1/reviewSubmissions/{gid}/items?include=appStoreVersion,inAppPurchaseVersion&limit=50")
    out = []
    for o in j.get("data", []):
        r = o.get("relationships") or {}
        for t in ("appStoreVersion", "inAppPurchaseVersion"):
            d = (r.get(t) or {}).get("data")
            if d:
                out.append((t, d["id"], o["attributes"].get("state"), o["id"]))
                break
        else:
            out.append(("?", None, o["attributes"].get("state"), o["id"]))
    return out


def dene(asc, *a, **k):
    try:
        return asc.istek(*a, **k), None
    except SystemExit as e:
        return None, str(e)


def tv_eksik(asc, bilgi):
    """Apple TV gizlilik metni boş diller: uygulamada tvOS kaydı olduğu için Apple her dilde ister."""
    return {l: (x["id"], (dn.KOK / "appletv_gizlilik" / f"{l}.txt").read_text(encoding="utf-8").strip())
            for l, x in sorted(gb.bilgi_dilleri(asc, bilgi).items()) if not x["attributes"].get("privacyPolicyText")}


def deneme(asc, gid, istenen):
    """Öğeleri taslak gönderime ekleyip Apple'ın bütün eksik listesini yazar, sonra hepsini çıkarır. Göndermez."""
    for ilk, tip, i in istenen:
        _, h = dene(asc, "POST", "/v1/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems", "relationships": {
            "reviewSubmission": {"data": {"type": "reviewSubmissions", "id": gid}}, ilk: {"data": {"type": tip, "id": i}}}}})
        print(f"  DENE {ilk}: {'eklenebiliyor' if not h else 'eklenemiyor'}")
        if h:
            print("    eksikler:", sorted(set(re.findall(r'"detail" : "([^"]+)"', h))))
            print("    yerler:", sorted(set(re.findall(r'"/v1/(\w+/\S{8})', h))))
    for _, _, _, oid in ogeler(asc, gid):
        _, h = dene(asc, "DELETE", f"/v1/reviewSubmissionItems/{oid}")
        print("  çıkarıldı" if not h else "  çıkarılamadı " + h[:300])
    print("  kalan öğe:", len(ogeler(asc, gid)))
    return 0


def calis(asc, uyg, surum, no, kuru, dener=False):
    bilgi = [i for i in asc.hepsi(f"/v1/apps/{uyg}/appInfos")
             if (i["attributes"].get("state") or i["attributes"].get("appStoreState")) in gb.DUZENLENEBILIR][0]
    v, derleme, notlar, rd, once = dn.hepsi(asc, uyg, surum, bilgi)
    sorun = []
    print(f"{surum}: {once['durum']}, yayın {once['sürüm']['releaseType']}, bağlı derleme {derleme and derleme[1]}")
    if once["durum"] != "PREPARE_FOR_SUBMISSION" or not derleme or str(derleme[1]) != no:
        sorun.append("sürüm durumu ya da derleme")
    yeni = dn.oku("whats_new_1.0.2")
    for l, x in sorted(gb.surum_dilleri(asc, v).items()):
        n_ok, a_ok = notlar.get(l) == yeni.get(l), (x["attributes"].get("description") or "").strip() == aciklama(l)
        print(f"  {l}: sürüm notu {'güncel' if n_ok else 'FARKLI'}, açıklama {'güncel' if a_ok else 'FARKLI'}")
        if not (n_ok and a_ok):
            sorun.append(f"{l} metni")
    if len(notlar) != 10:
        sorun.append("dil sayısı")
    yapi = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/build")["data"]["attributes"]
    app = asc.istek("GET", f"/v1/apps/{uyg}")["data"]["attributes"]
    yas = asc.istek("GET", f"/v1/appInfos/{bilgi['id']}/ageRatingDeclaration")["data"]["attributes"]
    print("Apple'ın soruları: şifreleme beyanı", yapi.get("usesNonExemptEncryption"), "| içerik hakkı", app.get("contentRightsDeclaration"),
          "| yaş anketinde boş", [k for k, x in yas.items() if x is None], "| IDFA", v["attributes"].get("usesIdfa"))
    acik = [g for g in gonderimler(asc, uyg) if g["attributes"].get("state") not in KAPALI]
    for g in acik:
        print("  açık gönderim:", g["attributes"].get("state"), [(t, s) for t, _, s, _ in ogeler(asc, g["id"])])
    bos = acik[0]["id"] if len(acik) == 1 and not ogeler(asc, acik[0]["id"]) else None   # önceki denemeden kalan boş gönderim yeniden kullanılır
    if acik and not bos:
        sorun.append("açık gönderim var")
    urun = {u["attributes"]["productId"].split(".")[-1]: u for u in asc.hepsi(f"/v1/apps/{uyg}/inAppPurchasesV2?limit=50")}
    paket = {}
    for p in tuy.SAYI:
        t = [s for s in tuy.surumler(asc, urun[p]["id"]) if s["attributes"]["state"] == "PREPARE_FOR_SUBMISSION"]
        d = tuy.yalin(tuy.diller(asc, t[0]["id"])) if len(t) == 1 else {}
        ok = len(t) == 1 and all(d.get(l, (0, 0))[1] == tuy.metin(tuy.YENI, p, l) for l in tuy.DILLER) and set(d) == set(tuy.DILLER)
        print(f"  {p}: ürün {urun[p]['attributes'].get('state')}, taslak {len(t)}, metin {'ok' if ok else 'FARKLI'}")
        if ok:
            paket[p] = t[0]["id"]
        else:
            sorun.append(p)
    yapilar = asc.hepsi(f"/v1/builds?filter[app]={uyg}&filter[preReleaseVersion.version]={surum}&sort=-uploadedDate&limit=10")
    son = sorted(((int(b["attributes"]["version"]), b["attributes"].get("processingState")) for b in yapilar), reverse=True)
    print("Apple'daki son derlemeler:", son[:4])
    if not son or son[0][0] != int(no):
        sorun.append("daha yeni derleme var")
    for l, x in sorted(gb.bilgi_dilleri(asc, bilgi).items()):
        k = x["attributes"]
        print(f"  gizlilik {l} ({x['id'][:8]}): url {k.get('privacyPolicyUrl')} | text {k.get('privacyPolicyText')!r} | choices {k.get('privacyChoicesUrl')}")
    print("  platformlar:", sorted({(s["attributes"]["platform"], s["attributes"]["versionString"], s["attributes"].get("appVersionState")) for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?limit=50")}))
    nt = rd["attributes"].get("notes") or ""
    hedef = not_guncelle(nt)
    ekler = asc.hepsi(f"/v1/appStoreReviewDetails/{rd['id']}/appStoreReviewAttachments?limit=10")
    print(f"İnceleme notu: {len(nt)} karakter, eski dil cümlesi {nt.count(ESKI_DIL)}, yenisi {nt.count(YENI_DIL)} kez; Tüy cümlesi {nt.count(dn.YENI_CUMLE)}; "
          f"ek dosya {[(e['attributes'].get('fileName', '').rsplit('.', 1)[-1], (e['attributes'].get('assetDeliveryState') or {}).get('state')) for e in ekler]}")
    if hedef.count(YENI_DIL) != 1 or hedef.count(OLCUM) != 1 or "recording" in hedef.lower() or hedef.count(dn.YENI_CUMLE) != 1 or len(hedef) > 4000:
        sorun.append("inceleme notu")
    print("Engel:", sorun or "yok")
    if kuru:
        print("NOT-SIFRELI " + sifrele(hedef))
        print("KURU: hiçbir şey değişmedi, gönderilmedi.")
        return 0
    if sorun:
        raise SystemExit("Gönderilmedi.")

    if dener:
        if not bos:
            raise SystemExit("Boş taslak gönderim yok, denenmedi.")
        return deneme(asc, bos, [("appStoreVersion", "appStoreVersions", v["id"])] + [("inAppPurchaseVersion", "inAppPurchaseVersions", i) for i in paket.values()])
    for l, (lid, metin) in tv_eksik(asc, bilgi).items():
        asc.istek("PATCH", f"/v1/appInfoLocalizations/{lid}", {"data": {"type": "appInfoLocalizations", "id": lid, "attributes": {"privacyPolicyText": metin}}})
        print(f"  Apple TV gizlilik metni {l}: yazıldı")
    if tv_eksik(asc, bilgi):
        raise SystemExit("Apple TV gizlilik metni geri okunamadı; gönderilmedi.")
    once = dn.hepsi(asc, uyg, surum, bilgi)[4]

    if hedef != nt:   # "açıklamaları güncel gir"
        asc.istek("PATCH", f"/v1/appStoreReviewDetails/{rd['id']}", {"data": {"type": "appStoreReviewDetails", "id": rd["id"], "attributes": {"notes": hedef}}})
        if dn.inceleme(asc, v["id"])["attributes"].get("notes") != hedef:
            raise SystemExit("İnceleme notu geri okunamadı; gönderilmedi.")
        print("İnceleme notu: dil sayısı, ekran kaydı ve ölçüm satırı güncellendi, geri okundu ok")
        sonra = dn.hepsi(asc, uyg, surum, bilgi)[4]
        if tuy.fark(once, sonra):
            raise SystemExit(f"Beklenmeyen fark {tuy.fark(once, sonra)}; gönderilmedi.")

    gid = bos or asc.istek("POST", "/v1/reviewSubmissions", {"data": {"type": "reviewSubmissions", "attributes": {"platform": "IOS"},
                    "relationships": {"app": {"data": {"type": "apps", "id": uyg}}}}})["data"]["id"]
    istenen = [("appStoreVersion", "appStoreVersions", v["id"])] + [("inAppPurchaseVersion", "inAppPurchaseVersions", i) for i in paket.values()]
    hata = None
    for ilk, tip, i in istenen:
        _, hata = dene(asc, "POST", "/v1/reviewSubmissionItems", {"data": {"type": "reviewSubmissionItems", "relationships": {
            "reviewSubmission": {"data": {"type": "reviewSubmissions", "id": gid}}, ilk: {"data": {"type": tip, "id": i}}}}})
        print(f"  {ilk}: {'eklendi' if not hata else 'EKLENEMEDİ ' + hata}")
        if hata:
            break
    var = ogeler(asc, gid)
    print("Gönderimdeki öğeler:", [(t, s) for t, _, s, _ in var])
    if hata or sorted((t, i) for t, i, _, _ in var) != sorted((t, i) for t, _, i in istenen):
        for _, _, _, oid in var:
            _, h = dene(asc, "DELETE", f"/v1/reviewSubmissionItems/{oid}")
            print("  geri alındı" if not h else "  geri alınamadı " + h[:300])
        print("GÖNDERİLMEDİ: gönderim beklenen beş öğeyle kurulamadı.")
        return 1
    _, hata = dene(asc, "PATCH", f"/v1/reviewSubmissions/{gid}", {"data": {"type": "reviewSubmissions", "id": gid, "attributes": {"submitted": True}}})
    if hata:
        print("Apple gönderimi kabul etmedi:", hata)
    for _ in range(12):
        time.sleep(5)
        g = asc.istek("GET", f"/v1/reviewSubmissions/{gid}")["data"]["attributes"]
        if g.get("state") not in ("READY_FOR_REVIEW",):
            break
    sv = [s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?limit=50") if s["id"] == v["id"]][0]["attributes"]
    print("\nGeri okuma: gönderim", g.get("state"), g.get("submittedDate"), "|", surum, sv.get("appVersionState"), "| yayın", sv.get("releaseType"),
          "| derleme", asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/build")["data"]["attributes"].get("version"))
    for t, i, s, _ in ogeler(asc, gid):
        ek = "" if t == "appStoreVersion" else " " + next(p for p, x in paket.items() if x == i) + " " + asc.istek("GET", f"/v1/inAppPurchaseVersions/{i}")["data"]["attributes"]["state"]
        print(f"  {t}{ek}: {s}")
    for p in tuy.SAYI:
        print(f"  {p}: ürün {asc.istek('GET', '/v2/inAppPurchases/' + urun[p]['id'])['data']['attributes'].get('state')}")
    return 0 if g.get("state") in ("WAITING_FOR_REVIEW", "IN_REVIEW") else 1


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    ap.add_argument("--dene", action="store_true")
    a = ap.parse_args()
    sys.exit(calis(gb.Asc(), os.environ["ASC_APP_ID"], os.environ["SURUM"], os.environ["DERLEME"], a.kuru, a.dene))
