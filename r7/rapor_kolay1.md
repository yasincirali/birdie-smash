# Birdie Smash ML-Agents raporu

- Oyuncu: ML-Agents PPO ajanı, 20,000,000 eğitim adımı, model birdie@c7378eb
- Maç: 1920, sayı 21501; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-6 | 3.5 | block 47%, kill 41% | clear 50%, block 50% | drop 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-4 | 3.4 | block 69%, kill 21% | block 100% | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-5 | 4.0 | kill 41%, block 36% | clear 100% | drop 100% |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-3 | 3.3 | block 63%, kill 30% | clear 100% | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-0 | 3.7 | block 72%, kill 28% | - | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 4.1 | kill 50%, block 27% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-3 | 4.3 | block 75%, kill 23% | clear 100% | drop 100% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-4 | 3.6 | block 60%, kill 36% | clear 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-1 | 3.7 | block 69%, kill 31% | - | drop 100% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-2 | 4.0 | block 74%, kill 26% | block 100% | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-1 | 4.4 | kill 53%, block 43% | block 100% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-0 | 4.1 | block 65%, kill 35% | - | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-2 | 3.8 | block 65%, kill 34% | clear 100% | drop 100% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-1 | 4.5 | kill 62%, block 32% | block 100% | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-4 | 4.2 | block 67%, kill 33% | clear 67%, kill 33% | drop 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-5 | 4.0 | block 69%, kill 31% | block 67%, drop 33% | drop 100% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-2 | 3.8 | block 81%, kill 19% | clear 100% | drop 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-0 | 4.3 | block 54%, kill 45% | - | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-1 | 4.1 | block 61%, kill 39% | - | drop 100% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-1 | 4.8 | kill 45%, block 42% | - | drop 100% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 4.4 | block 67%, kill 32% | smash 100% | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-2 | 4.2 | block 59%, kill 41% | block 100% | drop 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-5 | 3.9 | block 60%, kill 39% | block 67%, clear 33% | drop 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-1 | 4.7 | block 54%, kill 46% | block 100% | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-3 | 3.9 | block 71%, kill 29% | block 67%, clear 33% | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-2 | 6.0 | kill 53%, block 46% | clear 100% | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-4 | 4.5 | block 57%, kill 43% | block 100% | drop 100% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-0 | 4.0 | block 53%, kill 46% | - | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-0 | 4.7 | block 62%, kill 38% | - | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-2 | 3.8 | block 70%, kill 30% | - | drop 100% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-1 | 4.7 | kill 55%, block 43% | block 100% | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-2 | 3.8 | block 72%, kill 28% | block 100% | drop 100% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-2 | 4.5 | block 64%, kill 35% | clear 50%, block 50% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-2 | 4.4 | block 63%, kill 37% | clear 100% | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-2 | 4.4 | block 63%, kill 37% | clear 100% | drop 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-2 | 4.0 | block 51%, kill 49% | clear 100% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-1 | 3.8 | block 63%, kill 37% | clear 100% | - |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-2 | 4.7 | block 66%, kill 34% | block 100% | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-2 | 3.9 | block 71%, kill 29% | block 50%, clear 50% | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-0 | 4.8 | kill 57%, block 32% | - | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-2 | 4.2 | block 67%, kill 33% | block 50%, drop 50% | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-6 | 4.8 | block 51%, kill 49% | block 100% | clear 100% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-0 | 3.8 | block 81%, kill 18% | - | - |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-2 | 3.6 | block 53%, kill 47% | clear 100% | - |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-1 | 4.2 | block 44%, kill 43% | block 100% | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-2 | 4.4 | block 56%, kill 44% | block 100% | drop 100% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-1 | 4.1 | block 60%, kill 39% | - | clear 100% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-1 | 4.5 | block 67%, kill 33% | clear 100% | - |

Oyuncunun vuruş dağılımı: block 43%, kill 25%, drop 18%, clear 13%, smash 1%, push 0%.
Kazanılan sayının nedeni: YETİŞEMEDİ 60%, FİLE ÖNÜ SAYISI 37%, Rakip fileye taktı 2%, SMAÇ SAYISI 0%, Dışarı! Bıraktın, sayı senin 0%. Kaybedilen: Dışarı 40%, Kaçtı 38%, Fileye takıldı 13%, Servis hatası 10%.

## Orta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-8 | 3.5 | block 56%, kill 39% | clear 100% | drop 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-6 | 3.7 | block 70%, kill 26% | block 100% | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-2 | 4.2 | kill 55%, block 39% | clear 50%, block 50% | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-4 | 3.4 | block 66%, kill 31% | clear 100% | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-2 | 3.7 | block 81%, kill 19% | clear 100% | - |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 4.1 | kill 53%, block 37% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-1 | 4.4 | block 61%, kill 39% | clear 100% | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-1 | 3.6 | block 55%, kill 44% | clear 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-3 | 3.6 | block 79%, kill 21% | clear 100% | drop 100% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-0 | 4.9 | block 67%, kill 33% | - | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-1 | 5.0 | kill 68%, block 31% | block 100% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-2 | 4.1 | block 63%, kill 37% | clear 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-0 | 4.2 | block 62%, kill 38% | - | - |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-0 | 4.4 | kill 53%, block 46% | - | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-1 | 4.1 | block 62%, kill 38% | block 100% | - |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-2 | 4.1 | block 66%, kill 33% | clear 100% | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-3 | 3.6 | block 68%, kill 32% | block 100% | drop 100% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-4 | 4.3 | block 58%, kill 42% | block 67%, clear 33% | clear 100% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-2 | 4.1 | block 66%, kill 34% | block 50%, clear 50% | - |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-2 | 4.9 | kill 54%, block 36% | clear 100% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 4.3 | block 53%, kill 47% | clear 100% | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-5 | 4.4 | block 50%, kill 50% | block 50%, clear 50% | drop 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-8 | 4.2 | block 64%, kill 36% | block 50%, clear 50% | clear 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-2 | 4.6 | block 51%, kill 49% | clear 100% | clear 100% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-3 | 4.4 | block 70%, kill 30% | block 67%, clear 33% | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-1 | 7.4 | kill 61%, block 39% | block 100% | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-1 | 4.8 | kill 51%, block 49% | clear 100% | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-2 | 3.9 | kill 56%, block 44% | clear 100% | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-1 | 4.3 | block 61%, kill 39% | clear 100% | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-1 | 4.3 | block 70%, kill 30% | - | drop 100% |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-1 | 5.8 | kill 59%, block 41% | block 100% | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-5 | 4.1 | block 75%, kill 25% | block 67%, clear 33% | drop 100% |
| Amerika Turu 3 · Lima | 10 | 100% | 110-2 | 4.6 | block 62%, kill 37% | clear 100% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-1 | 4.4 | block 58%, kill 42% | clear 100% | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-5 | 4.5 | block 58%, kill 41% | - | clear 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-1 | 4.1 | block 51%, kill 49% | clear 100% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-0 | 3.8 | block 59%, kill 41% | - | - |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-2 | 4.3 | block 64%, kill 36% | clear 100% | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-0 | 4.7 | block 66%, kill 33% | - | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-1 | 6.3 | kill 54%, block 37% | drop 100% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-1 | 4.6 | block 59%, kill 41% | clear 100% | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-6 | 4.2 | block 64%, kill 35% | block 100% | clear 100% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-2 | 4.3 | block 73%, kill 27% | clear 100% | drop 100% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-0 | 4.1 | kill 52%, block 48% | - | - |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-4 | 5.4 | kill 52%, block 42% | clear 100% | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-0 | 4.6 | block 59%, kill 41% | - | - |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-5 | 4.7 | kill 54%, block 45% | block 100% | clear 100% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-0 | 4.8 | block 53%, kill 47% | - | - |

Oyuncunun vuruş dağılımı: block 42%, kill 26%, drop 18%, clear 13%, smash 1%, push 0%.
Kazanılan sayının nedeni: YETİŞEMEDİ 57%, FİLE ÖNÜ SAYISI 41%, Rakip fileye taktı 3%, SMAÇ SAYISI 0%, Dışarı! Bıraktın, sayı senin 0%. Kaybedilen: Dışarı 36%, Kaçtı 31%, Servis hatası 19%, Fileye takıldı 13%.

## Zor, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-6 | 3.2 | block 54%, kill 36% | clear 60%, block 40% | drop 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-4 | 3.4 | block 68%, kill 24% | kill 33%, clear 33% | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-0 | 4.1 | kill 42%, block 40% | - | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-5 | 3.5 | block 60%, kill 32% | block 67%, clear 33% | drop 100% |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-4 | 3.9 | block 78%, kill 21% | - | drop 100% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 3.7 | kill 44%, block 35% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-1 | 4.1 | block 71%, kill 27% | clear 100% | - |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-0 | 3.5 | block 60%, kill 39% | - | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-2 | 4.0 | block 70%, kill 30% | - | drop 100% |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-3 | 4.3 | block 69%, kill 31% | clear 100% | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-1 | 4.5 | kill 60%, block 31% | block 100% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-1 | 3.9 | block 58%, kill 42% | clear 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-2 | 4.2 | block 69%, kill 31% | - | drop 100% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-0 | 4.6 | kill 63%, block 33% | - | - |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-2 | 4.2 | block 73%, kill 27% | clear 100% | drop 100% |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-0 | 4.3 | block 66%, kill 34% | - | - |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-1 | 3.7 | block 73%, kill 26% | clear 100% | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-1 | 3.9 | block 62%, kill 38% | kill 100% | - |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-2 | 4.5 | block 62%, kill 37% | clear 100% | drop 100% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-1 | 4.3 | block 46%, kill 42% | block 100% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 4.0 | block 67%, kill 33% | clear 100% | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-2 | 4.6 | block 55%, kill 45% | block 100% | drop 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-1 | 4.0 | block 56%, kill 44% | drop 100% | - |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-2 | 4.3 | block 65%, kill 35% | block 100% | drop 100% |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-1 | 4.3 | block 76%, kill 24% | block 100% | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-0 | 6.0 | kill 60%, block 40% | - | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-1 | 4.3 | block 53%, kill 47% | - | drop 100% |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-2 | 3.8 | block 63%, kill 36% | clear 100% | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-1 | 4.5 | block 67%, kill 32% | clear 100% | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-3 | 3.8 | block 79%, kill 21% | clear 67%, kill 33% | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-1 | 4.8 | kill 53%, block 47% | block 100% | - |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-1 | 3.6 | block 76%, kill 24% | block 100% | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-1 | 4.7 | block 60%, kill 40% | clear 100% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-0 | 4.3 | block 65%, kill 35% | - | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-8 | 4.1 | block 65%, kill 35% | block 100% | clear 100% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-2 | 4.0 | block 54%, kill 45% | clear 50%, block 50% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-0 | 3.6 | block 51%, kill 49% | - | - |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-1 | 4.4 | block 70%, kill 30% | clear 100% | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-1 | 4.4 | block 69%, kill 31% | block 100% | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-3 | 5.1 | block 44%, kill 43% | clear 100% | drop 100% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-1 | 4.5 | block 65%, kill 35% | - | drop 100% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-7 | 4.5 | block 59%, kill 41% | block 100% | clear 100% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-2 | 4.3 | block 69%, kill 31% | - | drop 100% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-0 | 3.7 | block 59%, kill 41% | - | - |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-1 | 4.4 | kill 42%, block 40% | block 100% | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-2 | 4.6 | block 60%, kill 40% | clear 100% | drop 100% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-4 | 4.2 | block 61%, kill 39% | clear 100% | clear 100% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-2 | 4.5 | block 53%, kill 47% | clear 50%, block 50% | - |

Oyuncunun vuruş dağılımı: block 43%, kill 25%, drop 18%, clear 13%, smash 1%, push 0%.
Kazanılan sayının nedeni: YETİŞEMEDİ 61%, FİLE ÖNÜ SAYISI 37%, Rakip fileye taktı 2%, Dışarı! Bıraktın, sayı senin 0%, SMAÇ SAYISI 0%. Kaybedilen: Kaçtı 40%, Dışarı 24%, Servis hatası 18%, Fileye takıldı 17%.

## Usta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 100% | 110-4 | 3.3 | block 65%, kill 34% | clear 75%, block 25% | - |
| Yerel yol 2 · Okul turnuvası | 10 | 100% | 110-2 | 3.6 | block 76%, kill 22% | - | drop 100% |
| Yerel yol 3 · İl şampiyonası | 10 | 100% | 110-1 | 4.4 | kill 52%, block 40% | clear 100% | - |
| Yerel yol 4 · Bölge finali | 10 | 100% | 110-1 | 3.4 | block 62%, kill 35% | clear 100% | - |
| Yerel yol 5 · Ulusal lig | 10 | 100% | 110-1 | 3.9 | block 78%, kill 22% | - | drop 100% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 100% | 110-0 | 4.1 | kill 55%, block 28% | - | - |
| Asya Turu 1 · Jakarta | 10 | 100% | 110-3 | 4.2 | block 68%, kill 32% | clear 100% | drop 100% |
| Asya Turu 2 · Bangkok | 10 | 100% | 110-1 | 3.5 | block 50%, kill 49% | clear 100% | - |
| Asya Turu 3 · Seul | 10 | 100% | 110-0 | 3.8 | block 69%, kill 31% | - | - |
| Asya Turu 4 · Tokyo | 10 | 100% | 110-0 | 4.4 | block 69%, kill 31% | - | - |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 100% | 110-2 | 4.6 | kill 61%, block 37% | block 100% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 100% | 110-1 | 4.1 | block 65%, kill 34% | clear 100% | - |
| Avrupa Turu 1 · Kopenhag | 10 | 100% | 110-3 | 4.0 | block 67%, kill 33% | block 50%, clear 50% | drop 100% |
| Avrupa Turu 2 · Paris | 10 | 100% | 110-1 | 4.9 | kill 64%, block 36% | - | clear 100% |
| Avrupa Turu 3 · Birmingham | 10 | 100% | 110-0 | 4.2 | block 72%, kill 28% | - | - |
| Avrupa Turu 4 · Madrid | 10 | 100% | 110-2 | 4.3 | block 60%, kill 40% | block 100% | drop 100% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 100% | 110-0 | 3.9 | block 77%, kill 22% | - | - |
| Avrupa Turu 6 (final) · Londra finali | 10 | 100% | 110-2 | 4.6 | block 56%, kill 44% | - | clear 100% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 100% | 110-2 | 4.1 | block 58%, kill 41% | clear 100% | drop 100% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 100% | 110-1 | 5.2 | kill 50%, block 43% | block 100% | - |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 100% | 110-1 | 4.1 | block 59%, kill 41% | clear 100% | - |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 100% | 110-4 | 4.2 | block 59%, kill 41% | clear 100% | drop 100% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 100% | 110-3 | 4.0 | block 59%, kill 40% | block 50%, clear 50% | clear 100% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 100% | 110-0 | 4.4 | block 56%, kill 44% | - | - |
| Pasifik Turu 1 · Sidney | 10 | 100% | 110-1 | 4.4 | block 74%, kill 26% | clear 100% | - |
| Pasifik Turu 2 · Auckland | 10 | 100% | 110-1 | 6.4 | kill 53%, block 47% | clear 100% | - |
| Pasifik Turu 3 · Manila | 10 | 100% | 110-3 | 5.2 | block 54%, kill 46% | block 100% | - |
| Pasifik Turu 4 · Taipei | 10 | 100% | 110-3 | 4.0 | kill 53%, block 47% | clear 67%, block 33% | - |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 100% | 110-0 | 4.6 | block 64%, kill 36% | - | - |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 100% | 110-1 | 4.6 | block 76%, kill 24% | block 100% | - |
| Amerika Turu 1 · Toronto | 10 | 100% | 110-2 | 5.4 | kill 60%, block 40% | block 100% | drop 100% |
| Amerika Turu 2 · Meksiko | 10 | 100% | 110-4 | 4.2 | block 69%, kill 30% | clear 75%, block 25% | - |
| Amerika Turu 3 · Lima | 10 | 100% | 110-5 | 4.4 | block 66%, kill 34% | clear 80%, block 20% | - |
| Amerika Turu 4 · São Paulo | 10 | 100% | 110-2 | 4.1 | block 58%, kill 42% | clear 100% | - |
| Amerika Turu 5 · New York yarı finali | 10 | 100% | 110-4 | 4.6 | block 65%, kill 35% | block 100% | clear 67%, drop 33% |
| Amerika Turu 6 (final) · New York finali | 10 | 100% | 110-3 | 3.7 | block 52%, kill 48% | clear 100% | - |
| Büyük Kupa 1 · Dubai | 10 | 100% | 110-3 | 4.1 | block 53%, kill 46% | kill 50%, clear 50% | drop 100% |
| Büyük Kupa 2 · İstanbul | 10 | 100% | 110-0 | 4.6 | block 66%, kill 34% | - | - |
| Büyük Kupa 3 · Yeni Delhi | 10 | 100% | 110-0 | 4.2 | block 67%, kill 33% | - | - |
| Büyük Kupa 4 · Hong Kong | 10 | 100% | 110-1 | 6.3 | kill 50%, block 48% | clear 100% | - |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 100% | 110-0 | 4.9 | block 55%, kill 45% | - | - |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 100% | 110-7 | 4.5 | block 64%, kill 36% | block 100% | clear 100% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 100% | 110-4 | 4.4 | block 79%, kill 21% | block 67%, clear 33% | drop 100% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 100% | 110-3 | 3.6 | kill 53%, block 47% | block 50%, clear 50% | clear 100% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 100% | 110-2 | 4.6 | kill 56%, block 30% | clear 100% | - |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 100% | 110-1 | 4.7 | block 56%, kill 44% | clear 100% | - |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 100% | 110-7 | 4.6 | block 56%, kill 44% | clear 100% | clear 75%, drop 25% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 100% | 110-1 | 4.9 | block 60%, kill 39% | clear 100% | - |

Oyuncunun vuruş dağılımı: block 42%, kill 25%, drop 18%, clear 14%, smash 1%, push 0%.
Kazanılan sayının nedeni: YETİŞEMEDİ 58%, FİLE ÖNÜ SAYISI 39%, Rakip fileye taktı 2%, SMAÇ SAYISI 0%, Dışarı! Bıraktın, sayı senin 0%. Kaybedilen: Dışarı 34%, Kaçtı 31%, Servis hatası 23%, Fileye takıldı 12%.

## Bayraklar

- Kolay, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, otomatik koşu: oyuncunun ortalama galibiyeti 100%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
