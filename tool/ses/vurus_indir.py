#!/usr/bin/env python3
# Maç seslerinin kaynak kayıtlarını indirir (vurus_uret.py'nin girdisi): python3 tool/ses/vurus_indir.py <klasör>
# Freesound'un asıl dosyaları hesap ister; sitenin herkese açık yüksek kaliteli önizlemesi (Ogg, 18 kHz'e kadar) alınır.
# Yeni kayıt eklemeden önce sayfasındaki lisansı oku: yalnız CC0 ya da CC BY. README.md, lisanslar.txt ve ucuncu_taraf.md birlikte değişir.
import os, subprocess, sys, time
FS = {379325: 7020229, 499399: 10822577, 497962: 10813207, 324244: 4157407, 418533: 8333239, 648518: 13590170, 555240: 12420195,
      788265: 16382061, 68247: 357009, 128103: 2338419, 367958: 1218676, 481780: 8432823, 764320: 11744683, 488472: 9616576}
k = sys.argv[1]; os.makedirs(k, exist_ok=True)
for no, sahip in FS.items():
    f = os.path.join(k, '%d.ogg' % no)
    if not os.path.exists(f):
        subprocess.run(['curl', '-sfL', '-m', '60', '-o', f + '.t', 'https://cdn.freesound.org/previews/%d/%d_%d-hq.ogg' % (no // 1000, no, sahip)], check=True); os.rename(f + '.t', f); time.sleep(1)
v = os.path.join(k, 'VCSL')
if not os.path.exists(v):
    subprocess.run(['git', 'clone', '-q', '--filter=blob:none', '--sparse', 'https://github.com/sgossner/VCSL', v], check=True)
    subprocess.run(['git', '-C', v, 'sparse-checkout', 'set', '--no-cone', '/Idiophones/Struck Idiophones/Vibraphone/Hard Mallets/'], check=True); subprocess.run(['git', '-C', v, 'checkout', '-q', '7f9e4b5'], check=True)
