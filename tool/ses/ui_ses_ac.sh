#!/usr/bin/env bash
# Menü tıklama sesleri depoda durmaz (Pixabay lisansı sesin tek başına dağıtılmasını yasaklıyor, depo açık).
# UI_SES_PAKETI = tar.gz'nin base64 hâli. Yoksa ya da bozuksa çıkış 0: oyun eski üretilmiş sese düşer (Game/Sfx UiSes).
set -u
HEDEF="${1:?hedef klasör}"
if [ -z "${UI_SES_PAKETI:-}" ]; then echo "::notice::UI_SES_PAKETI yok: menü eski tıklama sesiyle derleniyor"; exit 0; fi
T=$(mktemp -d); trap 'rm -rf -- "${T:?}"' EXIT
if ! printf '%s' "$UI_SES_PAKETI" | tr -d ' \r\n' | base64 -d > "$T/p.tgz" 2>/dev/null || ! tar -tzf "$T/p.tgz" > "$T/liste" 2>/dev/null; then
  echo "::warning::UI_SES_PAKETI okunamadı: menü eski tıklama sesiyle derleniyor"; exit 0; fi
# Yalnız beklenen adlar: ui_<tur>_<n>.wav, klasörsüz.
if grep -qvE '^ui_[a-z]+_[0-9]+\.wav$' "$T/liste"; then echo "::warning::UI_SES_PAKETI içinde beklenmeyen ad var, atlandı"; exit 0; fi
mkdir -p "$T/w" "$HEDEF" && tar -xzf "$T/p.tgz" -C "$T/w" && cp "$T"/w/ui_*.wav "$HEDEF"/ && echo "menü sesi: $(wc -l < "$T/liste") dosya eklendi"
