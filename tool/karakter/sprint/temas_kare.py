# Oyunun gösterdiği temas karesi: Core/Match.cs CLIP_HIT ve CLIP_N, PlayerView.ClipTime ile aynı hesap. CLIP_HIT × N YANLIŞ (yarım kareye kadar erken; hızlı smaçta 50 cm).
import re
def tablo(s, ad): i = s.index(ad + ' ='); return {k: float(v) for k, v in re.findall(r'\{"(\w+)",\s*([\d.]+)f?\}', s[i:s.index('};', i)])}
class Temas:
    def __init__(s, mcs): t = open(mcs, encoding='utf8').read(); s.HIT, s.N = tablo(t, 'CLIP_HIT'), tablo(t, 'CLIP_N')
    def kare(s, klip, uzunluk):
        """klibin temas karesi (kesirli, 0 = ilk kare); uzunluk = son kare − ilk kare"""
        h, n = s.HIT[klip], s.N.get(klip, 0); return min(1., max(0., (h * n - .5) / (n - 1) if n > 1 else h)) * uzunluk
    def once(s, klip, uzunluk):
        """temastan önce ekranda duran son kare: üstten vuruşlar tam karede bekler (Match.PickClip), öbürleri temasa dek kesintisiz ilerler"""
        n = s.N.get(klip, 0); return (int(s.HIT[klip] * n) - 1) / (n - 1) * uzunluk
