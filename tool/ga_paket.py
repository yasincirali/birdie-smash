#!/usr/bin/env python3
# GameAnalytics paketini Unity manifest'ine ekler (2026-12-14, Game/OlcumUnity). Yalnız ios-testflight.yml çağırır ve yalnız
# GA_GAME_KEY ile GA_SECRET_KEY GitHub sırları tanımlıysa: sırlar yokken TestFlight derlemesi bugünküyle aynı kalır (paket
# yok, BIRDIE_GA simgesi yok, olaylar yalnız geliştirici günlüğünde).
# Sürüm (2026-12-14 uyum düzeltmesi): GA_SURUM OpenUPM'de yoksa aynı ana sürümün (8.x) en yenisi alınır; kayıt okunamazsa ya
# da paket hiç yoksa manifest'e DOKUNULMAZ (çözülemeyen paket Unity'yi açılışta durdururdu). O zaman CiBuild paketi bulamaz,
# ölçüm kapalı kalır ve derleme yine biter.
# Kullanım: python3 tool/ga_paket.py unity/BirdieSmash/Packages/manifest.json [--surumler dosya.json  (deneme için)]
import json, sys, urllib.request

GA_PAKET, GA_SURUM, GA_KAPSAM = "com.gameanalytics.sdk", "8.3.0", "com.gameanalytics"
KAYIT = "https://package.openupm.com"

def surum_sec(surumler):
    if GA_SURUM in surumler:
        return GA_SURUM
    ana = GA_SURUM.split(".")[0]
    def anahtar(v):
        try:
            return tuple(int(x) for x in v.split("."))
        except ValueError:
            return None
    ayni = [v for v in surumler if v.split(".")[0] == ana and anahtar(v) is not None]
    return max(ayni, key=anahtar) if ayni else None

def kayit_oku():
    istek = urllib.request.Request(KAYIT + "/" + GA_PAKET, headers={"Accept": "application/json"})
    with urllib.request.urlopen(istek, timeout=30) as y:
        return list(json.load(y).get("versions", {}).keys())

def main(yol, surumler=None):
    try:
        if surumler is None:
            surumler = kayit_oku()
    except Exception as e:
        print("::warning::GameAnalytics: OpenUPM okunamadı (" + str(e) + "); paket eklenmedi, ölçüm kapalı")
        return
    surum = surum_sec(surumler)
    if surum is None:
        print("::warning::GameAnalytics: OpenUPM'de " + GA_PAKET + " " + GA_SURUM.split(".")[0] + ".x yok; paket eklenmedi, ölçüm kapalı")
        return
    with open(yol, encoding="utf-8") as f:
        m = json.load(f)
    m.setdefault("dependencies", {})[GA_PAKET] = surum
    kayitlar = m.setdefault("scopedRegistries", [])
    openupm = next((r for r in kayitlar if r.get("url") == KAYIT), None)
    if openupm is None:
        openupm = {"name": "package.openupm.com", "url": KAYIT, "scopes": []}
        kayitlar.append(openupm)
    if GA_KAPSAM not in openupm.setdefault("scopes", []):
        openupm["scopes"].append(GA_KAPSAM)
    with open(yol, "w", encoding="utf-8") as f:
        json.dump(m, f, indent=2, ensure_ascii=False)
        f.write("\n")
    print("GameAnalytics " + surum + " manifest'e eklendi")

if __name__ == "__main__":
    a = sys.argv[1:]
    s = None
    if "--surumler" in a:
        i = a.index("--surumler"); s = json.load(open(a[i + 1], encoding="utf-8")); del a[i:i + 2]
    main(a[0], s)
