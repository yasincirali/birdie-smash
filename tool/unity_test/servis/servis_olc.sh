#!/usr/bin/env bash
# Servis kapısı (yönerge §16–17): Unity gerekmez; dotnet 8 ve numpy ister. Ayrıntı: ServisYonOlc.cs, docs/servis.md.
#   servis_olc.sh          bütün bedenler × iki el × tür × kutu × hedef × 30/60/90/120/değişken kare × azaltılmış hareket
#   servis_olc.sh kisa     üç beden oranı, 60 kare (birkaç saniye)
#   servis_olc.sh <mod> k=v ...   ServisYonOlc'un kendi modları (olc, kare, sure)
set -euo pipefail
cd "$(dirname "$0")"; REPO=$(cd ../../.. && pwd); export CIKTI=${CIKTI:-${TMPDIR:-/tmp}/birdie_servis}; mkdir -p "$CIKTI/veri"
BEDEN="oyuncak oyuncak_kadin oyuncak_guclu oyuncak_uzun tuycuk hamambocegi hamambocegi_erkek kedi tavsan panda robot"
eksik=""; for b in $BEDEN; do [ "$CIKTI/veri/$b.json" -nt "$REPO/unity/BirdieSmash/Assets/Resources/karakter/$b.fbx" ] || eksik="$eksik $b"; done
[ -z "$eksik" ] || python3 cevir.py "$CIKTI/veri" $eksik > /dev/null
dotnet build -nologo -v q -c Release "-clp:NoSummary;ErrorsOnly" "-p:BaseIntermediateOutputPath=$CIKTI/obj/" "-p:OutputPath=$CIKTI/bin/" ServisYonOlc.csproj
P="$CIKTI/bin/servis_yon_olc"; V="repo=$REPO veri=$CIKTI/veri"
case "${1:-hepsi}" in
  hepsi|kisa)
    rm -rf "$CIKTI/olc"; mkdir -p "$CIKTI/olc"; if [ "${1:-hepsi}" = kisa ]; then BEDEN="oyuncak oyuncak_guclu oyuncak_uzun"; EK="fps=60"; else EK="fps=30,60,90,120,deg azalt=0,1"; fi
    is() { for b in $BEDEN; do for s in 0 1; do echo "olc $V model=$b solak=$s $EK"; done; done; for s in 0 1; do echo "olc $V model=oyuncak solak=$s tur=kisa_fh kim=me fps=60"; done; for b in $BEDEN; do echo "elyeri $V model=$b"; for s in 0 1; do echo "tutus $V model=$b solak=$s"; echo "gorun $V model=$b solak=$s"; echo "gir $V model=$b solak=$s kutu=R,L hedef=-1,0,1 hz=60"; echo "gir $V model=$b solak=$s kim=op kutu=R,L hz=60"; echo "kayma $V model=$b solak=$s kim=me,op son=.4"; done; done; }
    is | awk '{print NR, $0}' | xargs -P "$(nproc)" -L1 sh -c 'n=$1; shift; "$0" "$@" > '"$CIKTI"'/olc/$n.csv 2> '"$CIKTI"'/olc/$n.txt || true' "$P"
    cat "$CIKTI"/olc/*.txt | grep -v '^HATA' | sort > "$CIKTI/sayim.txt"; python3 ozet.py "$CIKTI/olc"; h=$(cat "$CIKTI"/olc/*.txt | grep -c '^HATA' || true); cat "$CIKTI"/olc/*.txt | grep '^HATA' | head -20 || true
    [ "$(wc -l < "$CIKTI/sayim.txt")" -eq "$(is | wc -l)" ] || { echo "Servis kapısı: eksik koşu"; exit 1; }
    [ "$h" -eq 0 ] && echo "Servis kapısı: temiz." || { echo "Servis kapısı: $h servis hedefi tutmuyor."; exit 1; } ;;
  *) m=$1; shift; "$P" "$m" $V "$@" ;;
esac
