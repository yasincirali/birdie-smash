#!/usr/bin/env python3
# GameAnalytics paketini Unity manifest'ine ekler (2026-12-14, Game/OlcumUnity). Yalnız ios-testflight.yml çağırır ve yalnız
# GA_GAME_KEY ile GA_SECRET_KEY GitHub sırları tanımlıysa: sırlar yokken TestFlight derlemesi bugünküyle aynı kalır (paket
# yok, BIRDIE_GA simgesi yok, olaylar yalnız geliştirici günlüğünde). Sürüm tek yerde: GA_SURUM.
# Kullanım: python3 tool/ga_paket.py unity/BirdieSmash/Packages/manifest.json
import json, sys

GA_PAKET, GA_SURUM, GA_KAPSAM = "com.gameanalytics.sdk", "8.3.0", "com.gameanalytics"

def main(yol):
    with open(yol, encoding="utf-8") as f:
        m = json.load(f)
    m.setdefault("dependencies", {})[GA_PAKET] = GA_SURUM
    kayitlar = m.setdefault("scopedRegistries", [])
    openupm = next((r for r in kayitlar if r.get("url") == "https://package.openupm.com"), None)
    if openupm is None:
        openupm = {"name": "package.openupm.com", "url": "https://package.openupm.com", "scopes": []}
        kayitlar.append(openupm)
    if GA_KAPSAM not in openupm.setdefault("scopes", []):
        openupm["scopes"].append(GA_KAPSAM)
    with open(yol, "w", encoding="utf-8") as f:
        json.dump(m, f, indent=2, ensure_ascii=False)
        f.write("\n")
    print("GameAnalytics " + GA_SURUM + " manifest'e eklendi")

if __name__ == "__main__":
    main(sys.argv[1])
