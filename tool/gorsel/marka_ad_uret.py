# Menüdeki kelime logosu (Resources/ui/marka_ad.png; 2026-12-19, yasin gelişim listesi #10: "kelime logosu").
# Oyna'nın ilk açılış başlığında "Birdie Smash" düz Baloo yazısıydı; açılış perdesindeki ad ise iki tonlu, konturlu,
# derinlikli ve uçuş yaylı (tool/acilis_ad_uret.py). Perde sönüp menü gelince marka başka bir yazıya dönüşüyordu. Bu betik
# açılışın üç katmanını (StreamingAssets/acilis_ad_*.png, 4° eğik) üst üste koyar, saydam payı kırpar ve menü boyuna indirir:
# menüde 236 pt × @3x ≈ 708 px; 768 px genişlik. Boylar 4'e bölünür (ASTC 4×4 blokları tam, DokuAyar "arayuz" sınıfı:
# blok boyuna bölünmeyen doku 21 Kas'ta build'e sıkıştırılmadan girmişti). StreamingAssets kopyası açılışta kalır.
# Kullanım (depo kökünden): python3 tool/gorsel/marka_ad_uret.py
import os
from PIL import Image
A = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets') + os.sep
L = [Image.open(A + 'StreamingAssets/acilis_ad_%s.png' % k).convert('RGBA') for k in ('birdie', 'yay', 'smash')]   # Hud.AdCiz sırası
tam = Image.new('RGBA', L[0].size, (0, 0, 0, 0))
for k in L: tam.alpha_composite(k)
tam = tam.crop(tam.getbbox())
GEN = 768; boy = round(tam.height * GEN / tam.width / 4) * 4
out = tam.resize((GEN, boy), Image.LANCZOS)
out.save(A + 'Resources/ui/marka_ad.png', optimize=True)
print('marka_ad.png', out.size, 'oran %.4f' % (boy / GEN))
