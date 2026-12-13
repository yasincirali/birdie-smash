# Birdie Smash ML-Agents raporu

- İnsan sınırları: açık (≈200 ms tepki, kaydırma ve isabet saçılımı)
- Oyuncu: ML-Agents PPO ajanı, 20,000,000 eğitim adımı, model birdie@04efbb8
- Maç: 1920, sayı 23399; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-6 | 3.9 | drop 78%, block 10% | drop 50%, block 50% | smash 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-19 | 3.8 | drop 71%, block 23% | clear 38%, drop 23% | smash 83%, clear 17% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-12 | 5.9 | drop 79%, block 14% | clear 63%, drop 25% | clear 50%, smash 50% |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-4 | 4.2 | drop 76%, block 10% | block 50%, drop 50% | smash 100% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-7 | 3.8 | drop 79%, block 15% | drop 43%, drive 29% | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-12 | 5.8 | drop 81%, block 16% | clear 75%, drop 13% | clear 50%, drop 25% |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-9 | 4.3 | drop 66%, block 24% | clear 67%, drop 17% | smash 100% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-6 | 3.7 | drop 80%, block 11% | block 50%, drive 50% | smash 75%, drop 25% |
| Asya Turu 3 · Seul | 10 | 100% | 110-9 | 4.0 | drop 71%, block 24% | clear 67%, drop 33% | smash 67%, clear 17% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-12 | 4.5 | drop 84%, block 6% | block 40%, drop 40% | smash 71%, drop 29% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-10 | 6.2 | drop 75%, block 21% | clear 67%, block 17% | smash 50%, clear 25% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-22 | 4.7 | drop 78%, block 15% | block 57%, drop 43% | smash 67%, drive 20% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-10 | 4.0 | drop 80%, block 13% | drop 57%, clear 29% | smash 67%, drop 33% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-10 | 5.6 | drop 87%, block 9% | clear 63%, block 13% | smash 100% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-22 | 4.7 | drop 78%, block 15% | clear 55%, drop 27% | smash 73%, drop 18% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-16 | 4.8 | drop 82%, block 11% | clear 50%, drop 30% | drop 50%, smash 33% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-9 | 4.0 | drop 78%, block 21% | block 33%, drop 33% | smash 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-8 | 4.5 | drop 84%, block 10% | clear 50%, drop 25% | smash 75%, clear 25% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-10 | 4.0 | drop 81%, block 13% | clear 60%, block 40% | smash 60%, clear 20% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-10 | 6.3 | drop 79%, block 14% | clear 40%, block 20% | smash 60%, drop 20% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-17 | 4.8 | drop 77%, block 13% | clear 43%, block 29% | drive 40%, smash 30% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-17 | 5.1 | drop 79%, block 9% | drop 33%, block 25% | smash 60%, drop 40% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-2 | 4.0 | drop 86%, block 8% | - | drop 50%, smash 50% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-8 | 5.5 | drop 72%, block 23% | clear 50%, block 50% | smash 33%, clear 33% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-15 | 4.9 | drop 76%, block 14% | drop 44%, clear 33% | smash 67%, drop 17% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-11 | 6.1 | drop 84%, block 13% | drive 40%, drop 20% | smash 50%, clear 33% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-8 | 4.8 | drop 83%, block 11% | clear 40%, drop 40% | drop 33%, clear 33% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-11 | 4.6 | drop 88%, block 7% | block 67%, drop 33% | smash 50%, clear 25% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-8 | 4.4 | drop 81%, block 15% | drop 67%, clear 33% | drive 40%, drop 20% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-16 | 4.0 | drop 79%, block 19% | block 67%, clear 33% | smash 85%, clear 8% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-13 | 5.6 | drop 76%, block 16% | clear 50%, block 30% | drive 33%, clear 33% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-8 | 3.8 | drop 73%, block 24% | drop 40%, clear 40% | drop 67%, smash 33% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-8 | 4.8 | drop 81%, block 15% | drop 50%, block 25% | smash 75%, clear 25% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-16 | 4.8 | drop 75%, block 18% | drop 40%, clear 40% | smash 82%, drive 9% |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-5 | 4.4 | drop 89%, block 7% | - | smash 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-13 | 5.4 | drop 78%, block 10% | drop 50%, block 33% | drop 57%, clear 29% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-13 | 4.6 | drop 78%, block 15% | drop 44%, clear 33% | smash 75%, drop 25% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-9 | 5.4 | drop 79%, block 16% | block 50%, drop 50% | smash 60%, drop 40% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-16 | 5.0 | drop 78%, block 18% | drop 50%, clear 38% | smash 50%, drop 50% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-12 | 6.0 | drop 82%, block 11% | clear 67%, block 11% | smash 67%, drop 33% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-17 | 5.3 | drop 72%, block 20% | drop 50%, block 33% | drive 36%, drop 36% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-14 | 4.8 | drop 82%, block 11% | block 38%, drop 25% | clear 33%, drop 33% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-17 | 4.1 | drop 66%, block 26% | clear 50%, block 50% | smash 45%, drop 36% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-19 | 5.9 | drop 81%, block 12% | clear 44%, drop 22% | drop 60%, smash 30% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-9 | 6.1 | drop 80%, block 14% | clear 57%, block 29% | smash 50%, clear 50% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-28 | 5.3 | drop 76%, block 13% | clear 71%, block 14% | smash 43%, drive 36% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-9 | 4.2 | drop 78%, block 14% | drop 43%, clear 29% | clear 50%, smash 50% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-11 | 5.5 | drop 73%, block 21% | drop 80%, block 20% | smash 83%, drop 17% |

Oyuncunun vuruş dağılımı: drop 50%, clear 28%, block 12%, lift 2%, drive 2%, jump 2%, kill 1%, smash 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 95%, Rakip fileye taktı 2%, FİLE ÖNÜ SAYISI 2%, Dışarı! Bıraktın, sayı senin 1%, SIÇRAYARAK SMAÇ SAYISI 0%. Kaybedilen: Kaçtı 48%, Dışarı 31%, Fileye takıldı 21%.

## Orta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-10 | 3.7 | drop 83%, block 7% | clear 50%, drop 38% | smash 50%, clear 50% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-4 | 4.2 | drop 74%, block 19% | block 100% | smash 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-8 | 5.8 | drop 74%, block 16% | drop 50%, clear 50% | smash 75%, drop 25% |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-10 | 3.8 | drop 79%, block 12% | clear 33%, drive 33% | smash 71%, drop 29% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-7 | 4.2 | drop 67%, block 26% | drop 60%, clear 40% | smash 100% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-14 | 6.9 | drop 78%, block 15% | drop 56%, block 22% | smash 60%, drop 40% |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-13 | 4.3 | drop 78%, block 17% | drop 60%, clear 40% | smash 100% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-15 | 4.5 | drop 79%, block 15% | block 57%, drop 14% | smash 63%, drop 38% |
| Asya Turu 3 · Seul | 10 | 100% | 110-13 | 4.0 | drop 72%, block 25% | drop 50%, clear 25% | smash 80%, clear 20% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-14 | 5.1 | drop 74%, block 18% | clear 43%, drop 29% | smash 57%, drop 29% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-13 | 6.3 | drop 83%, block 12% | clear 57%, drive 29% | smash 67%, clear 33% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-19 | 5.4 | drop 82%, block 13% | block 40%, drop 30% | drop 44%, drive 33% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-3 | 4.1 | drop 87%, block 8% | drop 67%, clear 33% | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-4 | 6.7 | drop 89%, block 7% | clear 50%, drop 25% | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-9 | 4.6 | drop 76%, block 17% | block 40%, drop 40% | smash 75%, clear 25% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-9 | 5.0 | drop 83%, block 13% | drop 33%, clear 33% | smash 67%, clear 33% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-10 | 4.4 | drop 74%, block 20% | block 50%, clear 33% | smash 75%, drop 25% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-7 | 4.7 | drop 85%, block 6% | drop 60%, drive 20% | smash 100% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-13 | 4.8 | drop 81%, block 13% | clear 38%, block 38% | smash 60%, clear 40% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-8 | 8.3 | drop 74%, block 16% | clear 63%, block 25% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-11 | 5.7 | drop 78%, block 18% | clear 75%, block 25% | smash 57%, drive 29% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-19 | 5.7 | drop 84%, block 10% | clear 33%, block 22% | smash 70%, clear 20% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-12 | 4.6 | drop 85%, block 6% | clear 43%, drive 29% | smash 80%, drop 20% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-15 | 6.2 | drop 70%, block 20% | drop 63%, block 13% | smash 71%, drive 14% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-18 | 5.4 | drop 89%, block 8% | block 38%, clear 25% | smash 70%, drop 30% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-13 | 6.3 | drop 86%, drive 9% | clear 40%, drop 20% | smash 67%, clear 33% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-20 | 5.7 | drop 84%, block 10% | drop 42%, clear 33% | drop 50%, smash 38% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-9 | 4.7 | drop 88%, block 8% | block 43%, clear 29% | smash 50%, clear 50% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-16 | 5.7 | drop 80%, block 12% | clear 33%, drop 33% | smash 80%, drop 20% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-18 | 4.9 | drop 74%, block 22% | block 63%, clear 25% | smash 90%, drop 10% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-7 | 7.2 | drop 84%, block 10% | clear 67%, drop 33% | smash 75%, clear 25% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-9 | 4.2 | drop 73%, block 23% | drop 67%, block 33% | drop 50%, smash 33% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-33 | 6.9 | drop 74%, block 17% | block 47%, clear 24% | smash 75%, clear 13% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-12 | 5.5 | drop 73%, block 18% | block 57%, clear 43% | smash 60%, drive 40% |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-11 | 4.6 | drop 86%, block 10% | clear 50%, block 33% | smash 80%, drop 20% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-14 | 5.8 | drop 90%, block 7% | drop 60%, block 30% | drop 75%, smash 25% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-11 | 5.7 | drop 82%, block 14% | block 80%, drop 20% | smash 83%, drop 17% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-15 | 6.1 | drop 82%, block 13% | drop 50%, block 25% | smash 82%, drop 9% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-15 | 5.2 | drop 77%, block 18% | block 40%, drive 20% | smash 70%, drop 20% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-11 | 6.5 | drop 79%, block 13% | clear 50%, drop 33% | drop 60%, smash 20% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-26 | 6.3 | drop 75%, block 13% | drop 33%, drive 33% | smash 59%, drive 24% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-14 | 5.5 | drop 85%, block 7% | clear 50%, block 25% | smash 67%, drop 17% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-24 | 4.6 | drop 74%, block 21% | block 38%, drop 38% | smash 81%, drop 13% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-16 | 5.2 | drop 84%, block 10% | drive 33%, drop 33% | smash 50%, drop 40% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-11 | 7.8 | drop 79%, block 11% | drop 29%, clear 29% | smash 75%, drive 25% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 90% | 107-39 | 6.8 | drop 75%, block 16% | drop 36%, clear 29% | smash 68%, drive 24% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-15 | 6.1 | drop 80%, block 8% | drop 44%, block 33% | smash 67%, drop 33% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-30 | 7.9 | drop 78%, block 12% | clear 35%, block 35% | smash 54%, clear 31% |

Oyuncunun vuruş dağılımı: drop 48%, clear 28%, block 12%, drive 3%, lift 2%, jump 2%, smash 1%, push 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 95%, Rakip fileye taktı 3%, FİLE ÖNÜ SAYISI 1%, Dışarı! Bıraktın, sayı senin 1%, SIÇRAYARAK SMAÇ SAYISI 0%. Kaybedilen: Kaçtı 49%, Dışarı 29%, Fileye takıldı 22%.

## Zor, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-9 | 3.6 | drop 77%, clear 9% | clear 50%, block 25% | drop 40%, smash 40% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-14 | 3.7 | drop 73%, block 23% | drop 44%, clear 33% | smash 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-8 | 5.8 | drop 83%, block 12% | clear 100% | smash 67%, drop 33% |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-8 | 3.8 | drop 85%, block 8% | drop 60%, clear 40% | smash 67%, clear 33% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-6 | 3.9 | drop 75%, block 19% | drop 50%, block 50% | smash 100% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-10 | 5.8 | drop 82%, block 12% | clear 40%, block 20% | smash 60%, lift 20% |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-12 | 4.2 | drop 74%, block 21% | block 44%, clear 22% | smash 67%, drop 33% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-8 | 4.1 | drop 82%, block 9% | drop 38%, block 38% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-6 | 3.6 | drop 77%, block 20% | block 100% | smash 100% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-8 | 4.7 | drop 80%, block 12% | clear 43%, block 29% | smash 100% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-13 | 5.8 | drop 80%, block 10% | clear 50%, drop 42% | smash 100% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-15 | 5.5 | drop 79%, block 13% | clear 57%, block 43% | smash 63%, drive 25% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-3 | 3.7 | drop 83%, block 13% | clear 100% | smash 100% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-9 | 6.2 | drop 81%, block 14% | clear 50%, drive 25% | smash 60%, clear 40% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-10 | 4.3 | drop 85%, block 11% | block 33%, clear 33% | smash 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-9 | 4.6 | drop 85%, block 7% | clear 63%, drop 25% | clear 100% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-7 | 3.9 | drop 69%, block 28% | block 67%, clear 33% | smash 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-4 | 4.4 | drop 85%, block 9% | clear 100% | clear 50%, smash 50% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-4 | 4.5 | drop 79%, block 13% | drop 33%, clear 33% | smash 100% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-7 | 5.6 | drop 83%, block 14% | clear 75%, block 25% | smash 67%, drop 33% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-7 | 4.4 | drop 78%, block 16% | clear 100% | smash 50%, drive 33% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-7 | 4.3 | drop 83%, block 10% | clear 40%, drop 40% | lift 50%, smash 50% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-7 | 4.9 | drop 83%, drive 8% | clear 50%, drive 17% | clear 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-13 | 5.2 | drop 80%, block 13% | block 50%, drive 17% | smash 57%, drop 14% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-5 | 4.8 | drop 80%, block 18% | clear 50%, block 50% | smash 67%, clear 33% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-9 | 6.4 | drop 83%, block 10% | drive 40%, drop 40% | smash 75%, clear 25% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-5 | 4.8 | drop 84%, block 8% | clear 100% | clear 100% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-11 | 4.5 | drop 79%, block 15% | clear 56%, block 22% | smash 100% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-20 | 4.9 | drop 83%, block 15% | clear 25%, drive 25% | smash 83%, drop 8% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-13 | 4.6 | drop 76%, block 23% | block 67%, clear 33% | smash 100% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-6 | 6.0 | drop 88%, block 9% | clear 50%, block 25% | smash 100% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-13 | 3.9 | drop 72%, block 27% | drop 71%, clear 14% | smash 67%, drop 33% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-11 | 4.7 | drop 79%, block 15% | drive 33%, block 33% | smash 80%, clear 20% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-11 | 4.7 | drop 80%, block 18% | drop 43%, clear 43% | drive 50%, clear 25% |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-12 | 4.6 | drop 87%, block 9% | drop 44%, block 33% | smash 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-11 | 4.8 | drop 85%, block 10% | drop 67%, clear 33% | drop 60%, smash 40% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-15 | 4.7 | drop 87%, block 10% | clear 57%, drop 43% | smash 63%, clear 25% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-9 | 4.6 | drop 82%, block 14% | clear 57%, block 14% | smash 100% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-10 | 4.4 | drop 73%, block 19% | block 75%, clear 25% | smash 83%, drop 17% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-8 | 5.8 | drop 81%, block 12% | drop 50%, clear 33% | clear 100% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-13 | 5.4 | drop 76%, block 16% | clear 50%, block 33% | drive 43%, smash 29% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-5 | 4.9 | drop 85%, block 8% | drop 80%, clear 20% | - |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-8 | 4.3 | drop 77%, block 21% | drive 50%, drop 25% | smash 75%, clear 25% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-10 | 4.2 | drop 87%, block 9% | drop 43%, block 29% | smash 67%, drop 33% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-9 | 5.7 | drop 85%, block 11% | clear 40%, block 40% | smash 75%, drop 25% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-18 | 6.0 | drop 69%, block 24% | block 43%, clear 43% | smash 55%, drive 36% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-6 | 5.1 | drop 82%, block 12% | block 50%, drive 50% | smash 50%, clear 25% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-13 | 6.1 | drop 74%, block 22% | clear 71%, block 14% | smash 50%, drop 33% |

Oyuncunun vuruş dağılımı: drop 51%, clear 28%, block 11%, drive 3%, jump 2%, lift 2%, smash 2%, push 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 96%, Rakip fileye taktı 2%, FİLE ÖNÜ SAYISI 1%, Dışarı! Bıraktın, sayı senin 0%, SIÇRAYARAK SMAÇ SAYISI 0%. Kaybedilen: Kaçtı 43%, Dışarı 34%, Fileye takıldı 23%.

## Usta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-2 | 3.8 | drop 74%, block 12% | block 100% | smash 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-9 | 3.9 | drop 74%, block 22% | block 57%, clear 14% | clear 50%, smash 50% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-6 | 5.7 | drop 82%, block 14% | block 33%, clear 33% | smash 100% |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-8 | 3.9 | drop 83%, block 8% | drop 100% | smash 67%, drop 33% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-10 | 3.7 | drop 76%, block 22% | block 50%, drop 25% | smash 83%, drop 17% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-15 | 6.3 | drop 84%, block 12% | clear 60%, block 20% | smash 80%, drop 20% |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-16 | 4.7 | drop 68%, block 24% | clear 45%, block 27% | smash 80%, clear 20% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-9 | 4.3 | drop 85%, block 10% | drop 60%, clear 20% | smash 100% |
| Asya Turu 3 · Seul | 10 | 100% | 110-9 | 4.0 | drop 74%, block 24% | block 33%, drop 33% | smash 100% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-13 | 5.5 | drop 80%, block 16% | drop 60%, block 20% | smash 88%, lift 13% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-10 | 6.7 | drop 81%, block 13% | clear 50%, drop 17% | smash 75%, clear 25% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-21 | 5.2 | drop 84%, block 10% | block 50%, clear 40% | drive 55%, smash 36% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-4 | 4.1 | drop 87%, block 8% | clear 50%, drop 50% | smash 100% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-13 | 5.9 | drop 77%, block 15% | clear 50%, drop 30% | smash 67%, clear 33% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-14 | 4.7 | drop 87%, block 10% | drop 43%, clear 29% | smash 57%, drop 43% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-10 | 4.3 | drop 88%, block 9% | drop 43%, clear 29% | clear 33%, smash 33% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-4 | 4.5 | drop 82%, block 17% | - | smash 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-7 | 4.8 | drop 91%, block 7% | drop 50%, clear 25% | drop 67%, smash 33% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-13 | 4.4 | drop 81%, block 17% | clear 38%, block 38% | smash 60%, clear 20% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-12 | 6.6 | drop 86%, block 12% | clear 63%, drop 25% | smash 75%, clear 25% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-21 | 6.1 | drop 74%, block 18% | drop 38%, block 31% | smash 50%, drive 25% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-8 | 5.0 | drop 79%, block 17% | drop 40%, block 20% | smash 67%, drop 33% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-4 | 5.1 | drop 83%, block 11% | clear 67%, drop 33% | smash 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-23 | 5.8 | drop 82%, block 12% | block 43%, clear 29% | smash 56%, drop 31% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-16 | 5.2 | drop 80%, block 16% | block 40%, clear 40% | smash 83%, clear 17% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-9 | 6.3 | drop 86%, block 11% | clear 67%, block 17% | smash 67%, drop 33% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-9 | 6.6 | drop 85%, block 14% | clear 80%, drop 20% | smash 75%, drop 25% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-8 | 5.7 | drop 85%, block 9% | block 100% | smash 83%, drop 17% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-8 | 5.8 | drop 76%, block 17% | drop 50%, block 33% | smash 50%, drive 50% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-14 | 4.8 | drop 74%, block 24% | block 50%, drive 25% | smash 90%, drop 10% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-5 | 6.7 | drop 70%, block 22% | drop 50%, block 25% | smash 100% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-18 | 4.5 | drop 75%, block 24% | block 57%, drop 43% | smash 73%, drop 27% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-17 | 5.7 | drop 83%, block 12% | drop 50%, clear 25% | smash 60%, clear 40% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-21 | 4.7 | drop 77%, block 19% | drop 43%, block 43% | smash 43%, drive 36% |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-10 | 5.0 | drop 85%, block 11% | drop 33%, clear 33% | smash 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-19 | 5.8 | drop 78%, block 18% | clear 50%, block 33% | drop 57%, smash 29% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-11 | 5.4 | drop 74%, block 17% | clear 50%, drop 33% | smash 60%, drop 40% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-8 | 5.3 | drop 80%, block 15% | clear 50%, block 25% | smash 75%, drop 25% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-21 | 5.6 | drop 69%, block 30% | block 78%, drop 22% | smash 50%, drop 42% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-12 | 6.2 | drop 80%, block 14% | drop 70%, clear 20% | drop 50%, smash 50% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-22 | 6.2 | drop 80%, block 16% | clear 47%, block 33% | smash 86%, drive 14% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-9 | 6.4 | drop 86%, block 7% | block 80%, drop 20% | smash 75%, drop 25% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-27 | 4.6 | drop 70%, block 26% | clear 38%, drop 38% | smash 63%, drop 32% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-14 | 6.2 | drop 83%, block 11% | drop 75%, clear 25% | drop 70%, smash 30% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-12 | 6.5 | drop 84%, block 9% | clear 44%, drop 33% | smash 100% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-20 | 6.3 | drop 77%, block 19% | drop 36%, block 36% | smash 67%, drive 33% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-8 | 6.0 | drop 82%, block 10% | block 60%, clear 20% | smash 33%, drop 33% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-8 | 6.6 | drop 77%, block 16% | block 60%, drop 40% | smash 67%, drop 33% |

Oyuncunun vuruş dağılımı: drop 49%, clear 28%, block 14%, drive 2%, lift 2%, jump 2%, smash 1%, push 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 96%, Rakip fileye taktı 2%, FİLE ÖNÜ SAYISI 1%, SIÇRAYARAK SMAÇ SAYISI 0%, Dışarı! Bıraktın, sayı senin 0%. Kaybedilen: Kaçtı 46%, Dışarı 33%, Fileye takıldı 21%.

## Bayraklar

- Kolay, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, elle koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
