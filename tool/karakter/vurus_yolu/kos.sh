# Oyunun gerçek kol zincirini mono ile çalıştırır: bash kos.sh <mod> <etiket>
# mod harfleri: u UstKol, y VurusYolu, g GirmeKoru, b BilekAnatomi. TT="gövde:prefab …" (varsayılan dört gövde)
set -e; cd "$(dirname "$0")"; IS=${VY_IS:-/tmp/vurus_yolu}; A=../../../unity/BirdieSmash/Assets; mkdir -p $IS
EK="void UstKol(|void ParmakKur()|void BilekAnatomi()|static bool UstVurus(|Transform Cocuk(" python3 cikar.py $A/BirdieSmash/Game/PlayerView.cs > $IS/PVC.cs
python3 yolcs.py $IS/Yol_.cs
mcs -nowarn:0414,0169,0649,0219,0436 -define:YOL -out:$IS/v_$2.exe Shim.cs $IS/PVC.cs Vurus.cs $IS/Yol_.cs $A/BirdieSmash/Core/*.cs
for t in ${TT:-atlet:oyuncak kadin:oyuncak_kadin guclu:oyuncak_guclu uzun:oyuncak_uzun}; do mono $IS/v_$2.exe $A/Resources/karakter/carpisma.json $IS/k_${t%:*}.txt ${t#*:} $1 $IS/p_${t%:*}_$2.bin $A/Resources/karakter/vurus_yolu.bytes & done; wait
