#!/bin/bash
# Bir pozu bpy ile üç açıdan çizer (olc.sh bir kez çalışmış olmalı):  ciz.sh model hareket t     örn. ciz.sh kedi ucak 1.00
# Çıktı: $OLC_IS/ciz/<model>_<hareket>_<t>.png (varsayılan /tmp/icten_gecme). t iki ondalıkla verilir.
set -e; K=$(cd "$(dirname "$0")/../../.." && pwd); B=$(cd "$(dirname "$0")" && pwd); W=${OLC_IS:-/tmp/icten_gecme}
M=$1; ID=$2; T=$(printf "%.2f" $3); KAR=$K/unity/BirdieSmash/Assets/Resources/karakter
mkdir -p $W/tek $W/poz $W/ciz; rm -f $W/tek/*; cp $W/out/$M.txt $W/tek/
TANI=1 TT=$T POZ=$W/poz mono $W/bin/olc.exe $KAR/carpisma.json $W/tek $ID >/dev/null
python3 -I $B/ciz.py $KAR/$M.fbx $W/poz/${M}_${ID}_$T.txt $W/ciz/k >/dev/null 2>&1
python3 -I -c "
import sys; from PIL import Image
ims=[Image.open('$W/ciz/k_'+f+'.png').convert('RGB') for f in ['on','yan','capraz']]
c=Image.new('RGB',(sum(i.width for i in ims),ims[0].height)); x=0
for i in ims: c.paste(i,(x,0)); x+=i.width
c.save('$W/ciz/${M}_${ID}_$T.png')"; echo $W/ciz/${M}_${ID}_$T.png
