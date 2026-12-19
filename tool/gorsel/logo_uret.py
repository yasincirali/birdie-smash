# Menü logosu (Resources/logo.png) uygulama ikonundan (2026-12-19, yasin gelişim listesi #10: "Logo 512 px").
# Eski logo 192 px idi; menüde 84 pt çizildiği için @3x telefonda (252 px) büyütülüp bulanık görünüyordu. Tasarım aynı:
# Stadyum Pop mavisi halkalar + tüy top (BirdieSmash/Icon/AppIcon.png, 1024, alfa yok), köşeler saydam yuvarlak kare.
# Köşe yarıçapı eski logodan ölçüldü: 192 px'te ~42 px (kenarın %21,9'u); kenar 4× örneklenip küçültülür (yumuşak kenar).
# 512 = 2'nin kuvveti, ASTC 4×4 blokları tam (DokuAyar "arayuz" sınıfı). App Store ikonuna dokunulmaz.
# Kullanım (depo kökünden): python3 tool/gorsel/logo_uret.py
import os
from PIL import Image, ImageDraw
A = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets') + os.sep
N, SS, R = 512, 4, .219
ikon = Image.open(A + 'BirdieSmash/Icon/AppIcon.png').convert('RGB').resize((N, N), Image.LANCZOS)
m = Image.new('L', (N * SS, N * SS), 0)
ImageDraw.Draw(m).rounded_rectangle((0, 0, N * SS - 1, N * SS - 1), radius=round(R * N * SS), fill=255)
out = ikon.convert('RGBA'); out.putalpha(m.resize((N, N), Image.LANCZOS))
out.save(A + 'Resources/logo.png', optimize=True)
print('logo.png', out.size)
