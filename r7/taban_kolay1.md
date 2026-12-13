# Birdie Smash ML-Agents raporu

- Oyuncu: sezgisel bot (eğitimsiz taban), model -
- Maç: 1920, sayı 30639; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 60% | 101-94 | 4.9 | clear 38%, kill 33% | clear 50%, drop 22% | drop 75%, clear 25% |
| Yerel yol 2 · Okul turnuvası | 10 | 10% | 75-106 | 7.6 | drop 38%, kill 26% | clear 44%, smash 17% | drop 50%, smash 40% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 81-115 | 7.5 | drop 45%, kill 31% | clear 47%, smash 16% | drop 80%, clear 20% |
| Yerel yol 4 · Bölge finali | 10 | 40% | 94-99 | 5.4 | clear 36%, kill 25% | clear 46%, drive 25% | drop 83%, clear 8% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 64-111 | 7.8 | kill 38%, drop 30% | clear 37%, drive 21% | drop 64%, smash 36% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 56-113 | 7.6 | drop 43%, kill 33% | clear 42%, smash 21% | drop 67%, clear 33% |
| Asya Turu 1 · Jakarta | 10 | 20% | 64-105 | 6.8 | kill 33%, drop 26% | clear 56%, drop 16% | drop 50%, clear 30% |
| Asya Turu 2 · Bangkok | 10 | 30% | 79-106 | 6.0 | kill 33%, drop 29% | clear 38%, drive 32% | drop 83%, smash 17% |
| Asya Turu 3 · Seul | 10 | 0% | 59-110 | 7.5 | kill 45%, drop 28% | clear 34%, smash 23% | drop 54%, smash 38% |
| Asya Turu 4 · Tokyo | 10 | 20% | 77-107 | 7.8 | kill 54%, drop 23% | clear 52%, smash 15% | drop 75%, smash 17% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 55-110 | 8.1 | kill 35%, smash 22% | clear 46%, smash 18% | drop 50%, smash 25% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 10% | 64-111 | 7.1 | kill 41%, drop 30% | clear 40%, drive 18% | smash 50%, drop 38% |
| Avrupa Turu 1 · Kopenhag | 10 | 20% | 76-107 | 7.5 | kill 36%, drop 28% | clear 49%, drive 17% | drop 76%, smash 18% |
| Avrupa Turu 2 · Paris | 10 | 10% | 49-107 | 8.4 | drop 49%, kill 29% | clear 42%, drive 19% | drop 94%, smash 6% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 61-114 | 7.7 | kill 64%, drop 29% | clear 42%, smash 23% | drop 69%, smash 31% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 55-110 | 7.2 | kill 38%, drop 28% | clear 35%, smash 21% | drop 92%, smash 8% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 52-110 | 8.4 | kill 47%, drop 27% | clear 48%, smash 14% | drop 83%, smash 17% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 57-111 | 6.7 | kill 44%, drop 32% | clear 34%, drive 22% | drop 90%, clear 10% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 30% | 87-107 | 7.5 | kill 44%, drop 27% | clear 36%, drive 25% | drop 73%, smash 27% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 43-110 | 7.9 | kill 41%, drop 37% | clear 48%, drive 23% | drop 100% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 56-110 | 8.0 | kill 55%, drop 18% | clear 39%, drive 22% | drop 85%, smash 8% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 52-110 | 7.9 | kill 40%, clear 22% | clear 40%, drive 27% | drop 92%, smash 8% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 58-110 | 7.4 | kill 52%, drop 23% | clear 40%, drive 22% | drop 83%, clear 11% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 37-110 | 8.1 | kill 56%, drop 22% | clear 39%, drive 26% | drop 67%, clear 25% |
| Pasifik Turu 1 · Sidney | 10 | 10% | 55-106 | 8.2 | kill 43%, drop 36% | clear 42%, drive 20% | drop 80%, smash 20% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 36-110 | 7.5 | drop 38%, kill 35% | clear 49%, drive 19% | drop 88%, smash 13% |
| Pasifik Turu 3 · Manila | 10 | 10% | 52-104 | 8.4 | kill 60%, drop 17% | clear 38%, drive 23% | drop 88%, clear 13% |
| Pasifik Turu 4 · Taipei | 10 | 10% | 64-113 | 7.1 | kill 46%, drop 19% | drive 31%, clear 29% | drop 77%, clear 15% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 56-112 | 7.6 | kill 53%, drop 29% | clear 47%, drop 16% | drop 43%, smash 29% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 52-110 | 9.2 | kill 47%, drop 27% | clear 41%, drive 17% | drop 65%, smash 35% |
| Amerika Turu 1 · Toronto | 10 | 0% | 34-110 | 8.3 | kill 59%, smash 19% | clear 34%, smash 20% | drop 73%, clear 18% |
| Amerika Turu 2 · Meksiko | 10 | 10% | 52-110 | 8.4 | kill 42%, drop 29% | clear 53%, smash 15% | drop 65%, smash 35% |
| Amerika Turu 3 · Lima | 10 | 0% | 39-110 | 8.3 | kill 46%, drop 38% | clear 54%, drive 17% | drop 75%, smash 25% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 51-110 | 8.4 | kill 51%, drop 29% | clear 40%, smash 17% | drop 71%, smash 29% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 61-114 | 7.4 | kill 46%, drop 27% | clear 40%, drive 23% | drop 71%, smash 18% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 57-111 | 7.5 | kill 57%, drop 18% | drive 41%, clear 25% | drop 67%, smash 33% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 43-110 | 7.4 | kill 53%, drop 21% | clear 31%, drive 28% | drop 92%, smash 8% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 48-111 | 9.1 | kill 66%, drop 26% | clear 39%, drive 19% | drop 50%, smash 50% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 49-110 | 8.5 | kill 57%, drop 25% | clear 46%, smash 20% | drop 69%, smash 31% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 33-110 | 9.4 | drop 46%, kill 29% | clear 42%, drive 21% | drop 78%, smash 11% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 44-110 | 9.1 | kill 60%, drop 25% | clear 37%, drive 23% | drop 69%, smash 25% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 51-110 | 8.2 | kill 62%, drop 18% | clear 44%, drive 22% | drop 75%, clear 25% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 52-110 | 10.6 | kill 46%, drop 39% | clear 43%, smash 21% | drop 78%, smash 22% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 10% | 54-106 | 6.8 | kill 50%, drop 19% | clear 37%, drive 28% | drop 86%, smash 7% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 40-110 | 8.1 | kill 47%, drop 26% | clear 40%, drive 19% | drop 70%, smash 20% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 38-110 | 8.0 | kill 53%, drop 22% | clear 46%, drop 18% | drop 77%, smash 23% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 43-110 | 7.5 | kill 61%, smash 18% | clear 36%, drive 24% | drop 58%, smash 21% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 10% | 45-108 | 8.7 | kill 56%, drop 23% | clear 47%, drive 19% | drop 83%, smash 17% |

Oyuncunun vuruş dağılımı: clear 31%, lift 23%, smash 14%, drop 14%, drive 8%, kill 6%, push 5%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 41%, YETİŞEMEDİ 41%, SMAÇ SAYISI 8%, Rakip fileye taktı 7%, SAYI! 2%. Kaybedilen: Dışarı 83%, Kaçtı 12%, Fileye takıldı 4%, Servis hatası 2%.

## Orta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 30% | 94-105 | 5.4 | kill 34%, clear 30% | clear 33%, drive 25% | drop 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 40% | 80-95 | 8.7 | drop 39%, kill 36% | clear 45%, drop 21% | smash 50%, drop 33% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 50-110 | 7.9 | kill 48%, drop 40% | clear 45%, smash 18% | drop 75%, smash 25% |
| Yerel yol 4 · Bölge finali | 10 | 30% | 81-102 | 6.7 | kill 39%, clear 25% | clear 47%, drop 17% | drop 100% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 61-110 | 8.4 | kill 50%, drop 31% | clear 45%, drop 18% | smash 50%, drop 50% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 40-110 | 8.2 | kill 45%, drop 29% | clear 41%, smash 20% | smash 67%, drop 33% |
| Asya Turu 1 · Jakarta | 10 | 10% | 66-108 | 7.3 | kill 47%, drop 31% | clear 39%, drive 23% | smash 70%, drop 30% |
| Asya Turu 2 · Bangkok | 10 | 0% | 54-114 | 6.8 | kill 58%, drop 15% | clear 37%, drive 24% | drop 86%, clear 14% |
| Asya Turu 3 · Seul | 10 | 0% | 57-112 | 8.4 | kill 55%, drop 29% | clear 36%, drive 17% | smash 50%, drop 43% |
| Asya Turu 4 · Tokyo | 10 | 0% | 39-110 | 8.8 | kill 44%, drop 36% | clear 38%, drop 23% | drop 100% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 38-110 | 8.2 | kill 36%, drive 27% | clear 50%, smash 20% | drop 60%, clear 20% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 10% | 57-103 | 9.0 | kill 53%, drop 33% | clear 43%, drop 18% | smash 50%, clear 17% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 67-114 | 7.9 | kill 41%, drop 28% | clear 31%, drive 29% | drop 91%, smash 9% |
| Avrupa Turu 2 · Paris | 10 | 0% | 34-110 | 9.0 | drop 35%, kill 23% | clear 53%, drive 16% | drop 90%, smash 10% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 41-111 | 8.7 | kill 53%, drop 26% | clear 36%, drive 24% | drop 76%, smash 24% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 51-110 | 8.4 | kill 36%, drop 36% | clear 50%, drive 26% | drop 64%, smash 21% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 46-110 | 9.8 | kill 71%, drop 12% | clear 41%, smash 22% | drop 47%, smash 47% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 44-110 | 7.5 | kill 60%, drop 14% | clear 38%, drive 23% | drop 87%, smash 13% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 10% | 64-108 | 7.7 | kill 53%, drive 16% | clear 41%, drive 26% | drop 71%, smash 29% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 43-110 | 8.3 | kill 44%, drop 36% | clear 43%, smash 23% | drop 75%, clear 17% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 10% | 46-106 | 8.1 | kill 64%, drop 17% | clear 42%, drive 19% | drop 60%, smash 33% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 42-110 | 7.3 | kill 53%, drop 21% | clear 36%, drive 31% | drop 63%, smash 25% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 50-111 | 7.5 | kill 41%, drop 24% | clear 37%, drive 27% | drop 76%, clear 19% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 49-110 | 9.2 | kill 70%, drop 11% | clear 45%, drive 23% | drop 70%, smash 30% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 50-111 | 9.2 | kill 57%, drop 26% | clear 46%, drive 19% | drop 60%, smash 33% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 30-110 | 8.5 | kill 55%, drop 31% | clear 41%, smash 19% | drop 100% |
| Pasifik Turu 3 · Manila | 10 | 0% | 46-110 | 10.1 | kill 64%, drop 17% | clear 34%, drive 31% | drop 94%, smash 6% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 39-110 | 8.0 | kill 64%, drop 27% | clear 30%, drive 27% | drop 92%, smash 8% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 40-110 | 8.1 | kill 58%, drop 19% | clear 43%, drive 31% | drop 53%, clear 29% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 46-110 | 9.0 | kill 63%, drop 28% | clear 42%, drive 16% | drop 57%, smash 43% |
| Amerika Turu 1 · Toronto | 10 | 0% | 34-110 | 9.0 | kill 53%, drop 17% | clear 50%, drop 13% | drop 100% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 40-110 | 9.2 | kill 57%, drop 20% | clear 51%, smash 19% | drop 65%, smash 35% |
| Amerika Turu 3 · Lima | 10 | 0% | 37-110 | 8.7 | kill 65%, drop 24% | drive 31%, clear 26% | drop 64%, smash 29% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 29-110 | 9.0 | kill 75%, drop 11% | clear 38%, drive 20% | drop 67%, smash 27% |
| Amerika Turu 5 · New York yarı finali | 10 | 10% | 54-106 | 8.6 | kill 57%, drive 17% | clear 34%, drive 26% | drop 61%, clear 22% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 50-110 | 7.8 | kill 54%, drop 17% | clear 36%, drive 27% | drop 67%, smash 33% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 54-110 | 7.7 | kill 60%, drive 21% | clear 42%, drive 17% | drop 47%, smash 47% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 49-112 | 9.3 | kill 49%, drop 27% | clear 49%, drive 17% | drop 78%, smash 11% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 36-110 | 9.3 | kill 59%, drop 29% | clear 51%, drive 15% | drop 67%, smash 27% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 23-110 | 8.5 | kill 39%, drop 22% | clear 42%, smash 18% | drop 90%, smash 10% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 32-110 | 8.5 | kill 53%, drive 22% | clear 40%, drop 20% | drop 75%, smash 17% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 34-110 | 8.3 | kill 70%, drive 17% | clear 47%, drive 23% | drop 73%, clear 23% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 32-110 | 10.8 | kill 68%, drop 13% | clear 33%, drop 28% | smash 52%, drop 43% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 49-110 | 6.8 | kill 72%, drop 14% | clear 36%, drive 28% | drop 62%, smash 31% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 35-110 | 8.0 | kill 65%, drop 13% | clear 48%, smash 17% | drop 75%, smash 25% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 10% | 44-109 | 9.4 | kill 69%, drop 14% | clear 40%, drive 20% | drop 59%, smash 35% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 42-110 | 8.0 | kill 54%, drive 20% | clear 37%, drive 20% | drop 78%, clear 17% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 37-110 | 8.7 | kill 53%, drop 29% | clear 40%, drive 27% | drop 67%, smash 17% |

Oyuncunun vuruş dağılımı: clear 31%, lift 23%, drop 14%, smash 13%, drive 8%, kill 6%, push 5%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 47%, YETİŞEMEDİ 35%, Rakip fileye taktı 9%, SMAÇ SAYISI 5%, SAYI! 2%. Kaybedilen: Dışarı 85%, Kaçtı 11%, Fileye takıldı 3%, Servis hatası 1%.

## Zor, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 70% | 106-86 | 5.0 | clear 42%, kill 23% | clear 34%, drive 28% | smash 100% |
| Yerel yol 2 · Okul turnuvası | 10 | 20% | 89-107 | 8.2 | drop 34%, kill 33% | clear 41%, drive 24% | smash 60%, drop 40% |
| Yerel yol 3 · İl şampiyonası | 10 | 30% | 75-100 | 7.5 | drop 37%, kill 35% | clear 45%, drive 19% | drop 100% |
| Yerel yol 4 · Bölge finali | 10 | 50% | 96-100 | 5.7 | clear 39%, kill 23% | clear 39%, drive 22% | smash 50%, clear 33% |
| Yerel yol 5 · Ulusal lig | 10 | 10% | 56-109 | 7.3 | drop 39%, kill 35% | clear 43%, smash 22% | smash 58%, drop 33% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 48-111 | 9.2 | drop 48%, kill 35% | clear 40%, drop 20% | smash 50%, drop 50% |
| Asya Turu 1 · Jakarta | 10 | 10% | 82-108 | 8.7 | kill 42%, drop 27% | clear 40%, drive 19% | smash 83%, drop 17% |
| Asya Turu 2 · Bangkok | 10 | 40% | 84-99 | 7.1 | kill 50%, drop 16% | drive 35%, clear 33% | drop 80%, smash 20% |
| Asya Turu 3 · Seul | 10 | 0% | 50-110 | 8.8 | kill 44%, drop 25% | clear 48%, drive 15% | smash 38%, clear 25% |
| Asya Turu 4 · Tokyo | 10 | 20% | 69-104 | 8.7 | kill 35%, drop 29% | clear 40%, drive 19% | drop 60%, smash 40% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 20% | 61-109 | 7.3 | kill 39%, drop 37% | clear 39%, drive 21% | - |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 51-110 | 8.8 | kill 52%, drop 28% | clear 41%, smash 23% | smash 50%, drop 38% |
| Avrupa Turu 1 · Kopenhag | 10 | 20% | 66-107 | 7.3 | kill 38%, drop 31% | clear 43%, drive 22% | drop 76%, smash 18% |
| Avrupa Turu 2 · Paris | 10 | 0% | 51-110 | 8.1 | kill 49%, drop 30% | clear 46%, drive 17% | drop 100% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 59-111 | 7.9 | kill 35%, drop 33% | clear 41%, drop 25% | drop 63%, smash 31% |
| Avrupa Turu 4 · Madrid | 10 | 10% | 69-108 | 7.8 | kill 51%, drop 26% | clear 33%, drive 26% | drop 82%, smash 12% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 48-112 | 8.6 | kill 51%, drop 29% | clear 50%, smash 19% | smash 50%, drop 50% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 49-110 | 7.4 | kill 42%, drop 29% | clear 43%, drive 20% | drop 75%, clear 19% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 20% | 76-107 | 7.8 | kill 33%, drop 26% | clear 45%, drive 24% | drop 73%, smash 27% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 39-110 | 8.3 | drop 36%, kill 33% | clear 41%, smash 22% | drop 100% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 52-111 | 7.8 | kill 52%, drop 28% | clear 41%, drive 21% | drop 75%, drive 13% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 52-110 | 7.5 | kill 43%, drop 23% | clear 33%, drive 28% | drop 72%, smash 22% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 58-111 | 7.3 | kill 41%, drop 22% | clear 31%, drop 25% | drop 82%, smash 14% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 47-112 | 7.5 | kill 43%, drop 25% | clear 39%, drive 28% | drop 75%, smash 25% |
| Pasifik Turu 1 · Sidney | 10 | 20% | 64-99 | 8.6 | kill 52%, drop 25% | clear 39%, smash 17% | drop 50%, smash 42% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 47-111 | 9.3 | kill 46%, drop 30% | clear 48%, drive 18% | drop 71%, clear 29% |
| Pasifik Turu 3 · Manila | 10 | 0% | 52-110 | 8.8 | kill 47%, drop 28% | clear 39%, smash 20% | drop 93%, clear 7% |
| Pasifik Turu 4 · Taipei | 10 | 10% | 62-108 | 7.2 | drop 43%, kill 36% | clear 39%, drive 30% | drop 75%, clear 13% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 42-110 | 8.6 | kill 44%, drop 38% | clear 41%, drive 20% | drop 83%, smash 17% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 45-110 | 9.2 | kill 42%, drop 40% | clear 46%, drop 16% | drop 72%, smash 28% |
| Amerika Turu 1 · Toronto | 10 | 0% | 45-112 | 8.5 | drop 43%, kill 37% | clear 42%, smash 18% | drop 77%, smash 23% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 59-110 | 9.9 | kill 39%, drop 35% | clear 47%, drive 22% | drop 62%, smash 38% |
| Amerika Turu 3 · Lima | 10 | 0% | 57-110 | 9.1 | kill 60%, drop 22% | clear 37%, drive 23% | drop 88%, smash 13% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 45-111 | 8.2 | kill 50%, drop 32% | clear 43%, drive 18% | drop 63%, smash 32% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 39-110 | 7.8 | kill 53%, drop 21% | clear 38%, drive 21% | drop 88%, clear 13% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 51-110 | 8.0 | kill 42%, drop 25% | drive 37%, clear 29% | drop 75%, smash 25% |
| Büyük Kupa 1 · Dubai | 10 | 10% | 63-109 | 7.6 | kill 46%, drop 25% | drive 40%, clear 27% | drop 67%, smash 17% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 37-111 | 8.6 | kill 44%, drop 32% | clear 41%, smash 19% | drop 86%, smash 14% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 40-110 | 10.3 | kill 50%, drop 41% | clear 48%, drop 17% | drop 50%, smash 44% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 40-110 | 8.6 | drop 45%, kill 39% | clear 42%, drive 21% | clear 29%, drop 29% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 51-110 | 9.4 | kill 55%, drop 23% | clear 44%, drive 17% | drop 59%, smash 35% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 48-110 | 7.9 | kill 54%, drop 18% | clear 39%, drive 22% | drop 80%, clear 13% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 36-110 | 9.9 | kill 44%, drop 29% | clear 48%, smash 21% | drop 79%, smash 21% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 10% | 55-108 | 7.1 | kill 62%, drop 26% | clear 34%, drive 27% | drop 60%, smash 40% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 35-110 | 8.5 | kill 48%, drop 27% | clear 52%, drive 21% | drop 75%, smash 17% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 38-110 | 9.9 | kill 65%, drop 26% | clear 35%, drive 22% | drop 69%, smash 31% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 42-110 | 6.8 | kill 41%, drop 28% | clear 41%, drive 30% | drop 76%, smash 12% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 38-110 | 9.1 | kill 59%, drop 19% | clear 33%, drive 24% | drop 56%, smash 31% |

Oyuncunun vuruş dağılımı: clear 31%, lift 23%, drop 14%, smash 14%, drive 8%, kill 5%, push 5%.
Kazanılan sayının nedeni: YETİŞEMEDİ 44%, FİLE ÖNÜ SAYISI 39%, Rakip fileye taktı 9%, SMAÇ SAYISI 7%, SAYI! 1%. Kaybedilen: Dışarı 86%, Kaçtı 10%, Fileye takıldı 2%, Servis hatası 2%.

## Usta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 40% | 91-92 | 5.7 | kill 32%, clear 31% | clear 44%, drive 29% | smash 67%, drop 33% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 61-111 | 8.9 | kill 38%, drop 37% | clear 44%, smash 19% | smash 67%, drop 33% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 44-110 | 7.4 | kill 50%, drop 26% | clear 39%, drive 19% | smash 50%, drop 50% |
| Yerel yol 4 · Bölge finali | 10 | 30% | 89-101 | 5.9 | kill 31%, drop 30% | clear 39%, drive 19% | drop 40%, smash 40% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 59-110 | 9.6 | kill 51%, drop 20% | clear 53%, drive 14% | smash 75%, drop 25% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 48-112 | 7.8 | kill 48%, drop 31% | clear 39%, smash 22% | clear 67%, smash 33% |
| Asya Turu 1 · Jakarta | 10 | 10% | 56-105 | 8.7 | drop 37%, kill 33% | clear 46%, drop 14% | smash 50%, clear 33% |
| Asya Turu 2 · Bangkok | 10 | 0% | 59-110 | 7.3 | kill 57%, drop 23% | clear 33%, drive 32% | smash 100% |
| Asya Turu 3 · Seul | 10 | 10% | 49-109 | 10.1 | kill 52%, drop 25% | clear 34%, smash 20% | smash 71%, drop 29% |
| Asya Turu 4 · Tokyo | 10 | 0% | 25-110 | 8.8 | kill 62%, drop 29% | clear 44%, drive 25% | smash 67%, drop 33% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 37-111 | 8.4 | kill 60%, drop 27% | clear 48%, drive 18% | drop 67%, clear 33% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 41-110 | 7.9 | kill 55%, drop 24% | clear 37%, smash 22% | smash 50%, drop 33% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 50-111 | 8.1 | kill 51%, drop 20% | clear 42%, drive 21% | drop 86%, smash 7% |
| Avrupa Turu 2 · Paris | 10 | 0% | 40-110 | 8.0 | kill 52%, drop 23% | clear 43%, smash 20% | drop 100% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 43-112 | 9.6 | kill 53%, drop 29% | clear 44%, drive 22% | drop 82%, smash 18% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 48-111 | 8.1 | kill 60%, drop 21% | clear 35%, drive 27% | drop 72%, smash 22% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 33-110 | 9.9 | kill 66%, drop 14% | clear 43%, smash 17% | drop 75%, smash 25% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 57-110 | 9.0 | kill 55%, drop 20% | clear 46%, drive 19% | drop 71%, clear 14% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 54-110 | 7.9 | kill 52%, drop 23% | clear 38%, drive 25% | smash 55%, drop 45% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 29-110 | 9.3 | kill 63%, drop 22% | clear 50%, smash 17% | drop 67%, smash 22% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 46-111 | 9.4 | kill 66%, drop 12% | clear 38%, drive 19% | drop 73%, clear 18% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 10% | 50-107 | 8.1 | kill 46%, drop 31% | drive 35%, clear 31% | drop 78%, smash 17% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 49-110 | 9.5 | kill 63%, drive 18% | clear 40%, drive 29% | drop 60%, clear 40% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 38-110 | 8.4 | kill 62%, drop 18% | clear 42%, drive 20% | drop 73%, smash 13% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 46-110 | 10.0 | kill 55%, drop 30% | clear 40%, smash 18% | drop 58%, smash 42% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 33-110 | 8.8 | kill 48%, drop 29% | clear 39%, drive 22% | drop 78%, smash 22% |
| Pasifik Turu 3 · Manila | 10 | 0% | 38-110 | 9.9 | kill 57%, drop 20% | clear 39%, drive 19% | drop 94%, smash 6% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 40-110 | 8.0 | kill 66%, drop 19% | clear 41%, drive 34% | drop 71%, smash 29% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 40-110 | 8.4 | kill 53%, drop 38% | clear 45%, drive 21% | drop 43%, smash 29% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 10% | 59-103 | 10.0 | kill 57%, drop 20% | clear 37%, smash 19% | smash 53%, drop 47% |
| Amerika Turu 1 · Toronto | 10 | 0% | 28-110 | 8.8 | kill 58%, drop 27% | clear 46%, smash 29% | drop 71%, smash 18% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 38-110 | 9.9 | kill 34%, drop 22% | clear 45%, drive 19% | drop 59%, smash 41% |
| Amerika Turu 3 · Lima | 10 | 0% | 25-110 | 10.0 | kill 67%, drop 14% | clear 34%, drive 27% | drop 100% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 46-110 | 9.8 | kill 54%, drop 24% | clear 41%, drive 23% | drop 72%, smash 17% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 41-110 | 8.2 | kill 46%, drop 34% | clear 40%, drop 21% | drop 71%, smash 17% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 33-110 | 7.3 | kill 65%, drive 19% | drive 34%, clear 26% | drop 89%, clear 11% |
| Büyük Kupa 1 · Dubai | 10 | 10% | 63-107 | 7.1 | kill 72%, drop 13% | drive 37%, clear 29% | drop 79%, smash 21% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 42-111 | 9.6 | kill 57%, drop 24% | clear 39%, drive 27% | drop 80%, smash 20% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 47-110 | 10.9 | kill 58%, drop 35% | clear 35%, smash 19% | drop 58%, smash 33% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 26-110 | 9.7 | kill 83%, drop 8% | clear 48%, drive 20% | drop 77%, smash 15% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 27-110 | 8.6 | kill 60%, drop 28% | clear 45%, drive 18% | drop 100% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 34-110 | 8.9 | kill 75%, drive 11% | clear 41%, drive 20% | drop 60%, clear 27% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 35-110 | 12.0 | kill 66%, drive 21% | clear 36%, drive 21% | drop 83%, smash 17% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 31-110 | 7.5 | kill 60%, drop 28% | clear 32%, drive 26% | drop 89%, clear 11% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 23-110 | 9.2 | kill 61%, drop 28% | clear 45%, drive 19% | drop 80%, clear 20% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 27-110 | 9.0 | kill 62%, drop 19% | clear 35%, drop 22% | smash 57%, drop 43% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 10% | 43-106 | 9.4 | kill 73%, drop 14% | clear 40%, drive 23% | drop 58%, clear 25% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 31-110 | 9.6 | kill 69%, drop 19% | clear 33%, drive 24% | drop 50%, smash 25% |

Oyuncunun vuruş dağılımı: clear 30%, lift 24%, drop 14%, smash 14%, drive 8%, kill 5%, push 5%.
Kazanılan sayının nedeni: FİLE ÖNÜ SAYISI 48%, YETİŞEMEDİ 35%, Rakip fileye taktı 12%, SMAÇ SAYISI 4%, SAYI! 1%. Kaybedilen: Dışarı 88%, Kaçtı 10%, Fileye takıldı 1%, Servis hatası 1%.

## Bayraklar

- Kolay, otomatik koşu: oyuncunun ortalama galibiyeti 6%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, otomatik koşu: oyuncunun ortalama galibiyeti 3%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, otomatik koşu: oyuncunun ortalama galibiyeti 8%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, otomatik koşu: oyuncunun ortalama galibiyeti 3%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
