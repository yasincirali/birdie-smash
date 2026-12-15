#!/usr/bin/env bash
# Unity'siz rapor denemesi: Core + eğitim ortamı mono ile derlenir, sezgisel botla oynanır (RaporDeneme.cs başlığı).
set -euo pipefail
cd "$(dirname "$0")/../.."
mcs -nologo -nowarn:162,168,219,414,649,169,618,1717 -out:/tmp/birdie_rapor.exe tool/mlagents/RaporDeneme.cs \
  unity/BirdieEgitim/Assets/Egitim/BirdieOrtam.cs unity/BirdieEgitim/Assets/Egitim/RaporToplayici.cs \
  unity/BirdieSmash/Assets/BirdieSmash/Core/*.cs
mono /tmp/birdie_rapor.exe "$@"
