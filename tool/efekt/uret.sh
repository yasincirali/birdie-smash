#!/usr/bin/env bash
# Efekt atlası: Blender (bpy) kareleri + fırça çizimleri → Resources/efekt/efekt_atlas.png. Kareler EFEKT_CIK klasörüne (varsayılan /tmp/efekt).
set -e; cd "$(dirname "$0")"; export EFEKT_CIK="${EFEKT_CIK:-/tmp/efekt}"
python3 tuy.py -- 0 & python3 tuy.py -- 1 & python3 konfeti.py -- 0 & python3 toz.py -- 0 & python3 toz.py -- 1 & wait
python3 atlas.py; cp "$EFEKT_CIK/efekt_atlas.png" ../../unity/BirdieSmash/Assets/Resources/efekt/efekt_atlas.png
