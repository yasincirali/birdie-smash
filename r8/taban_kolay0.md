# Birdie Smash ML-Agents raporu

- İnsan sınırları: açık (≈200 ms tepki, kaydırma ve isabet saçılımı)
- Oyuncu: sezgisel bot (eğitimsiz taban), model -
- Maç: 1920, sayı 24676; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 10% | 71-112 | 4.2 | clear 43%, drive 16% | clear 39%, drive 24% | drop 58%, smash 33% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 46-110 | 5.0 | drop 55%, drive 13% | clear 45%, drop 23% | smash 61%, drop 34% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 35-110 | 5.8 | drop 42%, drive 13% | clear 44%, drop 20% | smash 43%, drop 39% |
| Yerel yol 4 · Bölge finali | 10 | 0% | 53-110 | 4.4 | clear 49%, drop 20% | clear 45%, drive 18% | drop 46%, smash 46% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 39-110 | 5.0 | drop 55%, drive 13% | clear 48%, drop 27% | smash 66%, drop 27% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 27-110 | 5.6 | drop 61%, jump 13% | clear 47%, drop 13% | smash 49%, drop 40% |
| Asya Turu 1 · Jakarta | 10 | 0% | 27-110 | 5.1 | drop 39%, jump 13% | clear 46%, drive 25% | smash 64%, drop 32% |
| Asya Turu 2 · Bangkok | 10 | 0% | 43-110 | 5.2 | clear 33%, drop 30% | clear 31%, drive 22% | drop 53%, smash 44% |
| Asya Turu 3 · Seul | 10 | 0% | 33-110 | 5.7 | drop 60%, drive 12% | clear 46%, drive 18% | smash 83%, drop 13% |
| Asya Turu 4 · Tokyo | 10 | 0% | 25-110 | 5.7 | drop 53%, push 21% | clear 41%, drive 18% | smash 69%, drop 19% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 27-110 | 6.1 | drop 50%, jump 13% | clear 52%, drop 17% | drop 58%, smash 27% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 33-110 | 6.1 | drop 55%, jump 15% | clear 47%, drop 17% | smash 48%, drop 36% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 41-110 | 5.2 | drop 55%, jump 13% | clear 42%, drive 27% | drop 67%, smash 31% |
| Avrupa Turu 2 · Paris | 10 | 0% | 24-110 | 6.5 | drop 48%, drive 29% | clear 43%, drop 24% | drop 64%, smash 36% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 30-110 | 5.0 | drop 21%, kill 21% | clear 46%, drop 23% | smash 55%, drop 36% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 30-110 | 5.7 | drop 40%, drive 36% | clear 43%, drive 27% | drop 65%, smash 23% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 28-110 | 5.7 | drop 25%, drive 25% | clear 43%, drop 18% | smash 67%, drop 26% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 24-110 | 5.6 | drop 45%, kill 15% | clear 43%, drive 20% | drop 50%, smash 32% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 23-110 | 4.9 | drop 42%, drive 16% | clear 33%, drop 28% | drop 51%, smash 43% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 23-110 | 6.6 | drop 76%, drive 14% | clear 41%, drive 19% | smash 44%, drop 40% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 34-110 | 6.2 | drop 38%, drive 25% | clear 43%, drive 19% | smash 59%, drop 27% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 27-110 | 6.4 | drop 37%, drive 21% | clear 37%, drive 25% | smash 50%, drop 43% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 30-110 | 5.8 | drop 37%, jump 21% | clear 32%, drive 22% | drop 41%, smash 34% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 10-110 | 6.0 | drop 30%, drive 20% | clear 41%, drop 24% | smash 46%, drop 43% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 21-110 | 5.5 | drop 55%, drive 18% | clear 54%, drop 24% | smash 53%, drop 45% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 32-110 | 6.3 | drop 55%, drive 17% | clear 46%, jump 15% | drop 50%, smash 40% |
| Pasifik Turu 3 · Manila | 10 | 0% | 12-110 | 5.7 | drive 33%, jump 33% | clear 45%, drive 30% | drop 61%, smash 33% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 25-110 | 5.3 | drop 35%, drive 24% | clear 41%, push 17% | drop 56%, smash 33% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 20-110 | 6.0 | drop 42%, kill 25% | clear 36%, drop 18% | smash 54%, drop 35% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 31-110 | 5.7 | drive 37%, drop 37% | clear 51%, drive 19% | smash 72%, drop 23% |
| Amerika Turu 1 · Toronto | 10 | 0% | 27-110 | 6.4 | drop 55%, drive 18% | clear 45%, drop 19% | drop 51%, smash 35% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 20-110 | 5.5 | drop 46%, jump 15% | clear 43%, drive 18% | smash 68%, drop 26% |
| Amerika Turu 3 · Lima | 10 | 0% | 17-110 | 5.5 | drop 46%, drive 38% | clear 52%, drop 20% | smash 59%, drop 39% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 17-110 | 5.2 | drive 50%, kill 25% | clear 35%, drop 20% | smash 57%, drop 29% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 21-110 | 6.2 | drop 53%, drive 20% | clear 49%, drive 16% | drop 47%, smash 37% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 12-110 | 5.8 | drive 25%, kill 13% | clear 43%, drive 22% | drop 51%, smash 44% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 17-110 | 5.3 | drive 42%, clear 33% | clear 28%, drive 26% | smash 50%, drop 47% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 24-110 | 6.2 | drive 44%, drop 38% | clear 35%, drive 26% | smash 60%, drop 32% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 22-110 | 6.4 | drop 54%, kill 15% | clear 41%, drop 16% | smash 71%, drop 20% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 20-110 | 6.8 | drop 53%, drive 26% | clear 38%, drive 23% | smash 39%, drop 32% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 19-110 | 5.5 | drive 29%, jump 21% | clear 33%, drop 28% | smash 57%, drop 25% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 18-110 | 6.0 | drop 40%, jump 20% | clear 33%, drive 28% | drop 56%, smash 29% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 20-110 | 5.7 | drop 83%, kill 8% | clear 40%, drop 26% | smash 67%, drop 25% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 11-110 | 5.5 | drive 29%, clear 29% | clear 46%, drive 26% | drop 55%, smash 40% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 15-110 | 7.0 | drop 36%, drive 27% | clear 45%, drive 15% | drop 53%, smash 37% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 21-110 | 6.0 | drive 36%, drop 27% | clear 43%, drop 21% | smash 49%, drop 33% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 23-110 | 6.5 | drop 31%, drive 23% | clear 49%, drop 19% | drop 47%, smash 29% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 16-110 | 5.1 | drop 40%, drive 40% | clear 47%, drive 27% | smash 50%, drop 38% |

Oyuncunun vuruş dağılımı: clear 34%, drop 18%, drive 15%, push 12%, lift 10%, jump 5%, smash 4%, kill 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 56%, Dışarı! Bıraktın, sayı senin 15%, Rakip fileye taktı 10%, SIÇRAYARAK SMAÇ SAYISI 7%, FİLE ÖNÜ SAYISI 7%. Kaybedilen: Dışarı 52%, Kaçtı 40%, Fileye takıldı 7%, Servis hatası 1%.

## Orta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 0% | 42-110 | 4.4 | clear 43%, drop 17% | clear 44%, drive 28% | drop 50%, smash 33% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 35-110 | 4.4 | drop 42%, jump 16% | clear 50%, drop 21% | smash 62%, drop 29% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 22-110 | 7.2 | drop 47%, drive 32% | clear 48%, drive 18% | smash 55%, drop 36% |
| Yerel yol 4 · Bölge finali | 10 | 0% | 30-110 | 4.9 | clear 33%, drop 19% | clear 42%, drive 22% | drop 49%, smash 42% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 27-110 | 5.3 | drop 84%, smash 11% | clear 48%, drive 18% | smash 71%, drop 21% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 28-110 | 6.6 | drop 35%, drive 30% | clear 47%, drop 21% | drop 54%, smash 29% |
| Asya Turu 1 · Jakarta | 10 | 0% | 22-110 | 5.9 | drop 43%, drive 21% | clear 36%, drop 20% | smash 63%, drop 26% |
| Asya Turu 2 · Bangkok | 10 | 0% | 23-110 | 5.5 | kill 18%, drive 18% | clear 49%, drive 21% | smash 49%, drop 43% |
| Asya Turu 3 · Seul | 10 | 0% | 24-110 | 5.5 | drop 43%, drive 21% | clear 51%, drop 17% | smash 68%, drop 25% |
| Asya Turu 4 · Tokyo | 10 | 0% | 26-110 | 5.9 | drop 50%, drive 23% | clear 39%, drive 18% | smash 65%, drop 31% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 18-110 | 6.0 | drop 56%, drive 19% | clear 49%, drop 19% | drop 45%, smash 42% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 14-110 | 6.1 | push 29%, kill 29% | clear 47%, drive 26% | drop 46%, smash 35% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 20-110 | 5.1 | drop 41%, drive 24% | clear 39%, drive 25% | drop 66%, smash 31% |
| Avrupa Turu 2 · Paris | 10 | 0% | 21-110 | 6.7 | drop 29%, drive 29% | clear 39%, drive 20% | drop 59%, smash 26% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 11-110 | 5.7 | drive 44%, drop 33% | clear 47%, drive 19% | smash 61%, drop 28% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 20-110 | 5.8 | drop 41%, drive 18% | drive 36%, clear 30% | drop 53%, smash 40% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 19-110 | 6.4 | drop 31%, drive 23% | clear 41%, drop 18% | smash 64%, drop 30% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 14-110 | 5.7 | drive 27%, jump 27% | clear 39%, drive 18% | drop 62%, smash 21% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 19-110 | 6.2 | drop 31%, drive 31% | clear 38%, drop 35% | smash 55%, drop 34% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 15-110 | 7.4 | drop 50%, drive 25% | clear 51%, drop 21% | drop 46%, smash 41% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 20-110 | 6.1 | drive 36%, drop 27% | clear 49%, drop 25% | smash 49%, drop 37% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 10-110 | 5.8 | drive 80%, drop 20% | clear 42%, drop 23% | drop 50%, smash 41% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 25-110 | 6.2 | drop 40%, jump 20% | clear 44%, drive 21% | drop 70%, smash 18% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 17-110 | 5.8 | drop 36%, drive 27% | clear 44%, drive 21% | smash 49%, drop 38% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 20-110 | 5.7 | jump 44%, drop 33% | clear 46%, drive 16% | smash 49%, drop 49% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 17-110 | 6.2 | drop 60%, push 10% | clear 46%, drive 17% | drop 56%, smash 32% |
| Pasifik Turu 3 · Manila | 10 | 0% | 15-110 | 6.1 | drive 31%, drop 31% | clear 40%, drop 21% | drop 68%, smash 28% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 10-110 | 5.6 | drive 29%, jump 29% | clear 38%, drive 33% | drop 46%, smash 39% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 10-110 | 5.6 | drive 33%, drop 33% | clear 35%, drive 25% | smash 56%, drop 36% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 12-110 | 5.5 | drive 63%, smash 13% | clear 48%, drop 17% | smash 82%, drop 16% |
| Amerika Turu 1 · Toronto | 10 | 0% | 13-110 | 7.1 | drive 44%, drop 33% | clear 51%, drop 15% | drop 49%, smash 36% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 17-110 | 5.5 | drive 36%, jump 27% | clear 51%, drop 22% | smash 64%, drop 28% |
| Amerika Turu 3 · Lima | 10 | 0% | 8-110 | 5.3 | drop 100% | clear 43%, drive 24% | smash 53%, drop 44% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 11-110 | 6.0 | jump 38%, drop 25% | clear 49%, drive 18% | smash 45%, drop 33% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 20-110 | 6.0 | drive 29%, drop 29% | clear 37%, drive 30% | drop 50%, smash 41% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 14-110 | 5.9 | drop 38%, drive 38% | clear 36%, drive 31% | drop 68%, smash 30% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 16-110 | 6.1 | drive 56%, drop 33% | clear 37%, drive 18% | drop 58%, smash 38% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 10-110 | 6.0 | drive 50%, drop 33% | clear 44%, drive 19% | smash 47%, drop 40% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 11-110 | 5.7 | drop 40%, drive 40% | clear 43%, drop 25% | smash 81%, drop 15% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 11-110 | 7.0 | drop 50%, jump 33% | clear 40%, drive 29% | smash 48%, drop 30% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 20-110 | 6.8 | drive 31%, jump 23% | clear 46%, drive 15% | smash 48%, drop 30% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 15-110 | 6.3 | push 25%, drop 25% | clear 39%, drive 32% | drop 56%, smash 32% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 9-110 | 6.3 | drop 50%, kill 25% | clear 43%, drive 23% | smash 81%, drop 15% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 11-110 | 6.0 | drive 30%, kill 20% | clear 49%, drive 24% | smash 47%, drop 47% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 16-110 | 6.8 | drive 38%, drop 38% | clear 32%, drive 26% | drop 48%, smash 36% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 16-110 | 6.2 | drop 43%, drive 29% | clear 43%, drive 20% | smash 61%, drop 32% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 23-110 | 6.8 | drop 26%, drive 21% | clear 35%, drive 35% | drop 51%, smash 39% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 12-110 | 6.0 | drive 63%, drop 25% | clear 39%, drive 21% | smash 62%, drop 25% |

Oyuncunun vuruş dağılımı: clear 35%, drop 18%, drive 15%, push 12%, lift 10%, jump 5%, smash 4%, kill 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 47%, Dışarı! Bıraktın, sayı senin 16%, Rakip fileye taktı 13%, SIÇRAYARAK SMAÇ SAYISI 10%, FİLE ÖNÜ SAYISI 5%. Kaybedilen: Dışarı 52%, Kaçtı 41%, Fileye takıldı 6%, Servis hatası 1%.

## Zor, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 0% | 42-110 | 4.4 | clear 45%, drop 18% | clear 44%, drop 17% | smash 49%, drop 46% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 38-110 | 5.4 | drop 56%, clear 21% | clear 44%, drive 19% | smash 86%, drop 8% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 23-110 | 6.4 | drop 53%, drive 26% | clear 49%, drive 24% | smash 52%, drop 40% |
| Yerel yol 4 · Bölge finali | 10 | 0% | 45-112 | 5.0 | clear 37%, drop 16% | clear 41%, drop 21% | drop 50%, smash 43% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 24-110 | 5.6 | drop 47%, drive 21% | clear 46%, drive 17% | smash 69%, drop 24% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 18-110 | 6.4 | drive 46%, drop 31% | clear 48%, drive 18% | drop 46%, smash 36% |
| Asya Turu 1 · Jakarta | 10 | 0% | 25-110 | 5.2 | drive 29%, drop 24% | clear 49%, drop 17% | smash 66%, drop 30% |
| Asya Turu 2 · Bangkok | 10 | 0% | 21-110 | 5.3 | drop 43%, clear 36% | clear 33%, drive 33% | drop 47%, smash 43% |
| Asya Turu 3 · Seul | 10 | 0% | 18-110 | 5.2 | drop 46%, drive 23% | clear 59%, drop 20% | smash 78%, drop 19% |
| Asya Turu 4 · Tokyo | 10 | 0% | 17-110 | 6.2 | drive 41%, drop 29% | clear 39%, drive 20% | smash 59%, drop 29% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 27-110 | 6.8 | drop 60%, drive 16% | clear 45%, drive 27% | drop 64%, smash 27% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 20-110 | 6.0 | drop 36%, kill 29% | clear 53%, drive 21% | smash 67%, drop 25% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 19-110 | 5.7 | drop 67%, jump 20% | clear 47%, drive 18% | drop 53%, smash 39% |
| Avrupa Turu 2 · Paris | 10 | 0% | 23-110 | 6.9 | drop 56%, drive 19% | clear 44%, drop 20% | drop 50%, smash 43% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 20-110 | 6.1 | drop 62%, jump 15% | clear 42%, drop 25% | smash 61%, drop 26% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 22-110 | 6.1 | drop 63%, push 16% | clear 38%, drive 25% | drop 67%, smash 33% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 17-110 | 5.3 | drop 55%, jump 18% | clear 39%, drive 21% | smash 60%, drop 30% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 24-110 | 6.4 | drop 29%, drive 24% | clear 38%, drive 24% | drop 45%, smash 43% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 19-110 | 5.3 | drop 40%, drive 27% | clear 43%, drive 19% | drop 51%, smash 45% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 18-110 | 6.5 | drive 50%, drop 29% | clear 41%, drive 22% | drop 45%, smash 40% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 19-110 | 6.5 | drop 31%, jump 25% | clear 41%, drive 20% | smash 48%, drop 41% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 19-110 | 5.3 | drop 50%, drive 40% | drive 35%, clear 35% | drop 50%, smash 44% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 12-110 | 5.6 | kill 22%, drop 22% | clear 39%, drop 25% | drop 57%, smash 26% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 14-110 | 6.1 | drop 45%, drive 36% | clear 56%, drive 18% | smash 55%, drop 27% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 12-110 | 6.1 | drop 63%, drive 25% | clear 47%, drop 18% | smash 70%, drop 26% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 14-110 | 6.6 | drop 45%, drive 45% | clear 48%, drive 18% | drop 60%, smash 27% |
| Pasifik Turu 3 · Manila | 10 | 0% | 13-110 | 5.7 | drop 38%, drive 38% | clear 34%, drive 21% | drop 55%, smash 31% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 13-110 | 6.9 | drop 40%, kill 30% | drive 41%, clear 25% | drop 47%, smash 43% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 16-110 | 6.3 | drop 44%, drive 33% | clear 51%, drop 18% | smash 64%, drop 21% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 13-110 | 6.0 | jump 33%, drop 22% | clear 47%, drop 23% | smash 77%, drop 23% |
| Amerika Turu 1 · Toronto | 10 | 0% | 15-110 | 6.2 | drop 58%, drive 17% | clear 32%, drive 21% | drop 48%, smash 34% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 12-110 | 5.3 | jump 44%, drive 33% | clear 50%, drive 19% | smash 79%, drop 21% |
| Amerika Turu 3 · Lima | 10 | 0% | 3-110 | 5.8 | drive 50%, drop 50% | clear 42%, drop 21% | smash 65%, drop 28% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 18-110 | 6.3 | drop 33%, drive 33% | clear 50%, drive 16% | smash 52%, drop 40% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 15-110 | 5.8 | drop 36%, jump 27% | clear 28%, drive 28% | smash 44%, drop 41% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 7-110 | 5.8 | drive 75%, drop 25% | clear 41%, drive 27% | drop 53%, smash 47% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 7-110 | 6.5 | drive 50%, drop 33% | clear 37%, drop 22% | drop 52%, smash 46% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 5-110 | 5.6 | drop 75%, drive 25% | clear 52%, drive 23% | smash 71%, drop 23% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 13-110 | 5.8 | drop 50%, drive 25% | clear 57%, drop 17% | smash 67%, drop 26% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 10-110 | 6.5 | drop 43%, drive 29% | clear 41%, drive 25% | drop 65%, smash 35% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 18-110 | 6.2 | drive 56%, jump 22% | clear 48%, drop 24% | smash 51%, drop 30% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 10-110 | 6.7 | jump 33%, clear 17% | drive 31%, clear 28% | drop 44%, smash 36% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 6-110 | 5.3 | drive 67%, drop 33% | clear 49%, drop 21% | smash 73%, drop 20% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 9-110 | 5.2 | jump 25%, push 25% | clear 39%, drop 21% | drop 56%, smash 40% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 16-110 | 6.8 | drop 42%, drive 17% | clear 36%, drop 20% | drop 47%, smash 47% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 12-110 | 6.4 | drop 50%, drive 25% | clear 47%, drive 20% | smash 49%, drop 36% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 24-110 | 7.2 | drop 55%, smash 15% | clear 36%, drive 29% | drop 49%, smash 38% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 12-110 | 7.0 | drop 63%, drive 25% | clear 40%, drive 18% | smash 44%, drop 40% |

Oyuncunun vuruş dağılımı: clear 35%, drop 18%, drive 16%, push 12%, lift 10%, jump 5%, smash 4%, kill 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 57%, Rakip fileye taktı 12%, Dışarı! Bıraktın, sayı senin 11%, SIÇRAYARAK SMAÇ SAYISI 9%, FİLE ÖNÜ SAYISI 5%. Kaybedilen: Dışarı 54%, Kaçtı 40%, Fileye takıldı 5%, Servis hatası 1%.

## Usta, elle koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 0% | 38-110 | 4.9 | clear 43%, drop 23% | clear 41%, drive 22% | drop 53%, smash 38% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 23-110 | 5.6 | drop 42%, push 16% | clear 42%, drop 30% | smash 80%, drop 8% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 22-110 | 7.0 | drop 40%, drive 25% | clear 45%, drop 17% | smash 54%, drop 37% |
| Yerel yol 4 · Bölge finali | 10 | 0% | 31-110 | 5.6 | drive 23%, clear 23% | clear 29%, drive 28% | drop 48%, smash 40% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 13-110 | 6.1 | drop 75%, clear 8% | clear 52%, drop 18% | smash 78%, drop 14% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 10-110 | 6.8 | jump 44%, drop 33% | clear 46%, drop 19% | drop 45%, smash 43% |
| Asya Turu 1 · Jakarta | 10 | 0% | 24-110 | 6.4 | drop 60%, drive 20% | clear 49%, drive 26% | smash 68%, drop 28% |
| Asya Turu 2 · Bangkok | 10 | 0% | 23-110 | 6.0 | drop 41%, drive 24% | clear 32%, drive 32% | smash 55%, drop 26% |
| Asya Turu 3 · Seul | 10 | 0% | 14-110 | 5.2 | drive 60%, jump 30% | clear 42%, drop 19% | smash 85%, drop 13% |
| Asya Turu 4 · Tokyo | 10 | 0% | 12-110 | 6.2 | drop 30%, drive 30% | clear 44%, drop 37% | smash 52%, drop 40% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 10-110 | 7.6 | drive 50%, jump 38% | clear 52%, drop 16% | smash 51%, drop 30% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 11-110 | 5.4 | drive 29%, jump 29% | clear 48%, drop 14% | smash 58%, drop 24% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 20-110 | 5.4 | drop 43%, drive 36% | clear 43%, drop 25% | smash 40%, drop 36% |
| Avrupa Turu 2 · Paris | 10 | 0% | 13-110 | 7.4 | drop 50%, jump 17% | clear 31%, drive 24% | smash 55%, drop 33% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 7-110 | 5.5 | drop 40%, smash 40% | clear 44%, drop 20% | smash 62%, drop 32% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 17-110 | 6.0 | drop 60%, push 20% | drive 33%, clear 29% | drop 51%, smash 43% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 21-110 | 6.1 | drive 44%, drop 38% | clear 48%, drive 20% | smash 77%, drop 18% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 17-110 | 6.5 | drop 62%, clear 15% | clear 41%, drive 25% | drop 46%, smash 29% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 18-110 | 7.5 | drop 53%, kill 18% | clear 44%, drive 24% | smash 53%, drop 34% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 9-110 | 7.1 | drop 75%, drive 25% | clear 41%, drive 26% | smash 56%, drop 41% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 10-110 | 6.7 | drop 38%, drive 25% | clear 46%, drop 17% | smash 67%, drop 25% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 9-110 | 5.9 | drive 44%, drop 22% | clear 32%, drive 29% | drop 46%, smash 38% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 14-110 | 6.2 | drive 33%, jump 25% | clear 53%, drive 15% | drop 55%, smash 24% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 9-110 | 6.8 | kill 29%, jump 29% | clear 38%, drive 18% | smash 55%, drop 35% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 5-110 | 5.9 | drive 50%, drop 50% | clear 38%, drop 23% | smash 74%, drop 20% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 6-110 | 7.1 | jump 40%, drop 40% | clear 46%, drop 21% | smash 43%, drop 38% |
| Pasifik Turu 3 · Manila | 10 | 0% | 8-110 | 6.9 | drop 40%, smash 40% | clear 29%, drive 23% | drop 53%, smash 45% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 13-110 | 6.2 | drop 50%, drive 25% | clear 36%, drive 36% | smash 53%, drop 40% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 6-110 | 5.9 | drive 60%, kill 20% | clear 40%, drive 20% | smash 44%, drop 34% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 5-110 | 5.7 | drop 50%, kill 25% | clear 58%, drop 19% | smash 72%, drop 23% |
| Amerika Turu 1 · Toronto | 10 | 0% | 10-110 | 7.3 | jump 33%, drop 33% | clear 43%, drop 23% | drop 49%, smash 46% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 10-110 | 5.8 | jump 33%, drive 33% | clear 45%, drop 25% | smash 64%, drop 27% |
| Amerika Turu 3 · Lima | 10 | 0% | 4-110 | 5.2 | drop 67%, jump 33% | clear 36%, drive 22% | smash 53%, drop 43% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 5-110 | 6.6 | drive 67%, jump 33% | clear 36%, drive 21% | smash 59%, drop 27% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 22-110 | 6.2 | drop 31%, drive 31% | clear 33%, drive 21% | drop 49%, smash 34% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 6-110 | 6.0 | drive 50%, jump 25% | clear 38%, drive 29% | drop 56%, smash 39% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 15-110 | 6.3 | drop 44%, drive 33% | clear 37%, drive 33% | smash 59%, drop 36% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 3-110 | 6.7 | drive 100% | clear 47%, drive 24% | smash 54%, drop 33% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 8-110 | 5.4 | smash 25%, kill 25% | clear 46%, drop 22% | smash 83%, drop 10% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 8-110 | 7.1 | drive 43%, drop 43% | clear 41%, drop 20% | drop 46%, smash 44% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 11-110 | 7.0 | drive 57%, jump 14% | clear 48%, drop 23% | smash 53%, drop 24% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 10-110 | 6.9 | jump 75%, drive 25% | clear 35%, drop 24% | smash 47%, drop 42% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 4-110 | 5.3 | drop 33%, drive 33% | clear 37%, drive 27% | smash 72%, drop 17% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 9-110 | 5.6 | drive 75%, jump 13% | drive 38%, clear 30% | smash 53%, drop 41% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 5-110 | 6.9 | drop 50%, push 25% | clear 52%, drop 19% | drop 55%, smash 39% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 10-110 | 5.6 | smash 50%, drive 25% | clear 48%, drop 20% | smash 61%, drop 22% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 8-110 | 6.2 | jump 60%, drive 40% | clear 40%, drop 29% | drop 48%, smash 27% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 6-110 | 6.7 | drive 33%, jump 33% | clear 44%, drive 19% | smash 61%, drop 24% |

Oyuncunun vuruş dağılımı: clear 35%, drop 18%, drive 16%, push 12%, lift 10%, jump 5%, smash 4%, kill 0%.
Kazanılan sayının nedeni: YETİŞEMEDİ 53%, Rakip fileye taktı 15%, SIÇRAYARAK SMAÇ SAYISI 13%, Dışarı! Bıraktın, sayı senin 8%, FİLE ÖNÜ SAYISI 5%. Kaybedilen: Dışarı 53%, Kaçtı 43%, Fileye takıldı 3%, Servis hatası 1%.

## Bayraklar

- Kolay, elle koşu: oyuncunun ortalama galibiyeti 0%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, elle koşu: oyuncunun ortalama galibiyeti 0%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, elle koşu: oyuncunun ortalama galibiyeti 0%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, elle koşu: oyuncunun ortalama galibiyeti 0%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
