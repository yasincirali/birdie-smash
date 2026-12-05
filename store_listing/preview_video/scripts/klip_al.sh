#!/usr/bin/env bash
# Ekran turu sonucunu indirir (2026-12-05): bash scripts/klip_al.sh r353 r355 … (bölümler ayrı koşulardan gelebilir; sonraki öncekini ezer)
#   ekran-sonuc/<rN>/video/*.mp4 → public/shots/ ; *.olay.txt → src/olaylar.json (ses kurgusu) ; oyunun vuruş kayıtları → public/audio/oyun/
# Dal büyük olduğu için git fetch yerine GitHub API (dosya başına). public/shots ve public/audio repoya girmez.
set -euo pipefail
cd "$(dirname "$0")/.."; [ $# -ge 1 ] || { echo "kullanım: klip_al.sh rN [rN…]"; exit 2; }; REPO=yasincirali/birdie-smash
mkdir -p public/shots public/audio/oyun
for R in "$@"; do
  for f in $(gh api "repos/$REPO/contents/$R/video?ref=ekran-sonuc" --jq '.[].name'); do
    gh api "repos/$REPO/contents/$R/video/$f?ref=ekran-sonuc" -H "Accept: application/vnd.github.raw" > "public/shots/$f"; done
  # rapor.txt tur süre sınırında kesilirse yazılmaz; an kareleri olay günlüğünden de okunur (kurgu.ts KOSU).
  gh api "repos/$REPO/contents/$R/rapor.txt?ref=ekran-sonuc" -H "Accept: application/vnd.github.raw" > "public/shots/rapor_$R.txt" 2>/dev/null || rm -f "public/shots/rapor_$R.txt"
done
cp ../../unity/BirdieSmash/Assets/Resources/ses/vurus_*.ogg public/audio/oyun/
python3 - <<'PY'
import glob, json, os
o = {}
for p in sorted(glob.glob('public/shots/*.olay.txt')):
    ad = os.path.basename(p)[:-9]; o[ad] = []
    for s in open(p, encoding='utf-8'):
        a = s.split()
        if len(a) >= 7: o[ad].append({'kare': int(a[0]), 'olay': a[1], 'tur': a[2], 'isabet': a[3], 'kim': a[4], 'buyuk': a[5] == 'buyuk', 'servis': a[6] == 'servis'})
json.dump(o, open('src/olaylar.json', 'w'), indent=0)
print({k: len(v) for k, v in o.items()})
PY
grep -h "^video " public/shots/rapor_*.txt 2>/dev/null || true
