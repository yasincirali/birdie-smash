#!/usr/bin/env python3
# Temas kapısı (CI): vuruş kliplerinde raket, oyunun topa değdiği karede doğru yerde mi? Smaçta raket tepeyi geçmiş, yatay duruyordu (2026-12-23, #340):
# çevrimdışı hesap temas karesini CLIP_HIT × N almıştı, oyun PlayerView.ClipTime ile yarım kare sonrasını gösteriyor. Burada kare oyunun hesabıyla bulunur.
# python3 tool/temas_kapi.py [-v]   (numpy gerekir)
import sys, os, json, math, numpy as np
K = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); U = K + '/unity/BirdieSmash/Assets/'; R = U + 'Resources/karakter/'; sys.path.insert(0, K + '/tool/karakter/sprint')
from fk import FBXScene; from temas_kare import Temas
MODEL = ['oyuncak', 'oyuncak_kadin', 'oyuncak_guclu', 'oyuncak_uzun', 'kedi', 'tuycuk', 'hamambocegi', 'hamambocegi_erkek', 'panda', 'robot', 'tavsan']
# raketin yatayla açısı (90 = dik, küçük = öne yatık): üstten vuruşlarda insan tekniğinin aralığı, ötekilerde yalnız rapor
SINIR = {'smash': (60, 90), 'jump': (45, 90), 'rth': (60, 100), 'clear': (70, 110), 'drop': (45, 90), 'bh_arka_clear': (70, 130), 'bh_arka_smash': (65, 110), 'bh_arka_drop': (70, 120), 'bh_arka_drive': (60, 120)}
# temastan önce ekranda duran son kare (tekrarda top o an tele geliyor): raket dik ya da hafif geride
ONCE = {'smash': (75, 125), 'jump': (75, 125), 'rth': (80, 135)}
hata = []
pv = open(U + 'BirdieSmash/Game/PlayerView.cs', encoding='utf8').read(); vy = open(U + 'BirdieSmash/Game/VurusYolu.cs', encoding='utf8').read()
if '(ph * n - .5f) / (n - 1)' not in pv: hata.append('PlayerView.ClipTime değişti: tool/karakter/sprint/temas_kare.py aynı hesabı yapmalı')
if 'ClipTime(clip, ph)' not in vy: hata.append('VurusYolu tablosu klip karesine bağlı: satır ClipTime ile bulunmalı')
T = Temas(U + 'BirdieSmash/Core/Match.cs')
for m in MODEL:
    S = FBXScene(R + m + '.fbx'); kf, el = S.byname['raket_kafa__cerceve'], S.byname['hand_r']; satir = []
    for c in json.load(open(R + m + '_clips.json'))['clips']:
        k = c['name']
        if k not in T.HIT or (k not in SINIR and '-v' not in sys.argv): continue
        N = c['last'] - c['first']
        def aci(kare):
            x = c['first'] + kare; a = min(int(x), c['last'] - 1); u = x - a; p = lambda i: (1 - u) * S.world(i, a)[:3, 3] + u * S.world(i, a + 1)[:3, 3]; v = p(kf) - p(el); return math.degrees(math.atan2(v[1], -v[2])) % 360   # dosyada yukarı +Y, ön -Z
        for ad, d, s in (('temasta', T.kare(k, N), SINIR.get(k)), ('temastan önceki karede', T.once(k, N) if k in ONCE else None, ONCE.get(k))):
            if d is None: continue
            y = aci(d); y = y - 360 if y > 270 else y; satir.append('%s%s %.0f°' % (k, '' if ad == 'temasta' else ' önce', y))   # -90..270
            if s and not s[0] <= y <= s[1]: hata.append('%s %s: %s raket %.0f° (olması gereken %d-%d)' % (m, k, ad, y, *s))
    print(m, ' '.join(satir))
if hata: print('\n'.join('HATA ' + h for h in hata)); sys.exit(1)
print('Temas kapısı: tamam.')
