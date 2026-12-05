#!/usr/bin/env bash
# Ekran turu sonucunu indirir (2026-12-05): bash scripts/klip_al.sh r347
#   ekran-sonuc/<rN>/video/*.mp4 → public/shots/ ; *.olay.txt → src/olaylar.json (ses kurgusu) ; oyunun vuruş kayıtları → public/audio/oyun/
# Dal büyük olduğu için git fetch yerine GitHub API (dosya başına). public/shots ve public/audio repoya girmez.
set -euo pipefail
cd "$(dirname "$0")/.."; R=${1:?kullanım: klip_al.sh rN}; REPO=yasincirali/birdie-smash
mkdir -p public/shots public/audio/oyun
for f in $(gh api "repos/$REPO/contents/$R/video?ref=ekran-sonuc" --jq '.[].name'); do
  gh api "repos/$REPO/contents/$R/video/$f?ref=ekran-sonuc" -H "Accept: application/vnd.github.raw" > "public/shots/$f"; done
gh api "repos/$REPO/contents/$R/rapor.txt?ref=ekran-sonuc" -H "Accept: application/vnd.github.raw" > public/shots/rapor.txt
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
cat public/shots/rapor.txt
