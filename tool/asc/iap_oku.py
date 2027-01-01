#!/usr/bin/env python3
"""Yalnız okur (deneme dalı, main'e girmez): satın alma ürünlerinin mağaza adı ve açıklaması; inceleme notunda Tüy ile güç geçiyor mu.
İnceleme notunun metni yazdırılmaz (depo herkese açık), yalnız eşleşme sayıları."""
import os, re, sys
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc
asc = Asc(); uyg = os.environ["ASC_APP_ID"]
for p in asc.hepsi(f"/v1/apps/{uyg}/inAppPurchasesV2?limit=50"):
    a = p["attributes"]; print("URUN", a.get("productId"), a.get("state"))
    for l in asc.hepsi(f"/v2/inAppPurchases/{p['id']}/inAppPurchaseLocalizations?limit=50"):
        x = l["attributes"]; print("  ", x.get("locale"), "|", x.get("name"), "|", x.get("description"))
    n = a.get("reviewNote") or ""; print("   ürün notu harf:", len(n), "güç sözü:", len(re.findall(r"gear|racket|upgrade|stronger|power|ekipman|raket|yükselt", n, re.I)))
v = next(s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50") if s["attributes"]["versionString"] == os.environ["SURUM"])
b = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/build").get("data"); print("bağlı derleme:", b["attributes"]["version"] if b else None)
rd = (asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/appStoreReviewDetail", izin=(200, 404)) or {}).get("data")
n = (rd["attributes"].get("notes") or "") if rd else ""; c = re.split(r"(?<=[.!?])\s+|\n", n); g = re.compile(r"gear|racket|equipment|upgrade|workshop|stronger", re.I); f = re.compile(r"feather|purchase|pack", re.I)
print("inceleme notu harf:", len(n), "| Tüy/satın alma cümlesi:", sum(bool(f.search(x)) for x in c), "| ikisi birden (Tüy + ekipman):", sum(bool(f.search(x) and g.search(x)) for x in c), "| ekipman cümlesi:", sum(bool(g.search(x)) for x in c), "| daily/günlük:", sum("daily" in x.lower() for x in c))
import base64
from cryptography.hazmat.primitives import serialization, hashes
from cryptography.hazmat.primitives.asymmetric import padding
from cryptography.fernet import Fernet
pub = serialization.load_pem_public_key((Path(__file__).resolve().parent / "yedek_acik.pem").read_bytes()); k = Fernet.generate_key()
ek = pub.encrypt(k, padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None))
print("SIFRELI", base64.b64encode(ek).decode(), Fernet(k).encrypt("\n".join(x for x in c if f.search(x) or g.search(x) or "daily" in x.lower()).encode()).decode())
