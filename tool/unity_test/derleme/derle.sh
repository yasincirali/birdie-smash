#!/usr/bin/env bash
# Unity'siz C# derleme kapısı (inceleme 29 Kas 17:06 #5). Neden: 29 Kas'ta iki TestFlight derlemesi PR CI'ı yeşilken
# kırıldı (#203 CS0136 ad çakışması, #204 yoruma giren kapanış parantezi); ci.yml Game kodunu hiç derlemiyordu.
# Roslyn (dotnet SDK) + Unity 2021.3 modül başvuru DLL'leri + Taslak.cs paket tür adları ile Core + Game derlenir.
# Unity 6 API farkından ve taslakta üyesi olmayan paket çağrılarından gelen bilinen hatalar derleme_taban.txt'de
# (konum yok: dosya + kod + ileti). Listede olmayan her hata kırmızıdır. mcs kullanılmaz: yerel fonksiyonları ayrıştıramıyor.
# Kullanım: bash tool/unity_test/derleme/derle.sh          (kapı)
#           bash tool/unity_test/derleme/derle.sh --taban  (bilinçli API değişikliğinden sonra tabanı yeniden yaz)
set -euo pipefail
cd "$(dirname "$0")"
if [ ! -d ue_dll/lib/net35 ]; then
  curl -fsSL -o /tmp/ue.nupkg https://api.nuget.org/v3-flatcontainer/unityengine.modules/2021.3.33/unityengine.modules.2021.3.33.nupkg
  rm -rf ue_dll && mkdir ue_dll && unzip -q /tmp/ue.nupkg "lib/*" -d ue_dll && chmod -R u+rwX,go+rX ue_dll   # nupkg izinleri okumayı kapatabiliyor (CI MSB3246, 29 Kas)
fi
{ echo '<Project><ItemGroup>'; for f in ue_dll/lib/net35/*.dll; do n=$(basename "$f" .dll); echo "<Reference Include=\"$n\"><HintPath>$PWD/$f</HintPath><Private>false</Private></Reference>"; done; echo '</ItemGroup></Project>'; } > ue_dll/basvuru.props
dotnet build -nologo -v q "-clp:NoSummary;ForceNoAlign" Derleme.csproj > /tmp/derleme.log 2>&1 || true
# Geliştirme kodu (servis laboratuvarı, UNITY_EDITOR || DEVELOPMENT_BUILD): TestFlight'ı da Editor derler, hatası yapıyı kırar.
dotnet build -nologo -v q "-clp:NoSummary;ForceNoAlign" -p:DefineConstants=DEVELOPMENT_BUILD Derleme.csproj >> /tmp/derleme.log 2>&1 || true
grep -E ': error ' /tmp/derleme.log | sed -E 's#^.*/Assets/BirdieSmash/##; s/\([0-9]+,[0-9]+\)//; s/ \[[^]]*\]$//' | sort -u > /tmp/derleme_hata.txt
if [ "${1:-}" = "--taban" ]; then cp /tmp/derleme_hata.txt derleme_taban.txt; echo "taban: $(wc -l < derleme_taban.txt) satır"; exit 0; fi
yeni=$(comm -23 /tmp/derleme_hata.txt <(sort -u derleme_taban.txt) || true)
if [ -n "$yeni" ]; then
  grep -E 'warning MSB' /tmp/derleme.log | sort -u | head -5 || true
  echo "Yeni derleme hatası (Unity bunları TestFlight'ta kırar):"
  grep -E ': error ' /tmp/derleme.log | sed -E 's#^.*/Assets/BirdieSmash/##; s/ \[[^]]*\]$//' | sort -u | while read -r l; do
    k=$(echo "$l" | sed -E 's/\([0-9]+,[0-9]+\)//'); grep -qxF "$k" <<<"$yeni" && echo "  $l"; done
  exit 1
fi
echo "Derleme kapısı: yeni hata yok ($(wc -l < /tmp/derleme_hata.txt) bilinen)."
