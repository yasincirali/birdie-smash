# Birdie Smash ML-Agents raporu

- İnsan sınırları: açık (≈200 ms tepki, kaydırma ve isabet saçılımı)
- Oyuncu: ML-Agents PPO ajanı, 20,000,000 eğitim adımı, model birdie@04efbb8
- Maç: 1920, sayı 21718; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-4 | 3.6 | drop 64%, block 16% | block 50%, clear 50% | drop 50%, clear 50% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-1 | 4.0 | block 45%, drop 39% | - | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-0 | 5.8 | drop 83%, block 10% | - | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-2 | 3.7 | drop 58%, block 27% | drop 100% | drop 100% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-3 | 4.0 | block 52%, drop 35% | clear 100% | smash 50%, drop 50% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-2 | 6.3 | drop 72%, block 19% | block 50%, drop 50% | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-6 | 3.7 | drop 48%, block 35% | clear 100% | drop 100% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-2 | 3.8 | drop 69%, block 20% | clear 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-1 | 3.9 | block 49%, drop 39% | clear 100% | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-2 | 4.3 | drop 48%, block 43% | block 50%, clear 50% | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-0 | 6.4 | drop 72%, block 18% | - | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-9 | 4.6 | drop 57%, block 30% | clear 43%, drop 29% | smash 50%, drop 50% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-7 | 4.1 | block 48%, drop 39% | clear 60%, drop 40% | smash 50%, drop 50% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-10 | 6.0 | drop 54%, block 42% | clear 63%, drop 13% | drop 50%, clear 50% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-1 | 4.5 | drop 50%, block 34% | - | drop 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 4.1 | block 56%, drop 35% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-3 | 4.2 | block 52%, drop 30% | clear 100% | drop 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-1 | 4.2 | drop 53%, block 41% | - | clear 100% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-3 | 4.1 | drop 55%, block 36% | clear 50%, block 50% | smash 100% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-2 | 6.0 | drop 66%, block 30% | clear 100% | clear 100% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-6 | 4.3 | drop 50%, block 38% | drop 33%, clear 33% | smash 67%, drop 33% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-2 | 4.3 | drop 67%, block 23% | clear 100% | smash 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-2 | 4.2 | drop 52%, block 44% | clear 100% | clear 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-3 | 4.5 | drop 53%, block 40% | clear 50%, drop 50% | drop 100% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-4 | 4.3 | drop 61%, block 31% | clear 100% | drop 100% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-2 | 7.2 | drop 67%, block 25% | clear 100% | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-4 | 4.3 | drop 56%, block 39% | block 67%, clear 33% | drop 100% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-5 | 4.4 | drop 69%, block 27% | clear 100% | clear 67%, drop 33% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-1 | 4.3 | drop 51%, block 39% | clear 100% | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-3 | 4.2 | block 55%, drop 34% | block 33%, kill 33% | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-2 | 6.1 | block 48%, drop 44% | clear 100% | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-0 | 4.1 | block 57%, drop 36% | - | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-4 | 4.7 | drop 49%, block 46% | clear 100% | clear 50%, drop 50% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-1 | 4.5 | block 50%, drop 39% | clear 100% | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-3 | 4.3 | block 51%, drop 43% | clear 50%, block 50% | smash 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-4 | 4.9 | drop 57%, block 33% | clear 33%, drop 33% | drop 100% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-1 | 3.9 | drop 74%, block 21% | - | smash 100% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-1 | 4.7 | block 52%, drop 44% | - | clear 100% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-3 | 4.1 | block 49%, drop 39% | kill 67%, block 33% | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-3 | 5.5 | drop 58%, block 36% | drop 33%, block 33% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-1 | 5.7 | drop 53%, block 38% | clear 100% | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-6 | 4.3 | block 47%, drop 45% | clear 75%, block 25% | clear 100% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-0 | 4.2 | block 53%, drop 36% | - | - |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-1 | 4.8 | drop 58%, block 37% | block 100% | - |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-4 | 5.7 | drop 62%, block 28% | clear 75%, block 25% | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-3 | 5.2 | drop 48%, block 36% | clear 100% | clear 100% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-1 | 4.2 | block 51%, drop 41% | drop 100% | - |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-5 | 5.3 | drop 50%, block 44% | drop 60%, clear 40% | - |

Oyuncunun vuruş dağılımı: drop 36%, clear 29%, block 23%, kill 6%, jump 2%, push 2%, smash 2%, drive 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 90%, FİLE ÖNÜ SAYISI 7%, Rakip fileye taktı 2%, SIÇRAYARAK SMAÇ SAYISI 0%, Dışarı! Bıraktın, sayı senin 0%. Kaybedilen: Dışarı 64%, Kaçtı 30%, Fileye takıldı 6%.

## Orta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-1 | 3.6 | drop 65%, block 21% | clear 100% | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-4 | 4.0 | block 44%, drop 42% | kill 50%, block 50% | smash 50%, drop 50% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-7 | 6.0 | drop 69%, block 23% | clear 67%, block 17% | clear 100% |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-0 | 3.6 | drop 55%, block 36% | - | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-4 | 4.0 | block 49%, drop 38% | clear 50%, drop 25% | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-5 | 6.9 | drop 72%, block 20% | clear 75%, block 25% | smash 100% |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-1 | 4.6 | drop 51%, block 38% | clear 100% | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-5 | 3.8 | drop 67%, block 22% | drop 100% | smash 50%, lift 50% |
| Asya Turu 3 · Seul | 10 | 100% | 110-1 | 4.0 | block 50%, drop 38% | block 100% | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-5 | 4.3 | drop 55%, block 42% | clear 100% | clear 50%, smash 50% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-2 | 6.4 | drop 70%, block 25% | clear 100% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-1 | 5.1 | drop 58%, block 32% | - | clear 100% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-0 | 4.2 | block 63%, drop 31% | - | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-4 | 6.6 | drop 63%, block 32% | clear 100% | smash 100% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-1 | 4.4 | drop 48%, block 45% | - | drop 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 4.3 | block 53%, drop 40% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-2 | 4.6 | block 48%, drop 43% | kill 50%, drop 50% | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-5 | 4.7 | block 56%, drop 38% | clear 67%, block 33% | clear 100% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-0 | 4.2 | drop 51%, block 41% | - | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-5 | 6.6 | drop 64%, block 33% | clear 75%, block 25% | clear 100% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 4.3 | drop 53%, block 34% | clear 100% | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-5 | 5.6 | drop 69%, block 26% | clear 50%, block 25% | drop 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-5 | 4.7 | drop 49%, block 42% | drop 33%, clear 33% | smash 50%, clear 50% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-4 | 5.4 | drop 57%, block 35% | clear 67%, block 33% | smash 100% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-2 | 4.9 | drop 52%, block 43% | clear 100% | clear 100% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-7 | 6.8 | drop 65%, block 31% | clear 100% | clear 100% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-7 | 5.0 | drop 49%, block 44% | clear 60%, block 40% | smash 50%, clear 50% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-3 | 4.7 | drop 72%, block 21% | - | drop 33%, smash 33% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-3 | 4.8 | drop 59%, block 31% | clear 100% | drop 100% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-1 | 4.3 | block 54%, drop 33% | - | smash 100% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-5 | 6.3 | drop 57%, block 36% | clear 100% | clear 100% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-0 | 4.3 | block 50%, drop 38% | - | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-7 | 4.7 | drop 53%, block 41% | clear 67%, block 33% | smash 50%, clear 50% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-3 | 4.9 | drop 50%, block 35% | clear 67%, block 33% | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-4 | 4.5 | drop 52%, block 43% | block 100% | clear 67%, smash 33% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-3 | 5.6 | drop 69%, block 28% | clear 50%, block 50% | smash 100% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-3 | 4.3 | drop 70%, block 25% | clear 100% | smash 100% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-5 | 4.9 | drop 52%, block 36% | clear 100% | drop 75%, smash 25% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-3 | 4.5 | block 54%, drop 37% | clear 100% | clear 100% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-1 | 6.0 | drop 62%, block 38% | clear 100% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-2 | 6.1 | drop 52%, block 38% | drop 50%, block 50% | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-8 | 5.4 | drop 52%, block 41% | block 67%, clear 33% | clear 100% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-2 | 4.6 | block 56%, drop 36% | clear 100% | clear 100% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-3 | 5.7 | drop 73%, block 22% | drop 50%, clear 50% | lift 100% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-5 | 5.5 | drop 54%, block 41% | clear 67%, block 33% | clear 100% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-4 | 5.5 | drop 50%, block 37% | clear 67%, block 33% | clear 100% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-2 | 5.0 | drop 58%, block 38% | clear 50%, block 50% | - |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-4 | 6.3 | drop 60%, block 34% | clear 100% | drop 100% |

Oyuncunun vuruş dağılımı: drop 37%, clear 28%, block 22%, kill 6%, jump 2%, smash 2%, push 2%, drive 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 91%, FİLE ÖNÜ SAYISI 6%, Rakip fileye taktı 2%, SIÇRAYARAK SMAÇ SAYISI 0%, SMAÇ SAYISI 0%. Kaybedilen: Dışarı 64%, Kaçtı 33%, Fileye takıldı 3%.

## Zor, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-0 | 3.9 | drop 68%, block 14% | - | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-0 | 3.9 | drop 46%, block 37% | - | - |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-3 | 5.7 | drop 71%, block 23% | clear 67%, block 33% | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-1 | 4.2 | drop 58%, block 23% | - | drop 100% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-0 | 4.1 | block 51%, drop 40% | - | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-3 | 5.9 | drop 77%, block 21% | clear 100% | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-3 | 4.4 | drop 60%, block 32% | clear 67%, drop 33% | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-2 | 4.1 | drop 65%, block 28% | clear 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-2 | 4.0 | block 49%, drop 40% | clear 50%, block 50% | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-6 | 4.4 | drop 58%, block 37% | clear 67%, block 33% | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-3 | 5.9 | drop 73%, block 23% | block 100% | clear 50%, smash 50% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-2 | 5.0 | drop 59%, block 29% | clear 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-5 | 3.9 | block 48%, drop 47% | block 75%, clear 25% | drop 100% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-1 | 6.0 | drop 61%, block 36% | - | clear 100% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-1 | 4.2 | drop 51%, block 42% | - | clear 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-1 | 4.3 | drop 49%, block 45% | block 100% | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-5 | 4.3 | block 53%, drop 43% | block 50%, clear 50% | drop 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-0 | 4.1 | block 56%, drop 43% | - | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-3 | 3.8 | drop 56%, block 36% | clear 100% | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-7 | 5.9 | drop 53%, block 43% | clear 80%, block 20% | clear 50%, lift 50% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-2 | 4.4 | drop 55%, block 36% | - | drop 100% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-0 | 4.3 | drop 63%, block 32% | - | - |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-9 | 4.2 | block 56%, drop 38% | block 33%, clear 33% | clear 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-3 | 5.0 | drop 55%, block 36% | - | clear 67%, lift 33% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-3 | 4.5 | block 54%, drop 38% | clear 100% | drop 100% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-10 | 6.7 | drop 61%, block 30% | clear 43%, block 43% | clear 100% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-1 | 4.1 | drop 52%, block 47% | block 100% | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-1 | 4.2 | drop 64%, block 34% | - | clear 100% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-1 | 4.7 | drop 50%, block 46% | clear 100% | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-1 | 3.9 | block 61%, drop 33% | kill 100% | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-7 | 5.0 | drop 57%, block 40% | clear 100% | clear 100% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-1 | 4.1 | block 49%, drop 49% | - | drop 100% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-6 | 5.3 | drop 50%, block 48% | clear 100% | drop 50%, smash 50% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-5 | 4.5 | block 47%, drop 46% | - | clear 60%, drop 40% |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-0 | 4.5 | block 59%, drop 33% | - | - |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-2 | 4.5 | drop 66%, block 28% | clear 100% | drop 100% |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-4 | 4.4 | drop 71%, block 24% | clear 100% | clear 50%, drop 50% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-3 | 5.2 | block 50%, drop 48% | clear 100% | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-2 | 4.3 | block 52%, drop 42% | clear 100% | drop 100% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-3 | 5.7 | drop 61%, block 38% | clear 100% | drop 100% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-7 | 5.8 | drop 57%, block 34% | clear 75%, block 25% | clear 100% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-0 | 4.3 | block 56%, drop 42% | - | - |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-4 | 4.5 | block 59%, drop 39% | clear 100% | drop 67%, clear 33% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-6 | 4.0 | drop 71%, block 27% | clear 40%, block 40% | clear 100% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-4 | 6.1 | drop 64%, block 33% | clear 50%, block 50% | drop 50%, clear 50% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-6 | 4.9 | drop 51%, block 38% | block 50%, clear 50% | clear 100% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-7 | 5.1 | block 52%, drop 44% | drop 40%, block 20% | clear 100% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-7 | 5.1 | drop 58%, block 38% | clear 75%, drop 25% | clear 100% |

Oyuncunun vuruş dağılımı: drop 39%, clear 27%, block 23%, kill 3%, jump 2%, smash 2%, drive 1%, push 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 94%, FİLE ÖNÜ SAYISI 3%, Rakip fileye taktı 2%, SIÇRAYARAK SMAÇ SAYISI 0%, SMAÇ SAYISI 0%. Kaybedilen: Dışarı 62%, Kaçtı 37%, Fileye takıldı 1%.

## Usta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-0 | 3.7 | drop 64%, block 23% | - | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-3 | 4.2 | block 51%, drop 44% | clear 100% | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-0 | 6.7 | drop 71%, block 24% | - | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-3 | 3.8 | drop 63%, block 23% | clear 100% | clear 100% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-1 | 4.2 | drop 46%, block 45% | clear 100% | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-3 | 5.6 | drop 77%, block 19% | clear 100% | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-0 | 4.2 | drop 58%, block 35% | - | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-1 | 3.8 | drop 67%, block 29% | drop 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-2 | 3.8 | block 48%, drop 45% | clear 100% | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-4 | 5.0 | drop 53%, block 40% | clear 100% | clear 50%, lift 50% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-4 | 5.9 | drop 67%, block 29% | clear 50%, drop 25% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-7 | 4.2 | drop 66%, block 27% | clear 67%, block 17% | clear 100% |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-1 | 3.8 | block 49%, drop 49% | clear 100% | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-8 | 5.7 | drop 64%, block 32% | clear 57%, block 29% | smash 100% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-3 | 4.7 | drop 50%, block 45% | clear 67%, block 33% | - |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-1 | 4.4 | block 51%, drop 48% | block 100% | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-7 | 4.2 | block 47%, drop 46% | clear 33%, kill 33% | clear 75%, smash 25% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-3 | 4.4 | block 51%, drop 44% | block 100% | clear 100% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-5 | 4.1 | drop 58%, block 39% | clear 75%, block 25% | drop 100% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-3 | 6.2 | drop 69%, block 29% | clear 100% | lift 100% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 5.2 | drop 52%, block 36% | - | clear 100% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-4 | 4.6 | drop 70%, block 27% | clear 100% | clear 67%, drop 33% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-5 | 4.7 | block 53%, drop 42% | clear 50%, block 50% | clear 67%, drop 33% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-0 | 5.0 | drop 57%, block 41% | - | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-1 | 4.1 | drop 47%, block 46% | - | clear 100% |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-6 | 6.5 | drop 72%, block 25% | block 33%, clear 33% | clear 100% |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-1 | 4.6 | drop 53%, block 45% | - | clear 100% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-3 | 5.1 | drop 69%, block 26% | clear 100% | clear 100% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-2 | 4.8 | drop 58%, block 35% | - | clear 100% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-6 | 4.7 | block 58%, drop 38% | clear 50%, block 50% | drop 50%, clear 50% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-7 | 6.5 | drop 55%, block 43% | clear 75%, block 25% | drop 33%, clear 33% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-1 | 4.1 | block 48%, drop 48% | clear 100% | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-3 | 5.5 | drop 52%, block 45% | block 50%, clear 50% | clear 100% |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-4 | 4.7 | drop 53%, block 38% | block 50%, clear 50% | clear 100% |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-1 | 4.4 | block 54%, drop 42% | - | clear 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-1 | 4.9 | drop 74%, block 22% | drop 100% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-3 | 5.9 | drop 73%, block 23% | clear 100% | lift 100% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-1 | 5.2 | block 53%, drop 43% | - | lift 100% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-2 | 4.1 | block 58%, drop 38% | clear 100% | clear 100% |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-2 | 6.6 | drop 59%, block 37% | clear 100% | drop 100% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-3 | 5.0 | drop 58%, block 38% | clear 100% | clear 100% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-8 | 4.8 | drop 53%, block 41% | block 50%, clear 50% | clear 50%, drop 25% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-3 | 4.3 | block 61%, drop 34% | - | clear 33%, smash 33% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-7 | 5.7 | drop 71%, block 25% | block 100% | clear 50%, drop 17% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-6 | 5.5 | drop 71%, block 27% | clear 100% | clear 67%, smash 33% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-4 | 6.1 | drop 50%, block 41% | block 67%, clear 33% | clear 100% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-11 | 4.3 | drop 50%, block 45% | block 50%, clear 50% | clear 80%, drop 20% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-1 | 5.6 | drop 62%, block 34% | clear 100% | - |

Oyuncunun vuruş dağılımı: drop 41%, clear 26%, block 23%, kill 3%, jump 3%, smash 2%, push 1%, drive 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 94%, FİLE ÖNÜ SAYISI 3%, Rakip fileye taktı 3%, SIÇRAYARAK SMAÇ SAYISI 1%, SMAÇ SAYISI 0%. Kaybedilen: Dışarı 54%, Kaçtı 44%, Fileye takıldı 1%.

## Bayraklar

- Kolay, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
