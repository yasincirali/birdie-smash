# Birdie Smash ML-Agents raporu

- Oyuncu: sezgisel bot (eğitimsiz taban), model -
- Maç: 1920, sayı 30055; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 90% | 110-80 | 4.9 | clear 41%, kill 28% | clear 42%, drive 22% | smash 50%, drop 38% |
| Yerel yol 2 · Okul turnuvası | 10 | 10% | 61-105 | 6.5 | drop 36%, clear 22% | clear 43%, smash 17% | drop 53%, smash 35% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 67-110 | 7.3 | kill 33%, drop 33% | clear 43%, drive 18% | drop 57%, smash 29% |
| Yerel yol 4 · Bölge finali | 10 | 10% | 76-105 | 5.6 | clear 41%, kill 26% | clear 45%, drive 26% | drop 56%, smash 33% |
| Yerel yol 5 · Ulusal lig | 10 | 20% | 71-101 | 7.1 | drop 34%, kill 32% | clear 48%, drive 15% | smash 86%, drop 14% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 55-110 | 7.5 | drop 40%, kill 29% | clear 43%, drive 18% | clear 67%, drop 33% |
| Asya Turu 1 · Jakarta | 10 | 0% | 54-111 | 6.8 | kill 28%, smash 19% | clear 51%, drive 24% | drop 52%, smash 39% |
| Asya Turu 2 · Bangkok | 10 | 10% | 73-110 | 6.3 | kill 46%, drop 16% | clear 45%, drive 27% | drop 71%, smash 29% |
| Asya Turu 3 · Seul | 10 | 10% | 63-109 | 8.0 | kill 25%, smash 23% | clear 47%, drive 23% | smash 81%, drop 14% |
| Asya Turu 4 · Tokyo | 10 | 0% | 44-110 | 7.1 | clear 23%, drive 23% | clear 47%, drive 17% | smash 65%, drop 30% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 49-110 | 7.7 | drop 37%, kill 26% | clear 56%, smash 18% | drop 56%, smash 33% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 58-110 | 7.7 | kill 45%, drop 24% | clear 41%, smash 17% | drop 53%, smash 40% |
| Avrupa Turu 1 · Kopenhag | 10 | 10% | 73-110 | 5.7 | drop 40%, kill 28% | clear 38%, drive 25% | drop 57%, smash 29% |
| Avrupa Turu 2 · Paris | 10 | 0% | 46-110 | 7.4 | kill 50%, drop 24% | clear 49%, drive 21% | drop 54%, smash 23% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 50-110 | 7.0 | drop 31%, kill 29% | clear 43%, drive 22% | smash 56%, drop 31% |
| Avrupa Turu 4 · Madrid | 10 | 20% | 74-110 | 6.3 | drop 33%, kill 31% | clear 44%, drive 27% | drop 70%, smash 30% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 52-111 | 8.1 | kill 35%, drop 23% | clear 43%, drive 20% | smash 70%, drop 26% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 10% | 62-109 | 7.2 | kill 38%, drive 22% | clear 41%, drive 25% | drop 43%, smash 29% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 10% | 54-108 | 7.0 | drop 54%, kill 21% | clear 51%, smash 16% | drop 55%, smash 36% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 33-111 | 7.8 | drop 43%, kill 39% | clear 46%, drive 20% | drop 70%, smash 30% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 10% | 61-109 | 7.3 | kill 47%, drop 22% | clear 40%, drive 22% | drop 33%, smash 33% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 41-110 | 6.4 | kill 39%, drive 24% | clear 34%, drive 30% | drop 38%, smash 38% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 59-110 | 6.5 | kill 47%, drop 31% | drive 38%, clear 27% | drop 63%, smash 38% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 42-110 | 7.9 | drop 35%, kill 35% | clear 45%, drive 19% | smash 63%, drop 21% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 57-110 | 7.7 | kill 43%, drop 31% | clear 45%, drive 18% | drop 56%, smash 39% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 44-110 | 7.6 | drop 42%, kill 32% | clear 44%, drive 23% | smash 29%, drive 29% |
| Pasifik Turu 3 · Manila | 10 | 10% | 62-107 | 7.6 | kill 42%, drop 23% | clear 40%, drive 25% | smash 50%, drop 33% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 33-110 | 7.0 | drop 30%, kill 30% | clear 33%, drive 29% | drop 58%, smash 32% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 60-112 | 8.6 | kill 46%, drop 24% | clear 43%, drive 20% | smash 54%, drop 38% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 36-110 | 7.9 | drop 45%, kill 29% | clear 37%, drop 22% | smash 65%, drop 26% |
| Amerika Turu 1 · Toronto | 10 | 0% | 53-110 | 8.3 | drop 46%, kill 33% | clear 52%, drive 19% | smash 56%, drop 22% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 57-110 | 7.7 | kill 38%, drop 34% | clear 40%, drive 24% | smash 71%, drop 24% |
| Amerika Turu 3 · Lima | 10 | 0% | 41-110 | 7.9 | kill 32%, drop 32% | clear 42%, drive 20% | smash 58%, drop 32% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 37-110 | 7.0 | kill 39%, drop 18% | clear 50%, drive 18% | drop 56%, smash 33% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 55-111 | 6.6 | kill 38%, drop 22% | clear 41%, drive 23% | drop 55%, clear 18% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 45-110 | 7.0 | kill 41%, drop 28% | clear 35%, drive 30% | drop 63%, smash 38% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 67-113 | 6.4 | kill 44%, drop 23% | clear 40%, drive 26% | smash 40%, drop 40% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 41-111 | 8.1 | drop 46%, kill 24% | clear 45%, drive 18% | smash 50%, drop 35% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 40-110 | 8.2 | kill 37%, drop 29% | clear 46%, drive 19% | smash 74%, clear 16% |
| Büyük Kupa 4 · Hong Kong | 10 | 10% | 43-111 | 7.6 | drop 38%, kill 27% | clear 42%, smash 21% | smash 40%, drop 33% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 50-111 | 8.2 | kill 44%, drop 28% | clear 37%, drive 27% | smash 56%, drop 31% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 57-110 | 7.3 | kill 56%, drop 21% | clear 42%, drive 25% | drop 50%, smash 50% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 39-111 | 8.4 | drop 42%, kill 24% | clear 43%, drive 23% | smash 74%, drop 17% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 59-111 | 7.0 | kill 41%, drop 27% | clear 39%, drive 35% | smash 53%, drop 33% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 32-110 | 8.2 | drop 48%, kill 30% | clear 39%, drive 23% | drop 58%, smash 33% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 31-110 | 8.2 | kill 52%, drop 20% | clear 50%, drop 13% | smash 45%, drop 40% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 48-110 | 6.4 | kill 41%, drop 34% | clear 33%, drive 31% | drop 55%, smash 18% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 36-110 | 7.8 | kill 41%, drop 31% | clear 39%, drive 30% | drop 57%, smash 43% |

Oyuncunun vuruş dağılımı: clear 34%, lift 20%, drop 14%, smash 13%, drive 10%, push 5%, kill 5%.
Kazanılan sayının nedeni: YETİŞEMEDİ 47%, FİLE ÖNÜ SAYISI 32%, SMAÇ SAYISI 9%, Rakip fileye taktı 7%, SAYI! 2%. Kaybedilen: Dışarı 81%, Kaçtı 14%, Fileye takıldı 4%, Servis hatası 2%.

## Orta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 60% | 98-87 | 5.5 | clear 29%, kill 26% | clear 49%, drop 16% | drop 64%, smash 36% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 62-110 | 7.8 | drop 36%, kill 30% | clear 48%, drive 17% | smash 44%, drop 33% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 34-110 | 7.8 | drop 41%, smash 25% | clear 44%, smash 21% | smash 71%, drop 29% |
| Yerel yol 4 · Bölge finali | 10 | 10% | 81-108 | 5.5 | kill 31%, clear 30% | clear 40%, drive 27% | smash 47%, drop 47% |
| Yerel yol 5 · Ulusal lig | 10 | 30% | 75-103 | 8.1 | kill 46%, drop 20% | clear 45%, smash 18% | smash 59%, drop 31% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 39-110 | 6.7 | drop 35%, kill 35% | clear 32%, drive 29% | clear 46%, drop 38% |
| Asya Turu 1 · Jakarta | 10 | 20% | 75-110 | 9.1 | kill 46%, drop 20% | clear 47%, drive 20% | smash 86%, drop 14% |
| Asya Turu 2 · Bangkok | 10 | 0% | 60-110 | 6.9 | kill 38%, drop 31% | clear 37%, drive 33% | smash 63%, drop 37% |
| Asya Turu 3 · Seul | 10 | 0% | 59-112 | 8.0 | kill 45%, drop 24% | clear 44%, drop 20% | smash 55%, drop 41% |
| Asya Turu 4 · Tokyo | 10 | 10% | 51-108 | 7.4 | kill 60%, drop 23% | clear 43%, smash 20% | smash 50%, drop 38% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 39-110 | 8.2 | kill 38%, drop 28% | clear 46%, drive 18% | smash 38%, drop 38% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 43-110 | 7.7 | kill 41%, drop 22% | clear 35%, smash 21% | drop 53%, smash 27% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 47-110 | 7.2 | kill 34%, drop 29% | drive 36%, clear 35% | drop 75%, smash 25% |
| Avrupa Turu 2 · Paris | 10 | 0% | 25-110 | 8.3 | kill 50%, drop 29% | clear 43%, smash 21% | drop 44%, clear 22% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 46-110 | 7.5 | drop 30%, kill 30% | clear 43%, drive 21% | smash 61%, drop 28% |
| Avrupa Turu 4 · Madrid | 10 | 10% | 65-109 | 6.2 | kill 56%, drop 24% | clear 42%, drive 31% | smash 44%, drop 44% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 40-110 | 8.0 | kill 33%, drop 27% | clear 41%, drive 19% | smash 77%, clear 15% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 54-110 | 6.8 | kill 42%, drop 24% | clear 41%, drive 27% | drop 50%, smash 30% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 20% | 68-105 | 8.1 | kill 35%, drop 32% | clear 41%, drive 18% | smash 46%, drop 38% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 26-110 | 8.4 | kill 50%, drop 29% | clear 41%, drop 19% | smash 50%, drop 38% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 10% | 42-107 | 8.3 | drop 44%, kill 39% | clear 39%, drive 22% | smash 50%, drop 35% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 39-110 | 6.3 | kill 39%, drive 25% | drive 43%, clear 28% | drop 50%, smash 50% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 42-110 | 7.1 | kill 53%, drive 21% | clear 41%, drive 26% | smash 50%, drop 44% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 44-110 | 7.0 | kill 41%, drop 28% | clear 42%, drive 23% | smash 50%, drop 29% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 36-110 | 7.8 | drop 42%, kill 32% | clear 38%, smash 16% | drop 58%, smash 37% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 44-110 | 7.8 | kill 46%, drop 35% | clear 45%, drive 26% | smash 43%, drop 43% |
| Pasifik Turu 3 · Manila | 10 | 0% | 47-112 | 7.7 | kill 47%, drop 26% | clear 37%, drive 34% | smash 43%, drop 43% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 36-110 | 7.7 | kill 40%, drive 30% | clear 41%, drive 23% | smash 62%, drop 23% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 58-112 | 7.4 | kill 49%, drop 24% | clear 51%, drive 21% | smash 67%, drop 33% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 31-110 | 8.2 | kill 36%, drop 29% | clear 49%, drive 17% | smash 63%, drop 28% |
| Amerika Turu 1 · Toronto | 10 | 0% | 36-110 | 9.2 | kill 43%, drop 30% | clear 47%, drive 26% | smash 50%, clear 33% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 36-112 | 7.9 | kill 47%, drop 18% | clear 45%, smash 19% | smash 76%, drop 19% |
| Amerika Turu 3 · Lima | 10 | 0% | 29-110 | 8.7 | drop 54%, kill 32% | clear 36%, drive 24% | smash 57%, drop 29% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 36-110 | 8.8 | kill 36%, drop 32% | clear 48%, drive 14% | smash 55%, drop 27% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 54-110 | 7.4 | kill 50%, drop 24% | clear 46%, drive 31% | smash 47%, drop 33% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 54-110 | 7.9 | kill 38%, drive 30% | clear 43%, drive 31% | smash 59%, drop 29% |
| Büyük Kupa 1 · Dubai | 10 | 10% | 59-109 | 7.6 | kill 47%, drop 24% | clear 35%, drive 34% | drop 50%, smash 30% |
| Büyük Kupa 2 · İstanbul | 10 | 10% | 41-107 | 8.4 | kill 42%, drop 33% | clear 48%, drive 22% | smash 68%, drop 21% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 29-110 | 8.8 | drop 42%, kill 38% | clear 46%, drive 20% | smash 80%, drop 13% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 30-110 | 8.8 | kill 54%, drop 25% | clear 40%, smash 22% | smash 50%, clear 25% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 37-110 | 9.9 | kill 55%, drop 23% | clear 31%, drive 24% | smash 50%, clear 30% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 42-110 | 7.5 | kill 75%, drive 11% | clear 35%, drive 35% | drop 60%, smash 20% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 34-111 | 9.8 | kill 48%, drop 36% | clear 44%, drive 22% | smash 88%, clear 8% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 42-110 | 7.4 | kill 50%, drop 26% | drive 38%, clear 29% | drop 50%, smash 30% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 29-110 | 8.5 | kill 54%, drop 25% | clear 41%, drive 23% | smash 43%, clear 29% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 38-110 | 9.3 | kill 50%, drop 25% | clear 43%, drive 21% | smash 63%, drop 31% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 53-112 | 6.9 | kill 41%, drive 22% | clear 43%, drive 23% | smash 39%, drop 33% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 39-110 | 9.5 | kill 76%, drop 9% | clear 34%, drive 23% | smash 63%, drop 32% |

Oyuncunun vuruş dağılımı: clear 32%, lift 20%, drop 14%, smash 13%, drive 10%, push 6%, kill 5%.
Kazanılan sayının nedeni: YETİŞEMEDİ 40%, FİLE ÖNÜ SAYISI 38%, Rakip fileye taktı 10%, SMAÇ SAYISI 8%, SAYI! 2%. Kaybedilen: Dışarı 82%, Kaçtı 14%, Fileye takıldı 3%, Servis hatası 2%.

## Zor, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 10% | 84-110 | 4.8 | clear 41%, kill 24% | clear 49%, drive 26% | smash 50%, drop 44% |
| Yerel yol 2 · Okul turnuvası | 10 | 10% | 71-112 | 7.0 | drop 31%, kill 28% | clear 44%, drop 21% | smash 77%, drop 16% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 63-111 | 7.9 | drop 47%, kill 27% | clear 50%, drop 17% | drop 75%, smash 25% |
| Yerel yol 4 · Bölge finali | 10 | 40% | 88-96 | 5.5 | clear 32%, kill 27% | clear 39%, drive 27% | drop 50%, smash 29% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 49-110 | 7.9 | drop 44%, kill 20% | clear 52%, drive 16% | smash 65%, clear 20% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 43-110 | 7.9 | drop 41%, kill 24% | clear 49%, smash 16% | drop 38%, smash 38% |
| Asya Turu 1 · Jakarta | 10 | 0% | 52-110 | 8.2 | drop 33%, kill 31% | clear 47%, smash 15% | smash 79%, drop 21% |
| Asya Turu 2 · Bangkok | 10 | 10% | 75-103 | 6.5 | kill 35%, drop 19% | clear 36%, drive 21% | smash 61%, drop 28% |
| Asya Turu 3 · Seul | 10 | 0% | 38-110 | 9.0 | kill 37%, drop 34% | clear 44%, drop 20% | smash 86%, drop 14% |
| Asya Turu 4 · Tokyo | 10 | 0% | 50-110 | 8.0 | kill 30%, drop 24% | clear 40%, drive 20% | smash 55%, drop 40% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 10% | 51-108 | 7.9 | kill 40%, drop 24% | clear 40%, drive 23% | smash 46%, clear 31% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 10% | 56-108 | 7.0 | kill 43%, drop 25% | clear 61%, drop 12% | smash 63%, drop 13% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 59-113 | 6.8 | kill 33%, drop 31% | clear 38%, drive 24% | smash 57%, drop 43% |
| Avrupa Turu 2 · Paris | 10 | 0% | 49-110 | 7.2 | drop 33%, kill 33% | clear 45%, drive 26% | smash 33%, drop 33% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 49-110 | 8.1 | kill 38%, drop 30% | clear 48%, drive 24% | smash 56%, drop 31% |
| Avrupa Turu 4 · Madrid | 10 | 10% | 70-109 | 6.8 | kill 43%, drop 25% | clear 37%, drive 32% | drop 71%, smash 14% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 10% | 47-111 | 8.5 | kill 41%, drop 29% | clear 43%, drive 20% | smash 65%, drop 18% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 10% | 66-110 | 6.6 | kill 39%, drop 20% | clear 41%, drive 38% | smash 47%, drop 40% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 62-111 | 7.3 | drop 36%, kill 27% | clear 35%, drive 33% | smash 71%, drop 21% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 45-110 | 8.3 | kill 43%, drop 33% | clear 45%, drive 18% | clear 57%, smash 29% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 40-110 | 8.0 | kill 46%, drop 43% | clear 39%, drive 26% | smash 45%, drop 40% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 52-112 | 7.8 | kill 40%, drop 26% | clear 34%, drive 27% | drop 45%, smash 41% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 58-111 | 6.3 | kill 38%, drop 27% | clear 42%, drive 30% | smash 62%, drop 31% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 38-110 | 8.0 | kill 43%, drop 35% | clear 40%, drive 32% | smash 63%, drop 26% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 33-110 | 7.8 | drop 45%, kill 29% | clear 45%, drive 21% | smash 63%, drop 31% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 36-110 | 8.3 | drop 42%, drive 24% | clear 41%, drive 23% | clear 56%, smash 33% |
| Pasifik Turu 3 · Manila | 10 | 0% | 47-110 | 7.1 | kill 41%, drop 32% | clear 42%, drive 33% | smash 50%, drop 42% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 49-110 | 7.4 | kill 39%, drop 29% | clear 37%, drive 34% | smash 75%, drop 25% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 51-110 | 8.0 | kill 48%, drop 35% | clear 48%, drive 22% | smash 61%, clear 17% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 51-110 | 8.8 | drop 39%, kill 37% | clear 45%, drop 23% | smash 86%, clear 7% |
| Amerika Turu 1 · Toronto | 10 | 0% | 40-110 | 9.4 | drop 47%, kill 38% | clear 41%, smash 23% | drop 36%, smash 36% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 34-110 | 8.4 | kill 31%, drop 28% | clear 42%, drive 22% | smash 88%, drop 13% |
| Amerika Turu 3 · Lima | 10 | 0% | 43-110 | 7.9 | kill 46%, drop 31% | clear 49%, drive 23% | smash 75%, drop 25% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 36-110 | 8.2 | kill 41%, drop 32% | clear 44%, smash 17% | smash 57%, drop 36% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 57-110 | 6.9 | kill 50%, drop 19% | clear 40%, drive 32% | drop 46%, smash 38% |
| Amerika Turu 6 (final) · New York finali | 10 | 10% | 51-106 | 7.5 | kill 51%, drop 23% | clear 36%, drive 32% | smash 64%, drop 27% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 54-112 | 6.9 | kill 51%, drop 23% | drive 35%, clear 33% | smash 48%, drop 26% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 36-110 | 7.9 | kill 48%, drop 32% | clear 45%, drive 19% | smash 53%, drop 33% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 32-110 | 9.0 | kill 38%, drop 31% | clear 42%, drive 19% | smash 76%, drop 14% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 39-110 | 8.9 | drop 49%, kill 32% | clear 39%, drive 23% | smash 63%, drop 25% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 41-110 | 8.8 | kill 49%, drop 28% | clear 38%, drive 21% | smash 71%, drop 19% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 41-110 | 6.7 | kill 58%, drop 22% | drive 37%, clear 36% | drop 42%, clear 33% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 33-110 | 9.3 | kill 35%, drop 23% | clear 35%, drive 22% | smash 76%, drop 20% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 46-110 | 7.1 | drop 34%, kill 34% | drive 37%, clear 29% | smash 50%, drop 44% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 30-110 | 8.1 | drop 41%, kill 24% | clear 40%, drive 24% | smash 57%, drop 29% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 26-110 | 9.1 | kill 67%, drop 14% | clear 38%, drive 21% | drop 50%, smash 45% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 44-110 | 6.9 | kill 44%, drop 34% | clear 39%, drive 29% | drop 55%, smash 45% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 29-110 | 8.8 | kill 48%, drop 26% | clear 40%, drive 24% | smash 53%, drop 20% |

Oyuncunun vuruş dağılımı: clear 33%, lift 20%, drop 14%, smash 13%, drive 10%, push 5%, kill 4%.
Kazanılan sayının nedeni: YETİŞEMEDİ 48%, FİLE ÖNÜ SAYISI 34%, Rakip fileye taktı 8%, SMAÇ SAYISI 8%, SAYI! 1%. Kaybedilen: Dışarı 82%, Kaçtı 15%, Fileye takıldı 2%, Servis hatası 1%.

## Usta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 30% | 87-103 | 5.5 | clear 35%, drop 26% | clear 42%, drive 29% | smash 44%, drop 44% |
| Yerel yol 2 · Okul turnuvası | 10 | 10% | 64-113 | 7.0 | drop 34%, kill 21% | clear 49%, drop 19% | smash 72%, drop 20% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 37-110 | 8.2 | kill 41%, drop 35% | clear 57%, drive 18% | drop 50%, clear 25% |
| Yerel yol 4 · Bölge finali | 10 | 20% | 84-108 | 5.9 | drop 34%, kill 25% | clear 39%, drive 35% | smash 50%, drop 50% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 51-110 | 8.3 | drop 36%, kill 27% | clear 43%, smash 22% | smash 63%, drop 26% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 43-111 | 7.9 | kill 38%, drop 30% | clear 43%, drive 18% | smash 75%, clear 25% |
| Asya Turu 1 · Jakarta | 10 | 0% | 49-110 | 8.0 | drop 47%, kill 33% | clear 46%, drive 21% | smash 79%, clear 7% |
| Asya Turu 2 · Bangkok | 10 | 0% | 47-110 | 7.6 | kill 51%, drop 32% | clear 42%, drive 23% | smash 45%, drop 27% |
| Asya Turu 3 · Seul | 10 | 0% | 36-110 | 9.0 | drop 39%, kill 36% | clear 49%, drive 18% | smash 71%, drop 12% |
| Asya Turu 4 · Tokyo | 10 | 0% | 39-110 | 7.9 | kill 43%, drop 37% | clear 43%, drop 18% | smash 87%, drop 13% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 40-110 | 8.3 | drop 44%, kill 33% | clear 45%, drive 19% | drop 67%, clear 33% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 42-110 | 8.3 | kill 59%, drop 27% | clear 51%, drive 24% | smash 67%, drop 25% |
| Avrupa Turu 1 · Kopenhag | 10 | 10% | 59-107 | 7.4 | kill 36%, drop 34% | clear 35%, drive 28% | smash 60%, drop 40% |
| Avrupa Turu 2 · Paris | 10 | 0% | 42-110 | 8.0 | drop 32%, drive 24% | clear 37%, drive 27% | clear 50%, smash 50% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 55-110 | 8.2 | kill 38%, drop 34% | clear 46%, drive 21% | smash 62%, drop 33% |
| Avrupa Turu 4 · Madrid | 10 | 10% | 56-107 | 7.4 | kill 34%, drop 26% | clear 35%, drive 32% | clear 50%, smash 33% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 43-111 | 9.5 | kill 39%, drop 34% | clear 37%, drive 25% | smash 72%, drop 22% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 41-111 | 7.3 | kill 29%, drop 29% | clear 44%, drive 27% | drop 47%, smash 33% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 51-110 | 8.1 | drop 47%, kill 38% | clear 33%, drive 30% | smash 63%, drop 25% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 29-110 | 8.1 | kill 52%, drop 26% | clear 40%, smash 16% | smash 42%, clear 42% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 53-110 | 8.4 | kill 49%, drop 28% | clear 32%, drive 29% | smash 63%, clear 25% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 38-111 | 7.4 | kill 45%, drop 35% | clear 40%, drive 29% | smash 56%, drop 33% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 46-110 | 7.0 | kill 36%, drive 24% | clear 32%, drive 29% | smash 46%, drop 31% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 43-110 | 8.9 | kill 54%, drop 27% | clear 46%, drive 22% | smash 82%, clear 18% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 28-110 | 8.0 | drop 46%, kill 35% | clear 46%, drive 18% | drop 47%, smash 40% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 32-110 | 9.6 | drop 46%, kill 38% | clear 47%, drive 17% | clear 50%, drop 33% |
| Pasifik Turu 3 · Manila | 10 | 0% | 24-110 | 7.0 | drop 45%, kill 40% | clear 39%, drive 33% | smash 42%, drop 33% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 39-110 | 8.1 | kill 46%, drop 26% | clear 38%, drive 32% | drop 50%, smash 43% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 30-110 | 8.3 | kill 52%, drop 28% | clear 44%, drive 17% | smash 60%, drop 20% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 27-110 | 9.5 | kill 52%, drop 26% | clear 45%, drive 24% | smash 78%, clear 11% |
| Amerika Turu 1 · Toronto | 10 | 0% | 29-110 | 8.2 | drop 42%, kill 38% | clear 41%, drive 23% | drop 46%, smash 38% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 38-111 | 9.8 | kill 35%, drop 29% | clear 49%, smash 21% | smash 84%, clear 8% |
| Amerika Turu 3 · Lima | 10 | 0% | 23-110 | 8.5 | kill 44%, drop 33% | clear 45%, drive 23% | smash 78%, drop 11% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 45-110 | 8.1 | kill 48%, drop 20% | clear 38%, drive 22% | smash 52%, clear 33% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 35-110 | 6.9 | drop 38%, kill 25% | clear 42%, drive 38% | smash 83%, clear 17% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 42-110 | 8.4 | kill 47%, drop 24% | drive 41%, clear 34% | smash 50%, drop 40% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 31-111 | 7.9 | kill 41%, drive 24% | drive 42%, clear 35% | smash 63%, drop 21% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 42-110 | 8.8 | kill 39%, drop 29% | clear 33%, drive 28% | smash 80%, drop 10% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 27-110 | 10.1 | drop 38%, kill 38% | clear 36%, drive 25% | smash 77%, clear 15% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 19-110 | 8.9 | kill 57%, drop 29% | clear 49%, drive 17% | smash 50%, drop 33% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 30-110 | 9.0 | kill 59%, drop 22% | clear 42%, drive 22% | smash 60%, drop 30% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 35-110 | 8.1 | kill 52%, drive 24% | clear 41%, drive 25% | drop 50%, clear 29% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 23-110 | 9.1 | drop 36%, kill 27% | clear 32%, drop 22% | smash 80%, drop 15% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 27-110 | 7.2 | kill 54%, drop 33% | clear 34%, drive 33% | smash 62%, drop 38% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 15-110 | 9.3 | kill 42%, drop 42% | clear 50%, drive 18% | drop 60%, smash 40% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 28-110 | 9.7 | kill 48%, drop 22% | clear 41%, drive 21% | smash 75%, drop 19% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 43-110 | 8.2 | kill 65%, drop 20% | clear 39%, drive 27% | drop 65%, clear 18% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 41-110 | 8.2 | kill 68%, drop 19% | clear 35%, drive 29% | smash 58%, drop 37% |

Oyuncunun vuruş dağılımı: clear 32%, lift 21%, drop 15%, smash 13%, drive 10%, push 6%, kill 4%.
Kazanılan sayının nedeni: YETİŞEMEDİ 45%, FİLE ÖNÜ SAYISI 36%, Rakip fileye taktı 9%, SMAÇ SAYISI 8%, SAYI! 1%. Kaybedilen: Dışarı 84%, Kaçtı 13%, Fileye takıldı 2%, Servis hatası 1%.

## Bayraklar

- Kolay, elle koşu: oyuncunun ortalama galibiyeti 5%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, elle koşu: oyuncunun ortalama galibiyeti 4%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, elle koşu: oyuncunun ortalama galibiyeti 3%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, elle koşu: oyuncunun ortalama galibiyeti 2%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
