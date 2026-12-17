#!/bin/bash
# Sevinç hareketlerinde içten geçme ölçümü (2026-12-17). Depo kökünden:
#   tool/karakter/icten_gecme/olc.sh [hareketler] [modeller]       örn. olc.sh ucak,zipla kedi,tuycuk
# Gerekenler: python3 + bpy 5.x (pip), mono (mcs + mono-runtime). Unity gerekmez.
# 1) bpy her FBX'in boşta pozunu (idle, ph .25) dışa aktarır: iskelet, gövde köşeleri, raket noktaları.
# 2) cikar.py PlayerView.cs'ten SevincPoz, IK ve korumaları (GovdeKoru, GirmeKoru, RaketKoru) çıkarır; Shim.cs Unity'nin
#    Transform/Vector3/Quaternion'ını taklit eder. Oyundaki kodun kendisi ölçülür, kopyası değil.
# 3) Her model × hareket için 0–2.4 sn arası örneklerde kol, el ve raketin baş küresine, gövde kapsüllerine, uyluklara ve öbür
#    kola en derin girişi (cm, oyun ölçeğinde) yazar. -v ile en kötü çiftler ve zamanları da yazılır.
# Not: kapsüller köşe dağılımından kestirilir; Tüycük'ün yumurta gövdesi gibi geniş biçimlerde değerler şişkindir. Kuşkulu bir
# sonucu ciz.sh ile göz ile doğrula.
set -e; K=$(cd "$(dirname "$0")/../../.." && pwd); B=$(cd "$(dirname "$0")" && pwd); W=${OLC_IS:-/tmp/icten_gecme}
IDS=${1:-yumruk,zafer,kollar,zipla,el_salla,selam,alkis,egil,raket_cevir,omuz,kavus,robot,tavuk,twist,dalga,helikopter,gitar,dinlen,bel,ter,tel,fiskiye,ucak,yildiz,aglak,kulak,toz,esne,kivir,disko,nanik,gelgel,opucuk,cikcik,raket_vur,bas_salla,nefes,iyi_oyun,of}
MOD=${2:-hamambocegi,hamambocegi_erkek,kedi,oyuncak,oyuncak_guclu,oyuncak_kadin,oyuncak_uzun,panda,robot,tavsan,tuycuk}
KAR=$K/unity/BirdieSmash/Assets/Resources/karakter; mkdir -p $W/out $W/sec $W/bin; rm -f $W/sec/*
for m in ${MOD//,/ }; do
  [ -f $W/out/$m.txt -a $W/out/$m.txt -nt $KAR/$m.fbx ] || python3 -I $B/disa.py $KAR/$m.fbx $W/out >/dev/null
  python3 -I $B/donustur.py $W/out; cp $W/out/$m.txt $W/sec/
done
python3 -I $B/cikar.py $K/unity/BirdieSmash/Assets/BirdieSmash/Game/PlayerView.cs > $W/bin/PVCikar.cs
mcs -nowarn:0414,0169,0649,0219 -out:$W/bin/olc.exe $B/cs/Shim.cs $W/bin/PVCikar.cs $B/cs/Olc.cs $B/cs/Dbg.cs
mono $W/bin/olc.exe $KAR/carpisma.json $W/sec $IDS ${OLC_V:+-v}
