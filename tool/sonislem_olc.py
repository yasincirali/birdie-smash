#!/usr/bin/env python3
"""Son işlem ölçümü (2026-12-19, Game/SonIslem.cs, EkranTuru kip "sonislem").

Kullanım: python3 tool/sonislem_olc.py <ekran-sonuc/rN klasörü>

Her sonislem_<saha>_<kamera>_once/_sonra çifti için:
  - tahmin = önce karesine aynı renk ayarı (SonIslem.Derece) + vinyet uygulanır; artık = sonra − tahmin = parlamanın katkısı.
  - oyuncu elipsleri (sonislem.txt) içinde: parlama artığı (p99, en çok), kenar keskinliği oranı (sonra/önce gradyan toplamı).
    yasin kuralı: oyuncu, raket ve tüy her an net. Kapı: elips içinde parlama p99 ≤ 3 (0–255) ve keskinlik ≥ 0,97.
  - kare geneli: ortalama parlaklık, kırpılmış piksel oranı (≥ 254), parlamanın düştüğü piksel oranı (artık > 6).
Çıkış kodu 1 = kapı kırmızı.
"""
import math
import os
import re
import sys

import numpy as np
from PIL import Image

TON = {  # SonIslem.TON ile aynı: doygunluk, S eğrisi, sıcaklık
    "salon": (1.08, .14, .2), "turnuva": (1.10, .16, .15), "okul": (1.04, .12, .45), "park": (1.08, .14, -.15),
    "neon": (1.14, .16, -.1), "kulup": (1.04, .10, .1), "sokak": (1.06, .14, .35)}
VINYET, VIN_IC, VIN_DIS = .18, .32, .64
HUD_UST, HUD_ALT = .06, .07   # IMGUI HUD son işlemden sonra çizilir: üst/alt şeritler ölçülmez


def derece(c, saha):
    d, k, sc = TON.get(saha, TON["salon"])
    l = (.2126 * c[..., 0] + .7152 * c[..., 1] + .0722 * c[..., 2])[..., None]
    c = l + (c - l) * d
    x = np.clip(c, 0, 1); s = x * x * (3 - 2 * x); c = x + (s - x) * k
    gl = (1 - l) ** 2; il = l ** 2
    c = c + np.array([-.004, 0, .010]) * gl * (1 - max(0, sc)) + np.array([.012, .004, -.008]) * il * (1 + sc)
    return np.clip(c, 0, 1)


def vinyet(h, w):
    y, x = np.mgrid[0:h, 0:w]
    u = (x + .5) / w - .5; v = (y + .5) / h - .5; u = u * (w / h)
    r = np.sqrt(u * u + v * v); t = np.clip((r - VIN_IC) / (VIN_DIS - VIN_IC), 0, 1); t = t * t * (3 - 2 * t)
    return (1 - VINYET * t)[..., None]


def elips_maske(h, w, e):
    cx, cy, rx, ry = e
    y, x = np.mgrid[0:h, 0:w]
    return ((x - cx) / max(rx, 1)) ** 2 + ((y - cy) / max(ry, 1)) ** 2 <= (.75 ** 2)   # tam kapalı çekirdek (yumuşak kenar hariç)


def grad(a):
    g = a.mean(2)
    return np.abs(np.diff(g, axis=0))[:, :-1] + np.abs(np.diff(g, axis=1))[:-1, :]


def main(kl):
    txt = os.path.join(kl, "sonislem.txt")
    elips = {}
    if os.path.exists(txt):
        for satir in open(txt, encoding="utf-8"):
            m = re.match(r"(sonislem_\S+)", satir)
            if not m: continue
            elips[m.group(1)] = [tuple(map(float, e.split(","))) for e in re.findall(r"elips ([\d.\-]+,[\d.\-]+,[\d.\-]+,[\d.\-]+)", satir)]
    kirmizi = []
    print("kare | elips | parlama p99/en çok (elips içi) | keskinlik | kırpık önce→sonra | parlama alanı | ort. parlaklık önce→sonra")
    for f in sorted(os.listdir(kl)):
        if not f.endswith("_once.png") or not f.startswith("sonislem_"): continue
        ad = f[:-9]; fs = os.path.join(kl, ad + "_sonra.png")
        if not os.path.exists(fs): continue
        saha = ad.split("_")[1]
        a = np.asarray(Image.open(os.path.join(kl, f)).convert("RGB")).astype(np.float32) / 255
        b = np.asarray(Image.open(fs).convert("RGB")).astype(np.float32) / 255
        h, w, _ = a.shape
        tahmin = derece(a, saha) * vinyet(h, w)
        art = (b - tahmin).max(2) * 255
        ust, alt = int(h * HUD_UST), int(h * (1 - HUD_ALT))
        ic = np.zeros((h, w), bool)
        for e in elips.get(ad, []): ic |= elips_maske(h, w, e)
        ic[:ust] = False; ic[alt:] = False
        if ic.any():
            p99 = float(np.percentile(art[ic], 99)); enc = float(art[ic].max())
            ga = grad(a)[ic[:-1, :-1]].sum(); gb = grad(b)[ic[:-1, :-1]].sum(); kes = gb / max(ga, 1e-6)
        else:
            p99 = enc = 0; kes = 1
        bant = slice(ust, alt)
        kirp0 = (a[bant].max(2) >= 254 / 255).mean() * 100; kirp1 = (b[bant].max(2) >= 254 / 255).mean() * 100
        alan = (art[bant] > 6).mean() * 100
        l0 = a[bant].mean() * 255; l1 = b[bant].mean() * 255
        print(f"{ad} | {len(elips.get(ad, []))} | {p99:.1f}/{enc:.0f} | {kes:.3f} | %{kirp0:.2f}→%{kirp1:.2f} | %{alan:.2f} | {l0:.1f}→{l1:.1f}")
        if p99 > 3 or kes < .97: kirmizi.append(ad)
    if kirmizi:
        print("KIRMIZI (oyuncu bölgesinde parlama ya da keskinlik kaybı):", ", ".join(kirmizi)); return 1
    print("kapı yeşil: oyuncu/raket/tüy elipslerinde parlama yok, keskinlik korunuyor")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1]))
