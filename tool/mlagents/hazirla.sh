#!/usr/bin/env bash
# Eğitim projesine (unity/BirdieEgitim) oyunun Core'unu ve verisini kopyalar (2026-12-13). Neden kopya, ortak paket değil:
# Core oyun projesinde Assets altında; ortak pakete taşımak yayındaki oyunun yapısını değiştirirdi. Kopya gitignore'da,
# tek kaynak unity/BirdieSmash; her eğitimden önce yeniden koşulur ki ajan güncel kurallarla oynasın.
set -euo pipefail
cd "$(dirname "$0")/../.."
H=unity/BirdieEgitim/Assets
rm -rf "$H/Core" "$H/Resources/veri"; mkdir -p "$H/Core" "$H/Resources/veri"
cp unity/BirdieSmash/Assets/BirdieSmash/Core/*.cs "$H/Core/"
cp unity/BirdieSmash/Assets/Resources/veri/*.json "$H/Resources/veri/"
echo "Core $(ls "$H/Core" | wc -l) dosya, veri $(ls "$H/Resources/veri" | wc -l) dosya → $H (oyun $(git rev-parse --short HEAD 2>/dev/null || echo ?))"
