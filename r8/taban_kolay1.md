# Birdie Smash ML-Agents raporu

- İnsan sınırları: açık (≈200 ms tepki, kaydırma ve isabet saçılımı)
- Oyuncu: sezgisel bot (eğitimsiz taban), model -
- Maç: 1920, sayı 26465; zorluk çarpanları rakip ×{.85, 1, 1, 1.15}, lastik {1, .7, .3, 0} (Game/Ayar.cs).
- Bayrak eşikleri (tahmin, kaynaksız): basamak bir öncekinden ≥ 15 puan kolay; final < %10 ya da > %90; tek vuruş kazanılan sayıların ≥ %45'i; ortalama ralli < 3; n < 8 hücre bayraksız.

## Kolay, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 50% | 95-95 | 4.3 | clear 43%, drop 18% | clear 38%, drive 25% | drop 64%, smash 36% |
| Yerel yol 2 · Okul turnuvası | 10 | 10% | 62-110 | 5.8 | drop 51%, push 12% | clear 36%, drive 23% | smash 52%, drop 43% |
| Yerel yol 3 · İl şampiyonası | 10 | 10% | 54-109 | 6.7 | drop 56%, kill 16% | clear 40%, drive 19% | drop 60%, smash 40% |
| Yerel yol 4 · Bölge finali | 10 | 10% | 68-110 | 5.3 | clear 45%, kill 23% | clear 34%, drive 24% | drop 55%, smash 40% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 62-110 | 5.8 | drop 42%, jump 16% | clear 43%, drive 19% | smash 62%, drop 38% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 41-110 | 6.1 | drop 55%, kill 23% | clear 40%, drop 17% | drop 60%, smash 30% |
| Asya Turu 1 · Jakarta | 10 | 0% | 51-110 | 5.7 | drop 34%, kill 27% | clear 41%, drive 21% | smash 57%, drop 39% |
| Asya Turu 2 · Bangkok | 10 | 0% | 46-111 | 6.0 | drop 22%, drive 17% | clear 36%, drive 25% | drop 63%, smash 38% |
| Asya Turu 3 · Seul | 10 | 0% | 44-110 | 6.7 | drop 34%, kill 34% | clear 47%, drive 17% | smash 70%, drop 26% |
| Asya Turu 4 · Tokyo | 10 | 0% | 46-110 | 7.0 | drop 48%, kill 30% | clear 43%, drop 18% | smash 60%, drop 33% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 45-110 | 6.5 | drop 46%, kill 27% | clear 49%, drop 24% | drop 56%, smash 44% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 39-110 | 6.7 | kill 29%, drive 21% | clear 44%, drive 19% | smash 50%, drop 35% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 42-110 | 5.6 | drop 34%, kill 24% | clear 33%, drive 28% | drop 94%, smash 6% |
| Avrupa Turu 2 · Paris | 10 | 0% | 24-110 | 6.6 | drop 59%, drive 14% | clear 44%, drive 23% | drop 73%, smash 27% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 28-110 | 6.0 | drive 35%, kill 22% | clear 47%, drop 16% | drop 76%, smash 21% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 37-110 | 5.9 | drop 27%, kill 24% | clear 36%, drive 23% | drop 91%, smash 6% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 30-110 | 6.1 | drop 36%, kill 28% | clear 37%, drop 24% | drop 70%, smash 30% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 32-110 | 6.1 | drop 34%, drive 21% | drop 28%, clear 28% | drop 81%, clear 13% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 65-110 | 6.2 | kill 35%, drop 33% | clear 35%, drive 27% | drop 68%, smash 29% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 37-110 | 6.7 | drop 44%, jump 22% | clear 48%, drive 20% | drop 87%, smash 10% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 27-110 | 6.6 | drop 46%, drive 17% | clear 43%, drive 23% | drop 71%, smash 29% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 26-110 | 6.0 | drive 29%, clear 24% | drive 31%, clear 31% | drop 85%, smash 11% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 25-110 | 5.5 | drop 29%, drive 24% | clear 37%, drive 24% | drop 77%, smash 17% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 28-110 | 6.8 | drop 29%, jump 21% | clear 44%, drop 17% | drop 74%, smash 20% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 33-110 | 6.5 | drop 44%, kill 19% | clear 34%, drop 20% | drop 71%, smash 29% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 30-110 | 7.5 | drop 52%, kill 17% | clear 41%, drive 19% | drop 77%, smash 14% |
| Pasifik Turu 3 · Manila | 10 | 0% | 35-110 | 6.2 | drop 28%, kill 21% | clear 45%, drive 25% | drop 82%, smash 18% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 38-110 | 6.0 | drop 37%, kill 26% | drive 34%, clear 33% | drop 77%, smash 23% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 34-110 | 6.9 | kill 31%, drop 25% | clear 46%, drive 23% | drop 72%, smash 28% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 31-110 | 6.5 | drop 41%, kill 26% | clear 36%, drop 26% | drop 58%, smash 39% |
| Amerika Turu 1 · Toronto | 10 | 0% | 19-110 | 6.3 | drop 44%, kill 22% | clear 38%, drop 22% | drop 91%, drive 4% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 34-110 | 7.0 | drop 54%, kill 29% | clear 42%, drive 26% | drop 58%, smash 36% |
| Amerika Turu 3 · Lima | 10 | 0% | 13-110 | 7.6 | drop 46%, clear 15% | clear 30%, drive 24% | drop 68%, smash 29% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 14-110 | 6.7 | drop 25%, kill 17% | clear 44%, drop 18% | drop 64%, smash 36% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 28-110 | 6.2 | drop 45%, drive 18% | clear 32%, drive 23% | drop 81%, smash 14% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 36-110 | 6.3 | drop 26%, kill 26% | drive 36%, clear 30% | drop 76%, smash 21% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 39-110 | 6.0 | kill 31%, drop 28% | clear 35%, drive 31% | drop 77%, smash 23% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 29-110 | 6.8 | kill 48%, drop 33% | clear 39%, drive 22% | drop 66%, smash 34% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 33-110 | 6.7 | drop 42%, kill 29% | clear 42%, drive 14% | drop 63%, smash 37% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 16-110 | 6.8 | kill 40%, drop 33% | clear 31%, drop 24% | drop 77%, smash 23% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 15-110 | 6.3 | jump 42%, drive 25% | clear 47%, drop 20% | drop 55%, smash 34% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 20-110 | 5.7 | drop 31%, kill 19% | clear 36%, drive 18% | drop 81%, smash 12% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 30-110 | 7.0 | drop 42%, kill 25% | clear 47%, drop 17% | drop 62%, smash 38% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 30-110 | 5.7 | drop 41%, drive 22% | clear 39%, drive 27% | drop 56%, smash 40% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 27-110 | 7.4 | kill 39%, drive 22% | clear 40%, drive 25% | drop 72%, smash 16% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 38-110 | 6.8 | drop 34%, drive 25% | clear 47%, drive 14% | drop 84%, smash 13% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 30-110 | 6.5 | drop 36%, kill 24% | clear 43%, drop 22% | drop 79%, clear 13% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 32-110 | 6.8 | drop 41%, kill 36% | clear 28%, drive 26% | drop 69%, smash 31% |

Oyuncunun vuruş dağılımı: clear 33%, drop 18%, drive 13%, push 12%, lift 9%, jump 6%, smash 6%, kill 3%.
Kazanılan sayının nedeni: YETİŞEMEDİ 54%, FİLE ÖNÜ SAYISI 20%, Rakip fileye taktı 9%, SIÇRAYARAK SMAÇ SAYISI 8%, Dışarı! Bıraktın, sayı senin 3%. Kaybedilen: Dışarı 66%, Kaçtı 25%, Fileye takıldı 8%, Servis hatası 1%.

## Orta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 0% | 77-115 | 5.2 | clear 32%, kill 25% | clear 28%, drive 26% | drop 61%, smash 33% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 38-110 | 6.6 | drop 44%, clear 17% | clear 52%, drop 13% | smash 81%, drop 11% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 47-111 | 6.8 | drop 40%, jump 23% | clear 46%, drive 19% | drop 67%, clear 33% |
| Yerel yol 4 · Bölge finali | 10 | 30% | 71-102 | 5.5 | clear 29%, kill 27% | clear 32%, drive 28% | drop 53%, smash 47% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 38-110 | 7.7 | drop 27%, kill 24% | clear 43%, drop 17% | smash 63%, drop 38% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 32-110 | 7.3 | drop 40%, jump 20% | clear 42%, drive 22% | drop 50%, smash 50% |
| Asya Turu 1 · Jakarta | 10 | 0% | 41-110 | 6.9 | drop 34%, drive 20% | clear 39%, drive 20% | smash 62%, drop 31% |
| Asya Turu 2 · Bangkok | 10 | 0% | 51-112 | 6.8 | drop 38%, kill 21% | clear 31%, drive 28% | smash 61%, drop 33% |
| Asya Turu 3 · Seul | 10 | 0% | 35-110 | 7.2 | drop 36%, drive 14% | clear 36%, drive 25% | smash 63%, drop 32% |
| Asya Turu 4 · Tokyo | 10 | 0% | 21-110 | 7.6 | drop 30%, kill 30% | clear 37%, drop 19% | smash 60%, drop 33% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 24-110 | 7.4 | drop 33%, kill 29% | clear 29%, drive 27% | smash 100% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 28-110 | 6.6 | drive 40%, drop 32% | clear 42%, drive 18% | smash 60%, drop 27% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 28-110 | 6.2 | drop 46%, kill 21% | clear 40%, drive 31% | drop 94%, smash 6% |
| Avrupa Turu 2 · Paris | 10 | 0% | 32-110 | 7.8 | drop 43%, kill 29% | clear 46%, drive 22% | drop 89%, smash 11% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 22-110 | 6.6 | drop 45%, kill 35% | clear 38%, drive 24% | drop 75%, smash 25% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 21-110 | 6.4 | kill 25%, jump 25% | clear 33%, drive 21% | drop 91%, smash 9% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 14-110 | 7.0 | kill 42%, drive 33% | clear 56%, drive 18% | drop 58%, smash 42% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 29-110 | 6.0 | drive 26%, drop 22% | clear 49%, drive 22% | drop 75%, smash 16% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 45-110 | 6.2 | drop 42%, kill 24% | clear 34%, drive 27% | drop 81%, smash 19% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 13-110 | 7.6 | drop 60%, kill 20% | clear 43%, drive 22% | drop 76%, smash 19% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 24-110 | 7.1 | drive 29%, drop 24% | clear 33%, drive 19% | drop 80%, smash 13% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 19-110 | 6.8 | drop 46%, kill 23% | clear 33%, drop 19% | drop 74%, smash 23% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 24-110 | 5.5 | kill 38%, drop 31% | clear 40%, drop 19% | drop 80%, clear 14% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 15-110 | 7.4 | kill 45%, drive 36% | clear 30%, drive 28% | drop 62%, smash 35% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 18-110 | 6.9 | drive 38%, jump 19% | clear 39%, drive 19% | drop 64%, smash 36% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 21-110 | 7.1 | kill 33%, drop 28% | clear 40%, drive 23% | drop 73%, smash 27% |
| Pasifik Turu 3 · Manila | 10 | 0% | 21-110 | 6.3 | drive 40%, jump 20% | drive 32%, clear 31% | drop 81%, smash 19% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 26-110 | 6.6 | drop 36%, kill 21% | drive 37%, clear 27% | drop 65%, smash 35% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 23-110 | 6.7 | kill 38%, drive 24% | clear 40%, drive 21% | drop 77%, smash 23% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 22-110 | 7.5 | drop 39%, kill 39% | clear 49%, drop 17% | smash 50%, drop 47% |
| Amerika Turu 1 · Toronto | 10 | 0% | 20-110 | 8.7 | kill 41%, drop 29% | clear 38%, drive 27% | drop 88%, clear 8% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 31-110 | 6.4 | kill 35%, jump 23% | clear 38%, drive 19% | drop 57%, smash 43% |
| Amerika Turu 3 · Lima | 10 | 0% | 17-110 | 7.5 | push 23%, drop 23% | clear 42%, drive 25% | drop 58%, smash 39% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 14-110 | 7.0 | kill 60%, drop 30% | clear 43%, drive 20% | drop 74%, smash 22% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 32-110 | 6.3 | drop 32%, kill 32% | clear 39%, drive 25% | drop 82%, clear 18% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 22-110 | 7.6 | jump 31%, kill 31% | clear 33%, drive 31% | drop 90%, drive 5% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 30-110 | 7.0 | drop 38%, kill 38% | clear 34%, drive 32% | drop 68%, smash 24% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 23-110 | 7.3 | kill 53%, drop 24% | clear 42%, drive 27% | drop 64%, smash 36% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 25-110 | 6.7 | kill 40%, drop 25% | clear 47%, drop 18% | drop 56%, smash 39% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 13-110 | 7.6 | drop 40%, drive 20% | clear 43%, drive 23% | drop 73%, smash 19% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 12-110 | 7.9 | drive 44%, kill 33% | clear 31%, drive 24% | drop 50%, smash 43% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 14-110 | 6.9 | kill 40%, drop 30% | clear 36%, drive 32% | drop 76%, clear 15% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 22-110 | 7.3 | drop 41%, jump 24% | clear 43%, drive 24% | smash 68%, drop 32% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 19-110 | 6.5 | push 22%, drive 22% | clear 31%, drive 30% | drop 64%, smash 27% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 15-110 | 7.7 | kill 30%, push 20% | clear 40%, drive 22% | drop 91%, smash 9% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 17-110 | 7.4 | kill 40%, drop 20% | clear 38%, drive 24% | drop 65%, smash 32% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 21-110 | 6.3 | kill 44%, drop 31% | clear 42%, drop 22% | drop 81%, clear 14% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 12-110 | 7.8 | kill 44%, jump 22% | clear 46%, drive 20% | drop 61%, smash 32% |

Oyuncunun vuruş dağılımı: clear 33%, drop 17%, drive 14%, push 13%, lift 9%, jump 6%, smash 6%, kill 3%.
Kazanılan sayının nedeni: YETİŞEMEDİ 46%, FİLE ÖNÜ SAYISI 22%, Rakip fileye taktı 14%, SIÇRAYARAK SMAÇ SAYISI 9%, SAYI! 4%. Kaybedilen: Dışarı 68%, Kaçtı 24%, Fileye takıldı 6%, Servis hatası 1%.

## Zor, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 30% | 74-96 | 5.1 | clear 45%, drop 15% | clear 44%, drive 26% | smash 50%, drop 42% |
| Yerel yol 2 · Okul turnuvası | 10 | 0% | 58-111 | 6.0 | drop 48%, drive 19% | clear 50%, drop 26% | smash 67%, drop 24% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 37-110 | 7.1 | drop 61%, drive 15% | clear 34%, drive 25% | smash 43%, clear 29% |
| Yerel yol 4 · Bölge finali | 10 | 30% | 84-102 | 5.5 | clear 32%, drop 24% | drive 32%, clear 29% | smash 65%, drop 30% |
| Yerel yol 5 · Ulusal lig | 10 | 20% | 66-101 | 7.5 | drop 48%, drive 14% | clear 40%, drive 21% | smash 88%, drop 13% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 39-110 | 6.6 | drop 72%, drive 11% | clear 42%, drive 20% | smash 67%, drop 33% |
| Asya Turu 1 · Jakarta | 10 | 0% | 37-110 | 6.6 | drop 45%, kill 15% | clear 36%, drive 30% | smash 75%, drop 19% |
| Asya Turu 2 · Bangkok | 10 | 0% | 39-110 | 6.7 | drop 19%, clear 19% | clear 35%, drive 26% | smash 71%, drop 21% |
| Asya Turu 3 · Seul | 10 | 0% | 54-110 | 7.6 | drop 51%, drive 20% | clear 45%, drive 19% | smash 77%, drop 18% |
| Asya Turu 4 · Tokyo | 10 | 0% | 24-110 | 7.5 | drop 50%, clear 14% | clear 46%, drive 21% | smash 83%, drop 17% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 33-110 | 7.2 | drop 45%, drive 21% | clear 37%, drop 23% | smash 46%, drop 31% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 44-110 | 7.4 | drop 28%, kill 23% | clear 35%, drive 25% | smash 85%, drop 15% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 28-110 | 5.6 | drop 46%, drive 15% | clear 31%, drive 30% | drop 86%, smash 14% |
| Avrupa Turu 2 · Paris | 10 | 0% | 27-110 | 6.1 | drop 42%, drive 21% | clear 36%, drive 19% | drop 84%, smash 16% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 24-110 | 6.6 | drop 42%, jump 16% | clear 55%, drop 14% | drop 56%, smash 44% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 30-110 | 6.4 | drop 35%, drive 23% | clear 36%, drive 25% | drop 86%, smash 14% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 23-110 | 6.8 | drop 40%, jump 20% | clear 41%, drive 24% | drop 53%, smash 42% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 23-110 | 5.6 | drop 36%, drive 27% | clear 32%, drive 22% | drop 69%, clear 19% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 10% | 42-106 | 6.2 | drop 31%, drive 23% | clear 32%, drive 23% | drop 64%, smash 36% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 15-110 | 6.7 | drop 50%, drive 36% | clear 32%, drop 21% | drop 85%, smash 8% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 23-110 | 7.4 | jump 33%, drop 28% | clear 36%, drive 20% | drop 69%, smash 23% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 17-110 | 6.1 | drop 46%, drive 31% | clear 40%, drive 24% | drop 73%, smash 23% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 28-110 | 6.1 | drop 26%, jump 15% | clear 36%, drive 31% | drop 75%, clear 18% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 27-110 | 6.9 | drive 29%, jump 29% | drive 38%, clear 30% | drop 69%, smash 28% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 18-110 | 8.0 | drop 58%, push 17% | clear 38%, drive 26% | drop 66%, smash 34% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 15-110 | 7.6 | drop 38%, kill 23% | clear 40%, drive 24% | drop 87%, smash 9% |
| Pasifik Turu 3 · Manila | 10 | 0% | 16-110 | 6.2 | drop 47%, kill 20% | drive 33%, clear 30% | drop 90%, smash 5% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 21-110 | 7.0 | drop 42%, drive 32% | drive 28%, clear 25% | drop 84%, smash 12% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 20-110 | 6.8 | drop 53%, kill 21% | clear 42%, drive 20% | drop 79%, smash 21% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 24-110 | 7.0 | drop 47%, kill 21% | clear 44%, drop 21% | drop 50%, smash 47% |
| Amerika Turu 1 · Toronto | 10 | 0% | 20-110 | 7.6 | drop 50%, jump 21% | clear 42%, drop 19% | drop 79%, smash 21% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 35-110 | 6.4 | drop 23%, kill 23% | clear 44%, drop 21% | drop 66%, smash 34% |
| Amerika Turu 3 · Lima | 10 | 0% | 23-110 | 7.2 | drop 40%, drive 20% | clear 38%, drive 24% | drop 59%, smash 41% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 24-110 | 6.8 | drive 30%, drop 30% | clear 41%, drive 21% | drop 64%, smash 32% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 22-110 | 6.2 | drop 30%, kill 20% | clear 43%, drive 28% | drop 82%, smash 12% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 20-110 | 6.6 | drop 29%, drive 24% | drive 36%, clear 29% | drop 88%, smash 13% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 28-110 | 6.7 | drop 40%, clear 20% | drive 33%, clear 32% | drop 68%, smash 32% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 13-110 | 7.6 | drop 40%, jump 20% | clear 41%, drive 22% | drop 76%, smash 24% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 21-110 | 8.8 | drop 37%, jump 26% | clear 51%, drop 17% | drop 59%, smash 41% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 25-110 | 7.2 | drop 48%, drive 29% | clear 36%, drop 24% | drop 86%, smash 14% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 11-110 | 7.5 | kill 22%, jump 22% | clear 44%, drop 19% | drop 54%, smash 41% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 31-110 | 7.7 | kill 29%, drive 29% | clear 32%, drive 32% | drop 75%, smash 14% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 9-110 | 6.8 | drop 56%, drive 22% | clear 39%, drive 18% | drop 49%, smash 47% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 25-110 | 7.0 | drive 37%, drop 21% | drive 39%, clear 37% | drop 59%, smash 37% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 26-110 | 7.3 | drop 43%, drive 22% | clear 36%, drive 34% | drop 88%, smash 13% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 21-110 | 7.4 | drive 37%, drop 26% | clear 42%, drive 19% | drop 61%, smash 32% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 22-110 | 6.0 | drop 30%, drive 20% | clear 43%, drive 24% | drop 76%, smash 17% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 19-110 | 6.3 | drive 35%, drop 29% | clear 38%, drive 21% | drop 70%, smash 27% |

Oyuncunun vuruş dağılımı: clear 33%, drop 18%, drive 15%, push 13%, lift 9%, jump 6%, smash 6%, kill 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 61%, FİLE ÖNÜ SAYISI 11%, Rakip fileye taktı 11%, SIÇRAYARAK SMAÇ SAYISI 10%, SAYI! 3%. Kaybedilen: Dışarı 70%, Kaçtı 24%, Fileye takıldı 4%, Servis hatası 1%.

## Usta, otomatik koşu

| Basamak | Maç | Galibiyet | Sayı biz-on | Ort. ralli | Kazandıran vuruşum | Hatam | Rakibin kazandıranı |
|---|---|---|---|---|---|---|---|
| Yerel yol 1 · Mahalle salonu | 10 | 30% | 71-97 | 5.2 | clear 42%, drop 25% | drive 33%, clear 28% | drop 50%, smash 40% |
| Yerel yol 2 · Okul turnuvası | 10 | 10% | 49-104 | 6.3 | drop 42%, clear 14% | clear 42%, drive 25% | smash 83%, drop 9% |
| Yerel yol 3 · İl şampiyonası | 10 | 0% | 37-111 | 7.3 | drop 64%, drive 15% | clear 44%, drive 17% | smash 64%, clear 18% |
| Yerel yol 4 · Bölge finali | 10 | 10% | 52-111 | 5.8 | drop 33%, clear 24% | drive 41%, clear 27% | smash 55%, drop 45% |
| Yerel yol 5 · Ulusal lig | 10 | 0% | 28-110 | 8.0 | drop 55%, drive 18% | clear 49%, drop 18% | smash 88%, drop 13% |
| Yerel yol 6 (final) · Şampiyonlar kupası | 10 | 0% | 17-110 | 8.3 | drop 40%, drive 27% | clear 37%, drive 29% | smash 50%, drop 30% |
| Asya Turu 1 · Jakarta | 10 | 0% | 26-110 | 7.8 | drop 35%, drive 25% | clear 44%, drop 21% | smash 58%, drop 37% |
| Asya Turu 2 · Bangkok | 10 | 0% | 14-110 | 6.4 | drop 43%, drive 36% | drive 40%, clear 26% | smash 57%, drop 43% |
| Asya Turu 3 · Seul | 10 | 0% | 27-110 | 8.1 | drop 33%, drive 25% | clear 39%, drive 20% | smash 85%, drop 15% |
| Asya Turu 4 · Tokyo | 10 | 0% | 18-110 | 7.7 | drop 44%, jump 25% | clear 41%, drive 27% | smash 56%, drop 44% |
| Asya Turu 5 · Kuala Lumpur yarı finali | 10 | 0% | 16-110 | 8.2 | drop 38%, jump 31% | clear 37%, drive 22% | smash 71%, drop 29% |
| Asya Turu 6 (final) · Kuala Lumpur finali | 10 | 0% | 19-110 | 7.2 | kill 41%, drop 24% | clear 49%, drive 20% | smash 86%, drop 14% |
| Avrupa Turu 1 · Kopenhag | 10 | 0% | 22-110 | 6.5 | kill 37%, drop 32% | clear 45%, drive 24% | drop 85%, smash 9% |
| Avrupa Turu 2 · Paris | 10 | 0% | 15-110 | 7.2 | drop 27%, kill 27% | clear 37%, drive 20% | drop 74%, smash 21% |
| Avrupa Turu 3 · Birmingham | 10 | 0% | 15-110 | 6.2 | drop 29%, smash 21% | clear 38%, drop 19% | drop 75%, smash 25% |
| Avrupa Turu 4 · Madrid | 10 | 0% | 15-110 | 6.5 | drop 45%, drive 27% | clear 43%, drop 20% | drop 90%, clear 7% |
| Avrupa Turu 5 · Berlin yarı finali | 10 | 0% | 18-110 | 8.3 | drop 43%, drive 21% | clear 49%, drop 23% | drop 51%, smash 49% |
| Avrupa Turu 6 (final) · Londra finali | 10 | 0% | 20-110 | 6.5 | drive 27%, drop 27% | drive 30%, clear 29% | drop 85%, smash 9% |
| Dünya Finalleri 1 · Singapur grup 1 | 10 | 0% | 33-110 | 7.0 | drop 35%, jump 26% | clear 38%, drive 33% | drop 77%, smash 23% |
| Dünya Finalleri 2 · Singapur grup 2 | 10 | 0% | 15-110 | 8.2 | kill 36%, drive 27% | clear 33%, drive 26% | drop 83%, smash 17% |
| Dünya Finalleri 3 · Singapur grup 3 | 10 | 0% | 20-110 | 7.6 | kill 35%, drop 25% | clear 38%, drive 22% | drop 61%, smash 35% |
| Dünya Finalleri 4 · Singapur çeyrek finali | 10 | 0% | 12-110 | 6.9 | drive 36%, jump 36% | drive 32%, clear 31% | drop 59%, smash 41% |
| Dünya Finalleri 5 · Singapur yarı finali | 10 | 0% | 15-110 | 6.9 | jump 33%, kill 25% | clear 34%, drive 27% | drop 81%, smash 11% |
| Dünya Finalleri 6 (final) · Singapur finali | 10 | 0% | 19-110 | 7.3 | kill 47%, drop 29% | clear 35%, drive 29% | drop 58%, smash 35% |
| Pasifik Turu 1 · Sidney | 10 | 0% | 24-110 | 6.9 | drop 50%, jump 18% | clear 45%, drive 22% | drop 65%, smash 35% |
| Pasifik Turu 2 · Auckland | 10 | 0% | 14-110 | 8.2 | drive 23%, drop 23% | clear 31%, drive 25% | drop 86%, smash 10% |
| Pasifik Turu 3 · Manila | 10 | 0% | 29-110 | 6.9 | drive 32%, drop 32% | clear 34%, drop 27% | drop 90%, smash 10% |
| Pasifik Turu 4 · Taipei | 10 | 0% | 28-110 | 6.9 | drop 33%, jump 22% | drive 38%, clear 30% | drop 65%, smash 32% |
| Pasifik Turu 5 · Osaka yarı finali | 10 | 0% | 27-110 | 7.9 | drop 40%, drive 24% | clear 44%, drive 28% | drop 79%, smash 21% |
| Pasifik Turu 6 (final) · Osaka finali | 10 | 0% | 19-110 | 7.3 | drop 44%, drive 31% | clear 35%, drive 25% | smash 60%, drop 36% |
| Amerika Turu 1 · Toronto | 10 | 0% | 10-110 | 7.2 | kill 38%, jump 25% | clear 46%, drop 18% | drop 91%, smash 9% |
| Amerika Turu 2 · Meksiko | 10 | 0% | 17-110 | 7.9 | kill 43%, drop 29% | clear 39%, drive 21% | drop 53%, smash 47% |
| Amerika Turu 3 · Lima | 10 | 0% | 18-110 | 6.9 | drive 56%, drop 19% | clear 37%, drive 26% | drop 65%, smash 35% |
| Amerika Turu 4 · São Paulo | 10 | 0% | 9-110 | 7.0 | jump 43%, kill 29% | clear 50%, drive 22% | drop 57%, smash 36% |
| Amerika Turu 5 · New York yarı finali | 10 | 0% | 20-110 | 6.4 | drop 35%, jump 25% | clear 34%, drive 25% | drop 69%, smash 21% |
| Amerika Turu 6 (final) · New York finali | 10 | 0% | 16-110 | 6.7 | drive 46%, kill 23% | drive 40%, clear 30% | drop 89%, smash 7% |
| Büyük Kupa 1 · Dubai | 10 | 0% | 14-110 | 6.1 | drive 58%, drop 33% | drive 36%, clear 28% | drop 69%, smash 24% |
| Büyük Kupa 2 · İstanbul | 10 | 0% | 14-110 | 6.5 | drive 45%, drop 36% | clear 37%, drive 22% | drop 79%, smash 21% |
| Büyük Kupa 3 · Yeni Delhi | 10 | 0% | 17-110 | 7.6 | drive 33%, kill 27% | clear 45%, drive 21% | drop 49%, smash 49% |
| Büyük Kupa 4 · Hong Kong | 10 | 0% | 4-110 | 8.4 | drop 67%, jump 33% | clear 38%, drive 27% | drop 82%, smash 18% |
| Büyük Kupa 5 · Şanghay yarı finali | 10 | 0% | 18-110 | 8.1 | drive 35%, jump 29% | clear 50%, drive 26% | drop 56%, smash 38% |
| Büyük Kupa 6 (final) · Şanghay finali | 10 | 0% | 16-110 | 7.4 | drive 36%, kill 29% | clear 39%, drive 25% | drop 81%, smash 13% |
| Efsaneler Kupası 1 · Bali grup 1 | 10 | 0% | 4-110 | 6.8 | drop 67%, jump 33% | clear 46%, drive 16% | drop 59%, smash 41% |
| Efsaneler Kupası 2 · Bali grup 2 | 10 | 0% | 16-110 | 6.9 | jump 38%, kill 25% | drive 43%, clear 29% | drop 58%, smash 39% |
| Efsaneler Kupası 3 · Bali grup 3 | 10 | 0% | 15-110 | 6.7 | drive 50%, drop 40% | clear 38%, drive 30% | drop 68%, smash 25% |
| Efsaneler Kupası 4 · Bali çeyrek finali | 10 | 0% | 14-110 | 7.8 | drop 36%, drive 27% | clear 45%, drop 17% | drop 47%, smash 47% |
| Efsaneler Kupası 5 · Bali yarı finali | 10 | 0% | 19-110 | 6.9 | kill 33%, drop 33% | drive 37%, clear 36% | drop 84%, smash 14% |
| Efsaneler Kupası 6 (final) · Bali finali | 10 | 0% | 14-110 | 7.4 | drive 40%, drop 30% | clear 41%, drop 16% | drop 72%, smash 28% |

Oyuncunun vuruş dağılımı: clear 32%, drop 17%, drive 15%, push 13%, lift 9%, jump 6%, smash 6%, kill 1%.
Kazanılan sayının nedeni: YETİŞEMEDİ 51%, Rakip fileye taktı 14%, FİLE ÖNÜ SAYISI 14%, SIÇRAYARAK SMAÇ SAYISI 12%, SAYI! 4%. Kaybedilen: Dışarı 72%, Kaçtı 24%, Fileye takıldı 3%, Servis hatası 1%.

## Bayraklar

- Kolay, otomatik koşu: oyuncunun ortalama galibiyeti 2%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Orta, otomatik koşu: oyuncunun ortalama galibiyeti 1%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Zor, otomatik koşu: oyuncunun ortalama galibiyeti 2%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
- Usta, otomatik koşu: oyuncunun ortalama galibiyeti 1%, zorluk eğrisi bu kademede ölçülemez (daha güçlü/zayıf ajan gerekir).
