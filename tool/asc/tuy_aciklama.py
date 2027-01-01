#!/usr/bin/env python3
"""Dört Tüy paketinin App Store açıklaması (2027-01-01, yasin: "Evet, değiştir").

Satın alınan Tüy artık yalnız görünüm aldığı için açıklama "Kıyafet ve görünüm için" olur (yalnız tr ve en-US).
Onaylı ürüne DOKUNMAZ: her ürüne yeni taslak sürüm (inAppPurchaseVersions, PREPARE_FOR_SUBMISSION) açılır, metin oraya
yazılır; yayındaki metin inceleme onayına kadar sürer. Ürün adı aynı kopyalanır. Fiyat, ülke, Reklamsız, 1.0.2 değişmez.
İncelemeye GÖNDERMEZ. --kuru yalnız okur. Her üründen sonra denetler; beklenmeyen bir değişiklikte sıradakine geçmez.
"""
import argparse
import hashlib
import json
import os
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc  # noqa: E402

SAYI = {"tuy1000": ("1.000", "1,000"), "tuy3500": ("3.500", "3,500"), "tuy8000": ("8.000", "8,000"), "tuy20000": ("20.000", "20,000")}
ESKI = {"tr": "Ekipman ve gelişim için {} Tüy.", "en-US": "{} Feathers for gear and upgrades."}
YENI = {"tr": "Kıyafet ve görünüm için {} Tüy.", "en-US": "{} Feathers for outfits and looks."}
DILLER = ("tr", "en-US")


def metin(kalip, pid, loc):
    return kalip[loc].format(SAYI[pid][DILLER.index(loc)])


def surumler(asc, uid):
    return sorted(asc.hepsi(f"/v2/inAppPurchases/{uid}/versions?limit=50"), key=lambda s: s["attributes"].get("version") or 0)


def diller(asc, sid):
    return {l["attributes"]["locale"]: l for l in asc.hepsi(f"/v1/inAppPurchaseVersions/{sid}/localizations?limit=50")}


def yalin(d):
    return {k: (l["attributes"].get("name"), l["attributes"].get("description")) for k, l in sorted(d.items())}


def parmak(x):
    return hashlib.md5(json.dumps(x, sort_keys=True).encode()).hexdigest()[:10]


def fotograf(asc, uyg, urunler):
    """Değişmemesi gereken her şey."""
    f = {}
    for pid, u in urunler.items():
        uid = u["id"]
        f[f"{pid} ürün"] = asc.istek("GET", f"/v2/inAppPurchases/{uid}")["data"]["attributes"]
        fi = asc.istek("GET", f"/v1/inAppPurchasePriceSchedules/{uid}/manualPrices?include=inAppPurchasePricePoint,territory&limit=200", izin=(200, 404))
        f[f"{pid} fiyat"] = parmak([[d.get("id"), d.get("attributes")] for d in fi.get("data", [])])
        ul = asc.istek("GET", f"/v1/inAppPurchaseAvailabilities/{uid}/availableTerritories?limit=200", izin=(200, 404))
        f[f"{pid} ülke"] = (len(ul.get("data", [])), parmak(sorted(d["id"] for d in ul.get("data", []))))
        f[f"{pid} onaylı sürüm"] = [(s["attributes"], yalin(diller(asc, s["id"]))) for s in surumler(asc, uid)
                                     if s["attributes"]["state"] != "PREPARE_FOR_SUBMISSION"]
    f["inceleme kayıtları"] = sorted((r["id"], str(r["attributes"].get("state"))) for r in asc.hepsi(f"/v1/reviewSubmissions?filter[app]={uyg}&limit=50"))
    f["uygulama sürümleri"] = sorted((s["attributes"]["versionString"], str(s["attributes"].get("appVersionState")))
                                      for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?limit=50"))
    return f


def fark(a, b):
    return [k for k in sorted(set(a) | set(b)) if a.get(k) != b.get(k)]


def calis(asc, uyg, kuru):
    hepsi = {u["attributes"]["productId"]: u for u in asc.hepsi(f"/v1/apps/{uyg}/inAppPurchasesV2?limit=50")}
    kisa = {p: next((k for k in hepsi if k == p or k.endswith("." + p)), None) for p in SAYI}
    if None in kisa.values():
        raise SystemExit(f"ürün bulunamadı: {kisa} / {sorted(hepsi)}")
    once = fotograf(asc, uyg, hepsi)
    plan = {}
    for pid, u in hepsi.items():
        print(f"\n{pid}: {u['attributes'].get('state')}, {once[pid + ' ülke'][0]} ülke")
        for s in surumler(asc, u["id"]):
            gor = asc.hepsi(f"/v1/inAppPurchaseVersions/{s['id']}/images?limit=10")
            print(f"  sürüm {s['attributes'].get('version')} {s['attributes']['state']}, görsel {len(gor)}")
            for loc, (ad, ac) in yalin(diller(asc, s["id"])).items():
                print(f"    {loc}: {ad} | {ac}")
    print("\nİnceleme kayıtları:", [d for _, d in once["inceleme kayıtları"]], "| sürümler:", once["uygulama sürümleri"])
    for p, tam in kisa.items():
        u = hepsi[tam]
        if u["attributes"].get("state") != "APPROVED":
            raise SystemExit(f"{p}: durum {u['attributes'].get('state')}, APPROVED değil; dokunulmadı.")
        sl = surumler(asc, u["id"])
        onayli = [s for s in sl if s["attributes"]["state"] == "APPROVED"]
        taslak = [s for s in sl if s["attributes"]["state"] == "PREPARE_FOR_SUBMISSION"]
        baska = [s["attributes"]["state"] for s in sl if s["attributes"]["state"] in ("READY_FOR_REVIEW", "WAITING_FOR_REVIEW", "IN_REVIEW", "ACCEPTED")]
        if not onayli or baska or len(taslak) > 1:
            raise SystemExit(f"{p}: beklenmeyen sürüm hâli {[s['attributes'] for s in sl]}; dokunulmadı.")
        d = yalin(diller(asc, onayli[-1]["id"]))
        for loc in DILLER:
            if loc not in d or d[loc][1] not in (metin(ESKI, p, loc), metin(YENI, p, loc)):
                raise SystemExit(f"{p} {loc}: beklenen eski metin değil: {d.get(loc)}; dokunulmadı.")
        plan[p] = (u["id"], d, taslak[0]["id"] if taslak else None, tam)
    if kuru:
        print("KURU: hiçbir şey değişmedi. İncelemeye GÖNDERİLMEDİ.")
        return 0

    for p, (uid, d, tid, tam) in plan.items():
        if not tid:
            tid = asc.istek("POST", "/v1/inAppPurchaseVersions", {"data": {"type": "inAppPurchaseVersions", "relationships": {
                "inAppPurchase": {"data": {"type": "inAppPurchases", "id": uid}}}}})["data"]["id"]
            print(f"\n{p}: taslak sürüm açıldı")
        hedef = {loc: (ad, metin(YENI, p, loc) if loc in DILLER else ac) for loc, (ad, ac) in d.items()}
        var = diller(asc, tid)
        for loc, (ad, ac) in hedef.items():
            if loc not in var:
                asc.istek("POST", "/v2/inAppPurchaseLocalizations", {"data": {"type": "inAppPurchaseLocalizations",
                    "attributes": {"locale": loc, "name": ad, "description": ac},
                    "relationships": {"version": {"data": {"type": "inAppPurchaseVersions", "id": tid}}}}})
            elif var[loc]["attributes"].get("description") != ac:
                asc.istek("PATCH", f"/v2/inAppPurchaseLocalizations/{var[loc]['id']}", {"data": {"type": "inAppPurchaseLocalizations",
                    "id": var[loc]["id"], "attributes": {"description": ac}}})
        son = yalin(diller(asc, tid))
        st = asc.istek("GET", f"/v1/inAppPurchaseVersions/{tid}")["data"]["attributes"]["state"]
        f = fark(once, fotograf(asc, uyg, hepsi))
        print(f"{p}: taslak {st}", son, "| metin", "ok" if son == hedef else "FARKLI", "| öteki her şey", "AYNI" if not f else f)
        if son != hedef or st != "PREPARE_FOR_SUBMISSION" or f:
            raise SystemExit("Beklenmeyen hâl: sıradaki ürüne geçilmedi.")
    print("\nDört paket tamam. Yayındaki metin, fiyat, ülke, Reklamsız ve 1.0.2 aynı. İncelemeye GÖNDERİLMEDİ.")
    return 0


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--kuru", action="store_true")
    sys.exit(calis(Asc(), os.environ["ASC_APP_ID"], ap.parse_args().kuru))
