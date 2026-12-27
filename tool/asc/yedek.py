#!/usr/bin/env python3
"""Düzenlenebilir sürümün mağaza karelerini ve dil metinlerini YEDEKLER (yalnız okur, hiçbir şey değiştirmez).

2026-12-25 (1.0.2'ye 312 bağlanmadan ve kareler yenilenmeden önce). Çıktı YEDEK_KLASOR/<dil>/<tip>/NN_<ad>.<uzantı>
ve <dil>/metin.json (whatsNew, promotionalText, description, keywords, supportUrl, marketingUrl) + ozet.txt.
Önizlemelerin listesi yazılır (videolar indirilmez). İnceleme notu yazdırılmaz (depo herkese açık); yalnız
tool/asc/yedek_acik.pem açık anahtarıyla şifrelenmiş olarak inceleme.sifreli dosyasına yazılır (özel anahtar depoda yok).
Ortam: ASC_*, SURUM, YEDEK_KLASOR.
"""
import json
import os
import sys
from pathlib import Path

import requests

sys.path.insert(0, str(Path(__file__).resolve().parent))
from ekran_goruntuleri import Asc  # noqa: E402

ALAN = ["whatsNew", "promotionalText", "description", "keywords", "supportUrl", "marketingUrl"]


def main():
    surum, uyg = os.environ["SURUM"], os.environ["ASC_APP_ID"]
    kok = Path(os.environ["YEDEK_KLASOR"]); kok.mkdir(parents=True, exist_ok=True)
    asc = Asc(); oz = []
    v = next(s for s in asc.hepsi(f"/v1/apps/{uyg}/appStoreVersions?filter[platform]=IOS&limit=50")
             if s["attributes"]["versionString"] == surum)
    at = v["attributes"]; oz.append(f"{surum}: {at.get('appVersionState') or at.get('appStoreState')}")
    try:
        b = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/build").get("data")
        oz.append(f"bağlı derleme: {b['attributes']['version'] if b else 'yok'}")
    except SystemExit as e:
        oz.append(f"bağlı derleme okunamadı: {str(e)[:80]}")
    try:
        rd = asc.istek("GET", f"/v1/appStoreVersions/{v['id']}/appStoreReviewDetail", izin=(200, 404))
        rd = (rd or {}).get("data")
        not_ = (rd["attributes"].get("notes") or "") if rd else ""
        oz.append(f"inceleme notu: {len(not_)} harf (şifreli)")
        from cryptography.hazmat.primitives import serialization, hashes
        from cryptography.hazmat.primitives.asymmetric import padding
        from cryptography.fernet import Fernet
        pub = serialization.load_pem_public_key((Path(__file__).resolve().parent / "yedek_acik.pem").read_bytes())
        k = Fernet.generate_key()
        ek = pub.encrypt(k, padding.OAEP(mgf=padding.MGF1(hashes.SHA256()), algorithm=hashes.SHA256(), label=None))
        (kok / "inceleme.sifreli").write_bytes(ek.hex().encode() + b"\n" + Fernet(k).encrypt(not_.encode()))
    except Exception as e:  # yedeğin geri kalanı yine yazılsın
        oz.append(f"inceleme notu yedeklenemedi: {type(e).__name__}")
    for lok in asc.hepsi(f"/v1/appStoreVersions/{v['id']}/appStoreVersionLocalizations?limit=50"):
        loc = lok["attributes"]["locale"]; d = kok / loc; d.mkdir(exist_ok=True)
        (d / "metin.json").write_text(json.dumps({k: lok["attributes"].get(k) for k in ALAN}, ensure_ascii=False, indent=1))
        for s in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/appScreenshotSets?limit=50"):
            tip = s["attributes"]["screenshotDisplayType"]; kl = d / tip; kl.mkdir(exist_ok=True)
            kar = asc.hepsi(f"/v1/appScreenshotSets/{s['id']}/appScreenshots?limit=50")
            for i, k in enumerate(kar, 1):
                a = k["attributes"]; ia = a.get("imageAsset") or {}
                ad = a.get("fileName") or f"kare{i}.png"; uz = ad.rsplit(".", 1)[-1] if "." in ad else "png"
                url = (ia.get("templateUrl") or "").replace("{w}", str(ia.get("width"))).replace("{h}", str(ia.get("height"))).replace("{f}", uz)
                if url:
                    r = requests.get(url, timeout=120)
                    if r.ok:
                        (kl / f"{i:02d}_{ad}").write_bytes(r.content)
            oz.append(f"{loc} {tip}: {len(kar)} kare {[k['attributes'].get('fileName') for k in kar]}")
            oz.append(f"{loc} {tip} md5: {[(k['attributes'].get('sourceFileChecksum') or '')[:12] for k in kar]}")
        for s in asc.hepsi(f"/v1/appStoreVersionLocalizations/{lok['id']}/appPreviewSets?limit=50"):
            on = asc.hepsi(f"/v1/appPreviewSets/{s['id']}/appPreviews?limit=50")
            oz.append(f"{loc} önizleme {s['attributes']['previewType']}: {[p['attributes'].get('fileName') for p in on]}")
        oz.append(f"{loc} whatsNew: {len(lok['attributes'].get('whatsNew') or '')} harf")
    (kok / "ozet.txt").write_text("\n".join(oz) + "\n"); print("\n".join(oz))


if __name__ == "__main__":
    main()
