#!/usr/bin/env python3
"""Ürün sayfası başlığı ve arama sonucu görsellerini (App Asset Library, CREATIVE_ASSETS) dil dil yükler.

2026-12-17 (yasin: "Header ve search result görsellerini de dile göre üret ve ona göre gir").
Kaynak: store_listing/gorsel/<dil>/yaratici/{baslik.png, arama.jpg}, tool/magaza_yaratici.py üretir (depoda yok). Yerleşim türü ve grubu sabit yazılmaz; Apple'ın referans
verisinden (appAssetLibraryRefData) okunur, dosya ölçüsü oradaki imageSpecs ile eşlenir.
Her dil için düzenlenebilir sürümün (SURUM) dil kaydındaki eski yaratıcı yerleşimler silinir, yenisi konur.
Ekran görüntülerine, metinlere ve sürüm durumuna DOKUNMAZ. İncelemeye GÖNDERMEZ.

MOD=kesif: referans veriyi ve mevcut yerleşimleri yazar. MOD=kuru: ne yapacağını yazar. MOD=uygula: yükler.
"""
import json
import os
import sys
import time
from pathlib import Path

import requests

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc, DUZENLENEBILIR, durum_of, klasor, GORSEL  # noqa: E402

YARATICI = "CREATIVE_ASSETS"


def ref_veri(asc):
    j = asc.istek("GET", "/v1/appAssetLibraryRefData")
    d = j["data"][0] if isinstance(j["data"], list) else j["data"]
    return d["attributes"]


def yaratici_turler(ref):
    """APP_STORE_VERSIONS'ın kabul ettiği, CREATIVE_ASSETS alan yerleşim türleri -> {tur: {grup: [specId]}}"""
    surum_turleri = {}
    for f in ref.get("features", []):
        if f.get("featureId") == "APP_STORE_VERSIONS":
            for p in f.get("placementPolicies", []):
                surum_turleri[p.get("placementType")] = p.get("groupLimits", [])
    out = {}
    for t in ref.get("placementTypes", []):
        ad = t.get("placementTypeId")
        if YARATICI not in (t.get("acceptsAssetCategories") or []):
            continue
        if ad not in surum_turleri:
            continue
        out[ad] = {m["placementGroupId"]: m.get("specs", []) for m in t.get("specMappings", [])}
    return out, surum_turleri


def kesif(asc, ref, surum_lok):
    print("== features ==")
    for f in ref.get("features", []):
        print(json.dumps(f, ensure_ascii=False)[:3000])
    print("== placementTypes (CREATIVE_ASSETS) ==")
    for t in ref.get("placementTypes", []):
        if YARATICI in (t.get("acceptsAssetCategories") or []):
            print(json.dumps(t, ensure_ascii=False)[:3000])
    print("== universal / creative imageSpecs ==")
    for s in ref.get("imageSpecs", []):
        if s.get("universalAsset") or any("HEADER" in c or "SEARCH" in c or "CARD" in c
                                          for c in s.get("compatiblePlacementTypes", [])):
            print(json.dumps(s, ensure_ascii=False))
    print("== placementProfileGroups (ilk 80) ==")
    for g in ref.get("placementProfileGroups", [])[:80]:
        print(json.dumps(g, ensure_ascii=False))
    print("== mevcut yerleşimler ==")
    for lok in surum_lok:
        pl = asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/placements?limit=200")
        say = {}
        for p in pl:
            k = (p["attributes"].get("placementType"), p["attributes"].get("placementGroup"))
            say[k] = say.get(k, 0) + 1
        print(lok["attributes"]["locale"], {f"{a}/{b}": n for (a, b), n in say.items()})
        yar = asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/placements?include=image&limit=200")
        for p in yar:
            if p["attributes"].get("placementType") in ("PRODUCT_PAGE_HEADER_ASSET", "APP_STORE_SEARCH_RESULTS_ASSET"):
                rel = (p.get("relationships", {}).get("image") or {}).get("data")
                if rel:
                    im = asc.istek("GET", f"/v1/appAssetLibraryImages/{rel['id']}")["data"]["attributes"]
                    ia = im.get("imageAsset") or {}
                    if ia.get("templateUrl"):
                        Path("yaratici_mevcut").mkdir(exist_ok=True)
                        u = ia["templateUrl"].replace("{w}", str(ia["width"])).replace("{h}", str(ia["height"])) \
                            .replace("{f}", "png")
                        r = requests.get(u, timeout=120)
                        if r.ok:
                            (Path("yaratici_mevcut") / f"{lok['attributes']['locale']}_{im.get('fileName')}.png") \
                                .write_bytes(r.content)
                    print("  ", p["attributes"]["placementType"], im.get("fileName"), im.get("state"),
                          im.get("specId"), (im.get("imageAsset") or {}).get("templateUrl"))


def yerel_dosyalar():
    from PIL import Image
    out = {}
    for d in sorted(p.name for p in GORSEL.iterdir() if p.is_dir()):
        kl = GORSEL / d / "yaratici"
        if kl.is_dir():
            out[d] = [(f, Image.open(f).size, Image.open(f).mode) for f in sorted(list(kl.glob("*.png")) +
                                                                                   list(kl.glob("*.jpg")))]
    return out


def spec_bul(ref, specler, olcu):
    tablo = {s["specId"]: s for s in ref.get("imageSpecs", [])}
    for sid in specler:
        s = tablo.get(sid)
        if not s:
            continue
        dm = s["dimensions"]
        en, boy = (int(x) for x in s.get("aspectRatio", "0:0").split(":"))
        if en and abs(olcu[0] / olcu[1] - en / boy) > 0.01:
            continue
        if dm["minWidth"] <= olcu[0] <= dm["maxWidth"] and dm["minHeight"] <= olcu[1] <= dm["maxHeight"]:
            return s
    return None


def yukle(asc, kutuphane, dosya, ad):
    b = dosya.read_bytes()
    j = asc.istek("POST", "/v1/appAssetLibraryImages", {"data": {"type": "appAssetLibraryImages",
        "attributes": {"fileName": dosya.name, "fileSize": len(b), "category": YARATICI, "referenceName": ad},
        "relationships": {"assetLibrary": {"data": {"type": "appAssetLibraries", "id": kutuphane}}}}})
    iid = j["data"]["id"]
    for op in j["data"]["attributes"].get("uploadOperations") or []:
        bas, uz = op["offset"], op["length"]
        h = {x["name"]: x["value"] for x in op.get("requestHeaders", [])}
        r = requests.request(op["method"], op["url"], data=b[bas:bas + uz], headers=h)
        if r.status_code >= 300:
            raise SystemExit(f"parça yüklenemedi ({dosya}): {r.status_code}")
    asc.istek("PATCH", f"/v1/appAssetLibraryImages/{iid}", {"data": {"type": "appAssetLibraryImages", "id": iid,
        "attributes": {"uploaded": True}}})
    return iid


def bekle(asc, iid, ad):
    for _ in range(60):
        at = asc.istek("GET", f"/v1/appAssetLibraryImages/{iid}")["data"]["attributes"]
        if at["state"] in ("PREPARE_FOR_SUBMISSION", "APPROVED"):
            return at
        if at["state"] == "FAILED":
            raise SystemExit(f"{ad}: işlenemedi {at.get('stateDetails')}")
        time.sleep(5)
    raise SystemExit(f"{ad}: işlenmesi bitmedi")


def main():
    mod = os.environ.get("MOD", "kuru")
    surum = os.environ["SURUM"].strip()
    uyg = os.environ["ASC_APP_ID"]
    asc = Asc()
    ref = ref_veri(asc)

    srm = [s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
           if s["attributes"]["versionString"] == surum]
    if not srm:
        raise SystemExit(f"{surum} bulunamadı")
    srm = srm[0]
    if durum_of(srm) not in DUZENLENEBILIR:
        raise SystemExit(f"{surum} düzenlenemez durumda: {durum_of(srm)}")
    lok = asc.hepsi(f"/v1/appStoreVersions/{srm['id']}/appStoreVersionLocalizations?limit=50")
    print(f"Sürüm {surum} ({durum_of(srm)}), diller: {sorted(l['attributes']['locale'] for l in lok)}")

    if mod == "kesif":
        kesif(asc, ref, lok)
        return

    turler, limitler = yaratici_turler(ref)
    print("Yaratıcı yerleşim türleri:", {t: list(g) for t, g in turler.items()})
    yerel = yerel_dosyalar()
    kutuphane = asc.istek("GET", f"/v1/apps/{uyg}/assetLibrary")["data"]["id"]

    sadece = {x.strip() for x in os.environ.get("SADECE", "").split(",") if x.strip()}
    plan = []  # (lok, dosya, tur, grup)
    for l in lok:
        loc = l["attributes"]["locale"]
        if sadece and loc not in sadece:
            print(f"{loc}: SADECE dışında, dokunulmadı")
            continue
        d = klasor(loc)
        if d not in yerel:
            print(f"{loc}: yerel yaratıcı görsel yok, atlandı")
            continue
        for f, olcu, renk in yerel[d]:
            assert renk == "RGB", f"{f}: alfa/renk kipi {renk}"
            for tur, gruplar in turler.items():
                for grup, specler in gruplar.items():
                    s = spec_bul(ref, specler, olcu)
                    if s and f.suffix.lstrip(".") not in "".join(s.get("fileExtensions", [])):
                        s = None
                    if s:
                        plan.append((l, f, tur, grup, s["shortName"]))
    for l, f, tur, grup, sn in plan:
        print(f"PLAN {l['attributes']['locale']}: {f.parent.parent.name}/{f.name} -> {tur}/{grup} ({sn})")
    if mod != "uygula":
        print("Kuru çalıştırma: hiçbir şey değişmedi. İncelemeye GÖNDERİLMEDİ.")
        return

    yuklenen = {}
    for l, f, tur, grup, _ in plan:
        if f not in yuklenen:
            yuklenen[f] = yukle(asc, kutuphane, f, f"{f.parent.parent.name} {f.stem}")
    for f, iid in yuklenen.items():
        bekle(asc, iid, f.name)
    # eski yaratıcı yerleşimleri sil, yenilerini koy
    hedefler = {(l["id"], tur, grup) for l, _, tur, grup, _ in plan}
    for lid, tur, grup in hedefler:
        for p in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lid}/placements?filter[placementType]={tur}"
                           f"&filter[placementGroup]={grup}&limit=50"):
            asc.istek("DELETE", f"/v1/appAssetLibraryPlacements/{p['id']}")
    for l, f, tur, grup, _ in plan:
        asc.istek("POST", "/v1/appAssetLibraryPlacements", {"data": {"type": "appAssetLibraryPlacements",
            "attributes": {"placementType": tur, "placementGroup": grup},
            "relationships": {"image": {"data": {"type": "appAssetLibraryImages", "id": yuklenen[f]}},
                              "appStoreVersionLocalization": {"data": {"type": "appStoreVersionLocalizations",
                                                                       "id": l["id"]}}}}})
    print("== doğrulama ==")
    for l in lok:
        pl = asc.hepsi(f"/v1/appStoreVersionLocalizations/{l['id']}/placements?include=image&limit=200")
        yar = [p for p in pl if p["attributes"]["placementType"] in turler]
        print(l["attributes"]["locale"], [(p["attributes"]["placementType"], p["attributes"]["placementGroup"],
                                           p["attributes"]["state"]) for p in yar])
    print("İncelemeye GÖNDERİLMEDİ.")


if __name__ == "__main__":
    main()
