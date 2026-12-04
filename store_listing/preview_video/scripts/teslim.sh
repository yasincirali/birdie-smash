#!/usr/bin/env bash
# App Preview teslimi (2026-12-04): Remotion render'ını App Store biçimine çevirir. Remotion yuvj420p (tam aralık) yazıyor;
# App Store Connect önizlemede yuv420p (TV aralığı), H.264 High, 30 fps, AAC 256k stereo istiyor. Bit hızı sandık'taki
# gibi ~10 Mbps sabit (ASC çok düşük/çok yüksek bit hızlı dosyayı işlerken bekletiyor).
#   bash scripts/teslim.sh   → out/teslim/birdie_onizleme_{TR,EN}_886x1920.mp4
set -euo pipefail
cd "$(dirname "$0")/.."
export PATH="$(npm run -s ffmpeg-path):$PATH"
B=${CHROME:-/opt/pw-browsers/chromium_headless_shell-1243/chrome-headless-shell-linux64/chrome-headless-shell}
mkdir -p out/teslim
for d in TR EN; do
  npx remotion render src/index.ts "Onizleme$d" "out/birdie_onizleme_$d.mp4" --codec h264 --crf 16 --audio-bitrate 256k --overwrite --browser-executable="$B" --log=error
  ffmpeg -v error -y -i "out/birdie_onizleme_$d.mp4" -c:v libx264 -profile:v high -level 4.0 -pix_fmt yuv420p -vf "scale=in_range=full:out_range=tv" \
    -color_range tv -r 30 -b:v 10M -maxrate 10M -bufsize 20M -c:a aac -b:a 256k -ar 48000 -ac 2 -movflags +faststart "out/teslim/birdie_onizleme_${d}_886x1920.mp4"
done
ls -la out/teslim
