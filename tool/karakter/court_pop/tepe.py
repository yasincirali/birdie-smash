# Saçın üstüne oturan şapkaların (Vak Vak, Tüy Tacı) yeri: her saçın tepe yüksekliği → tool/veri/karakter.json sac_model[].tepe.
#   python3 tool/karakter/court_pop/tepe.py [yaz]     ("yaz" yoksa yalnız basar; sonra node tool/veri_kopyala.js)
# s_* saçlar SacAg'nin beden farkıyla ölçülür; boyu başka olan bedende (kadın Sprint, uzun) tepe_<tip> yazılır. cp_* cevir.py'den,
# Sprint ve Kel FBX'ten ölçüldü, burada değişmez.
import os, re, sys
import numpy as np
B = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [B, os.path.join(B, '..', 'sprint', 'dolap')]
import beden, kitap
from cevir import yukseklik
from ortak import AKS, KOK
SIFIR = .82   # tepe y = 0'ın birim baş yüksekliği (şapkanın tabanı)
def boy(ad, bd):
    V, _, _, L, ne = kitap.oku(AKS + ad + '.bytes'); T = np.concatenate([l[2] for l in L]); V = beden.uygula(V, ne, bd); H = yukseklik(V[:, [0, 2, 1]], T, 0, -.07, .33); H = H[H > -5]
    return round(float(np.median(H)) - SIFIR, 3) + 0.
if __name__ == '__main__':
    p = os.path.join(KOK, 'tool', 'veri', 'karakter.json'); s = open(p, encoding='utf-8', newline='').read()
    for m in re.finditer(r'"id": "(\w+)"[^\n]*"aks": "(s_\w+)"[^\n]*?(, "tepe": \[[^\]]*\](?:, "tepe_\w+": [-\d.]+)*)', s):
        y = boy(m[2], 'oyuncak'); t = f', "tepe": [0, {y}, 0.068]'
        for tip in ('kadin', 'uzun'):
            h = boy(m[2], 'oyuncak_' + tip)
            if abs(h - y) > .04: t += f', "tepe_{tip}": {h}'
        print(m[1], t[2:], '| eski', m[3][2:]); s = s.replace(m[0], m[0].replace(m[3], t))
    if 'yaz' in sys.argv: open(p, 'w', encoding='utf-8', newline='').write(s)
