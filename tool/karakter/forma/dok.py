# Maske dokularını üretir: python3 -I dok.py <pkl> <çıktı klasörü> [desen ...]
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from PIL import Image
from yerlesim import koordinat
from desenler import DESEN, DIKISSIZ, Alan
SS = 3; W, H = 1024, 512
def alan(pkl, W=W * SS, H=H * SS):
    o = '/tmp/forma_koord_%d.npz' % W
    if os.path.exists(o) and os.path.getmtime(o) > os.path.getmtime(pkl): d = np.load(o); import pickle; return d['yer'], d['bol'], d['dolu'], pickle.load(open(pkl, 'rb'))['B']
    yer, bol, _, _, dolu, B = koordinat(pkl, W, H); np.savez(o, yer=yer, bol=bol, dolu=dolu); return yer, bol, dolu, B
if __name__ == '__main__':
    A = alan(sys.argv[1]); os.makedirs(sys.argv[2], exist_ok=True)
    for ad in sys.argv[3:] or DESEN:
        s = Alan(*A); DESEN[ad](s); m = s.bitir(ad not in DIKISSIZ); m = m.reshape(H, SS, W, SS, 3).mean((1, 3)); Image.fromarray((m * 255 + .5).astype('uint8')[::-1]).save(os.path.join(sys.argv[2], 'forma_%s.png' % ad), optimize=True); print(ad)
