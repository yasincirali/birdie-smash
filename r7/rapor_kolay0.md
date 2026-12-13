# Birdie Smash ML-Agents raporu

- Oyuncu: ML-Agents PPO ajanı, 20,000,000 eğitim adımı, model birdie@c7378eb
- Maç: 1920, sayı 21267; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-4 | 3.6 | kill 68%, block 32% | block 100% | drop 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-4 | 3.3 | kill 89%, block 9% | drop 100% | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-0 | 3.2 | kill 83%, block 17% | - | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-0 | 3.5 | kill 69%, block 31% | - | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-2 | 3.3 | kill 82%, block 18% | kill 100% | clear 100% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 3.2 | kill 85%, block 15% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-3 | 3.3 | kill 91%, block 9% | block 100% | clear 50%, drop 50% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-3 | 3.8 | kill 72%, block 28% | block 67%, drop 33% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-0 | 3.0 | kill 89%, block 11% | - | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-1 | 4.0 | kill 86%, block 14% | - | drop 100% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-0 | 3.0 | kill 90%, block 10% | - | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-3 | 3.6 | kill 81%, block 19% | block 67%, drop 33% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-0 | 3.0 | kill 74%, block 26% | - | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-0 | 3.4 | kill 81%, block 19% | - | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-3 | 3.3 | kill 91%, block 9% | block 100% | clear 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 3.0 | kill 78%, block 22% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-2 | 3.0 | kill 91%, block 9% | block 50%, drop 50% | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-0 | 3.0 | kill 72%, block 28% | - | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-0 | 3.1 | kill 89%, block 11% | - | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-0 | 3.8 | kill 71%, block 29% | - | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-0 | 3.7 | kill 92%, block 8% | - | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-5 | 6.2 | kill 67%, block 33% | block 100% | clear 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-1 | 3.1 | kill 79%, block 21% | block 100% | - |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-1 | 4.1 | kill 81%, block 19% | drop 100% | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-1 | 3.8 | kill 83%, block 17% | block 100% | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-0 | 3.7 | kill 75%, block 25% | - | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-2 | 3.4 | kill 56%, block 44% | block 100% | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-2 | 5.3 | kill 79%, block 21% | block 100% | clear 100% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-2 | 3.7 | kill 76%, block 24% | - | clear 100% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-0 | 3.1 | kill 86%, block 14% | - | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-0 | 3.6 | kill 72%, block 28% | - | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-0 | 3.0 | kill 89%, block 11% | - | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-1 | 4.4 | kill 75%, block 25% | block 100% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-0 | 3.5 | kill 83%, block 17% | - | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-2 | 3.0 | kill 75%, block 25% | block 100% | clear 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-2 | 4.7 | kill 75%, block 25% | block 100% | clear 100% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-1 | 4.7 | kill 71%, block 29% | - | drop 100% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-0 | 4.2 | kill 75%, block 25% | - | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-0 | 3.2 | kill 90%, block 10% | - | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-0 | 3.7 | kill 76%, block 24% | - | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-3 | 4.2 | kill 84%, block 16% | drop 50%, block 50% | clear 100% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-0 | 3.2 | kill 82%, block 18% | - | - |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-1 | 3.6 | kill 76%, block 24% | - | clear 100% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-2 | 4.3 | kill 75%, block 25% | - | clear 50%, drop 50% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-0 | 3.0 | kill 86%, block 14% | - | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-1 | 4.3 | kill 83%, block 17% | block 100% | - |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-0 | 3.0 | kill 77%, block 23% | - | - |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-1 | 4.5 | kill 81%, block 19% | block 100% | - |

Oyuncunun vuruş dağılımı: kill 77%, block 22%, drop 1%, clear 0%, smash 0%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 78%, YETİŞEMEDİ 20%, Rakip fileye taktı 3%, Dışarı! Bıraktın, sayı senin 0%, SMAÇ SAYISI 0%. Kaybedilen: Kaçtı 42%, Fileye takıldı 25%, Dışarı 23%, Servis hatası 11%.

## Orta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-2 | 3.7 | kill 83%, block 17% | block 100% | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-0 | 3.3 | kill 89%, block 11% | - | - |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-0 | 3.2 | kill 88%, block 12% | - | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-0 | 3.7 | kill 81%, block 19% | - | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-1 | 3.3 | kill 86%, block 14% | kill 100% | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 3.2 | kill 88%, block 12% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-0 | 3.3 | kill 88%, block 12% | - | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-1 | 4.1 | kill 83%, block 17% | block 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-0 | 3.0 | kill 90%, block 10% | - | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-1 | 3.9 | kill 89%, block 11% | kill 100% | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-2 | 3.1 | kill 86%, block 14% | block 100% | clear 100% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-2 | 3.5 | kill 90%, block 10% | block 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-0 | 3.0 | kill 80%, block 20% | - | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-1 | 3.5 | kill 77%, block 23% | block 100% | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-0 | 3.2 | kill 91%, block 9% | - | - |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 3.0 | kill 78%, block 22% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-0 | 3.1 | kill 90%, block 10% | - | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-1 | 3.0 | kill 82%, block 18% | block 100% | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-0 | 3.1 | kill 95%, block 5% | - | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-1 | 3.7 | kill 69%, block 31% | block 100% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-0 | 3.9 | kill 88%, block 12% | - | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-7 | 6.0 | kill 63%, block 36% | block 100% | clear 33%, drop 33% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-0 | 3.1 | kill 68%, block 32% | - | - |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-1 | 3.7 | kill 85%, block 15% | block 100% | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-4 | 3.6 | kill 76%, block 24% | block 75%, drop 25% | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-0 | 3.9 | kill 77%, block 23% | - | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-0 | 3.4 | kill 63%, block 37% | - | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-2 | 5.3 | kill 72%, block 28% | block 100% | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-1 | 3.9 | kill 84%, block 16% | block 100% | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-0 | 3.1 | kill 91%, block 9% | - | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-1 | 3.5 | kill 75%, block 25% | block 100% | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-0 | 3.1 | kill 90%, block 10% | - | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-0 | 4.4 | kill 76%, block 24% | - | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-1 | 3.7 | kill 87%, block 13% | block 100% | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-5 | 3.0 | kill 76%, block 24% | block 75%, kill 25% | clear 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-1 | 4.8 | kill 74%, block 26% | block 100% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-1 | 4.8 | kill 81%, block 19% | block 100% | - |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-2 | 4.6 | kill 86%, block 14% | block 100% | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-0 | 3.2 | kill 91%, block 9% | - | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-1 | 3.8 | kill 70%, block 30% | block 100% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-2 | 4.1 | kill 85%, block 15% | block 100% | clear 100% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-1 | 3.2 | kill 69%, block 31% | drop 100% | - |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-0 | 3.6 | kill 81%, block 19% | - | - |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-2 | 4.4 | kill 76%, block 24% | block 100% | clear 100% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-0 | 3.0 | kill 88%, block 12% | - | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-1 | 4.1 | kill 83%, block 17% | block 100% | - |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-0 | 3.0 | kill 79%, block 21% | - | - |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-2 | 4.6 | kill 79%, block 21% | block 50%, kill 50% | - |

Oyuncunun vuruş dağılımı: kill 78%, block 21%, drop 1%, clear 0%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 80%, YETİŞEMEDİ 18%, Rakip fileye taktı 3%, Dışarı! Bıraktın, sayı senin 0%. Kaybedilen: Dışarı 55%, Fileye takıldı 26%, Kaçtı 15%, Servis hatası 4%.

## Zor, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-0 | 3.4 | kill 74%, block 26% | - | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-0 | 3.2 | kill 85%, block 14% | - | - |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-0 | 3.1 | kill 80%, block 20% | - | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-1 | 3.5 | kill 79%, block 20% | - | drop 100% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-1 | 3.2 | kill 88%, block 12% | block 100% | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 3.1 | kill 94%, block 6% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-1 | 3.2 | kill 95%, block 5% | drop 100% | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-2 | 3.8 | kill 77%, block 23% | block 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-0 | 3.0 | kill 92%, block 8% | - | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-0 | 4.2 | kill 77%, block 23% | - | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-0 | 3.0 | kill 83%, block 16% | - | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-1 | 3.4 | kill 90%, block 10% | block 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-0 | 3.0 | kill 81%, block 19% | - | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-0 | 3.4 | kill 77%, block 23% | - | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-0 | 3.2 | kill 89%, block 11% | - | - |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 3.0 | kill 78%, block 22% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-0 | 3.0 | kill 91%, block 9% | - | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-0 | 3.0 | kill 76%, block 24% | - | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-1 | 3.1 | kill 87%, block 13% | drop 100% | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-1 | 3.7 | kill 79%, block 21% | block 100% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 3.6 | kill 84%, block 16% | block 100% | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-1 | 6.4 | kill 64%, block 36% | block 100% | - |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-0 | 3.0 | kill 72%, block 28% | - | - |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-0 | 3.8 | kill 84%, block 16% | - | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-0 | 3.6 | kill 85%, block 15% | - | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-1 | 3.8 | kill 75%, block 25% | block 100% | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-0 | 3.3 | kill 70%, block 30% | - | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-2 | 4.2 | kill 74%, block 26% | kill 50%, block 50% | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-1 | 3.8 | kill 79%, block 21% | block 100% | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-0 | 3.1 | kill 92%, block 8% | - | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-0 | 3.7 | kill 69%, block 31% | - | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-0 | 3.0 | kill 95%, block 5% | - | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-1 | 4.1 | kill 73%, block 27% | block 100% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-0 | 3.6 | kill 80%, block 20% | - | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-0 | 3.0 | kill 83%, block 17% | - | - |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-2 | 4.7 | kill 65%, block 35% | block 100% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-1 | 4.4 | kill 70%, block 30% | block 100% | - |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-0 | 3.9 | kill 83%, block 17% | - | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-1 | 3.3 | kill 88%, block 12% | block 100% | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-1 | 3.5 | kill 75%, block 25% | block 100% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-1 | 4.0 | kill 81%, block 19% | block 100% | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-2 | 3.1 | kill 68%, block 32% | block 100% | - |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-0 | 3.5 | kill 86%, block 14% | - | - |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-0 | 4.3 | kill 75%, block 25% | - | - |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-0 | 3.1 | kill 86%, block 14% | - | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-0 | 3.9 | kill 81%, block 19% | - | - |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-0 | 3.1 | kill 77%, block 23% | - | - |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-2 | 4.4 | kill 79%, block 21% | block 100% | - |

Oyuncunun vuruş dağılımı: kill 78%, block 21%, drop 1%, clear 0%, lift 0%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 78%, YETİŞEMEDİ 19%, Rakip fileye taktı 3%, Dışarı! Bıraktın, sayı senin 0%, DROP SAYISI 0%. Kaybedilen: Dışarı 48%, Fileye takıldı 40%, Servis hatası 8%, Kaçtı 4%.

## Usta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-1 | 3.5 | kill 78%, block 22% | block 100% | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-0 | 3.2 | kill 90%, block 10% | - | - |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-1 | 3.2 | kill 81%, block 19% | block 100% | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-0 | 3.1 | kill 75%, block 25% | - | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-0 | 3.2 | kill 88%, block 12% | - | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 3.1 | kill 87%, block 13% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-1 | 3.2 | kill 86%, block 14% | drop 100% | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-2 | 3.6 | kill 78%, block 21% | block 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-0 | 3.0 | kill 93%, block 7% | - | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-1 | 4.0 | kill 78%, block 22% | - | clear 100% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-0 | 3.0 | kill 90%, block 10% | - | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-1 | 3.7 | kill 83%, block 17% | block 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-0 | 3.0 | kill 71%, block 29% | - | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-0 | 3.5 | kill 79%, block 21% | - | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-0 | 3.2 | kill 93%, block 7% | - | - |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 3.0 | kill 82%, block 18% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-0 | 3.0 | kill 91%, block 9% | - | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-1 | 3.0 | kill 66%, block 34% | block 100% | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-0 | 3.1 | kill 88%, block 12% | - | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-1 | 3.7 | kill 71%, block 29% | block 100% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-0 | 3.7 | kill 86%, block 14% | - | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-1 | 5.5 | kill 51%, block 49% | block 100% | - |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-1 | 3.1 | kill 72%, block 28% | block 100% | - |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-0 | 3.8 | kill 84%, block 16% | - | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-0 | 4.0 | kill 85%, block 15% | - | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-0 | 4.0 | kill 72%, block 28% | - | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-1 | 3.4 | kill 71%, block 29% | block 100% | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-0 | 4.7 | kill 76%, block 24% | - | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-0 | 4.0 | kill 85%, block 15% | - | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-1 | 3.1 | kill 95%, block 5% | block 100% | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-0 | 3.5 | kill 79%, block 21% | - | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-0 | 3.0 | kill 89%, block 11% | - | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-2 | 4.7 | kill 73%, block 27% | block 100% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-0 | 3.8 | kill 83%, block 17% | - | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-0 | 3.1 | kill 75%, block 25% | - | - |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-0 | 4.8 | kill 72%, block 28% | - | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-0 | 4.7 | kill 72%, block 28% | - | - |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-0 | 4.4 | kill 79%, block 21% | - | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-0 | 3.2 | kill 85%, block 15% | - | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-1 | 3.7 | kill 74%, block 26% | block 100% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-0 | 4.2 | kill 81%, block 19% | - | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-0 | 3.1 | kill 83%, block 17% | - | - |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-0 | 3.6 | kill 79%, block 21% | - | - |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-0 | 4.3 | kill 77%, block 23% | - | - |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-1 | 3.0 | kill 88%, block 12% | block 100% | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-1 | 4.2 | kill 80%, block 19% | block 100% | - |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-2 | 3.0 | kill 69%, block 31% | block 100% | - |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-2 | 4.2 | kill 85%, block 15% | block 50%, drop 50% | - |

Oyuncunun vuruş dağılımı: kill 77%, block 23%, drop 1%, clear 0%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 78%, YETİŞEMEDİ 19%, Rakip fileye taktı 2%. Kaybedilen: Dışarı 64%, Fileye takıldı 23%, Servis hatası 9%, Kaçtı 5%.

## Bayraklar

- Kolay, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
