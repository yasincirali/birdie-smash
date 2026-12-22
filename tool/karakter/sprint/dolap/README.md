# Dolap saçları (2026-12-22)

Dolaptaki 35 saç Sprint'in saç kalitesinde yeniden modellendi. Kimlik, ad, seviye ve fiyat aynı; `karakter.json`'da yalnız `varlik`/`aks` değişti.
Afro'nun `bant: false` alanı kalktı: bant yeni saçta görünür (saç bantta sıkışır).

- `kitap.py` parçalar (kabuk, tutam, akış), BSA3 yazıcı/okuyucu. Birim baş çerçevesi: `Aksesuar.Kur`.
- `saclar.py [id ...]` → `Resources/karakter/aks/s_<id>.bytes`. `alt` = şapka altı kesimi.
- `doku.py <klasör>` → `oyuncak_dolap_sac.png` (gri, seçilen renkle çarpılır) ve `_n.png`. Çıktı `Resources/karakter/` altına.
- `kafa.py` baş yüzeyini ölçer (`kafa.npy`; sıra: atlet, Sprint kadın, güçlü, uzun, eski kadın). `beden.py yaz <npz>` → `s_beden.bytes`
  (beden farkı, bant halkası). `beden.uygula` ile `Game/SacAg.cs` aynı hesap: mono'da 11 saç × 5 beden × 4 durumda en büyük fark 5e-6.

Ölçüm: beş bedende, bantlı ve bantsız, saçın kapladığı yönlerin hiçbirinde deri dışarı çıkmıyor (en kötü −0,000). Saç başına ortalama 5.100,
en çok ~8.000 üçgen (Rüzgâr tüneli); dosyalar toplam 2,5 MB, yalnız takılan yüklenir.

## Saça giriş (47 klip, 1379 kare, Sprint bedeni, oyunun kol itmesi açık)

Kare sayısı / en derin cm (son üç sütun round-the-head dışında). ESKI = değişmeden önceki saç. Uzun saçlar kısaltılıp enseye alındı:
mullet 192 → 115, at kuyruğu 101 → 46, rasta 204 → 171, yandan dalgalı 221 → 180 kare (toplam). Çoğu üst kolun yandaki saça değmesi.

| Saç | rth dışı kare | rth kare | raket | kol | el |
|---|---|---|---|---|---|
| ESKI afro | 134 | 17 | 12 / 4.2 | 107 / 4.8 | 26 / 5.5 |
| ESKI anime | 126 | 17 | 0 / 0.0 | 106 / 12.3 | 23 / 9.1 |
| ESKI atkuyrugu | 15 | 13 | 1 / 0.8 | 4 / 1.9 | 12 / 6.0 |
| ESKI iki_orgu | 99 | 26 | 16 / 2.2 | 60 / 3.4 | 74 / 3.9 |
| ESKI kisa | 66 | 15 | 0 / 0.0 | 51 / 1.9 | 16 / 2.4 |
| ESKI rasta | 82 | 23 | 5 / 1.4 | 48 / 3.0 | 34 / 4.0 |
| ESKI sprint | 92 | 17 | 4 / 6.5 | 86 / 8.0 | 9 / 2.1 |
| ESKI topuz | 15 | 15 | 0 / 0.0 | 4 / 1.9 | 12 / 2.8 |
| alt | 12 | 12 | 0 / 0.0 | 1 / 0.8 | 11 / 2.8 |
| anime | 175 | 23 | 23 / 7.7 | 115 / 14.6 | 70 / 8.8 |
| anten | 39 | 24 | 13 / 2.6 | 17 / 1.9 | 19 / 3.2 |
| atkuyrugu | 28 | 18 | 1 / 3.6 | 10 / 2.7 | 18 / 10.1 |
| brokoli | 118 | 23 | 6 / 4.0 | 98 / 3.9 | 23 / 4.5 |
| bukle | 41 | 24 | 12 / 2.4 | 20 / 1.7 | 20 / 3.2 |
| bulut | 139 | 23 | 17 / 5.2 | 107 / 5.1 | 40 / 5.7 |
| daginik | 110 | 24 | 10 / 1.6 | 84 / 4.9 | 28 / 5.1 |
| dalgali | 155 | 25 | 25 / 2.9 | 106 / 3.2 | 64 / 4.9 |
| duz_tepe | 101 | 17 | 4 / 4.7 | 93 / 5.8 | 12 / 2.1 |
| gokkusagi | 88 | 16 | 0 / 0.0 | 86 / 2.7 | 5 / 2.2 |
| ibik | 29 | 23 | 13 / 2.2 | 6 / 1.8 | 20 / 3.1 |
| iki_orgu | 156 | 26 | 3 / 4.0 | 111 / 5.8 | 50 / 4.9 |
| kalp_topuz | 21 | 17 | 1 / 0.7 | 2 / 1.1 | 18 / 2.4 |
| kase | 101 | 19 | 5 / 1.8 | 86 / 2.3 | 20 / 4.0 |
| kazima | 6 | 12 | 0 / 0.0 | 1 / 1.1 | 5 / 2.0 |
| kirpi | 97 | 21 | 5 / 2.9 | 83 / 3.6 | 18 / 5.4 |
| kisa | 66 | 17 | 3 / 1.6 | 45 / 1.8 | 18 / 2.3 |
| kivircik | 93 | 19 | 3 / 2.9 | 80 / 3.5 | 18 / 5.1 |
| kut_bob | 183 | 26 | 41 / 2.4 | 123 / 5.7 | 94 / 7.3 |
| mohikan | 6 | 16 | 0 / 0.0 | 1 / 1.1 | 5 / 10.4 |
| mullet | 98 | 17 | 4 / 1.2 | 91 / 3.2 | 13 / 5.3 |
| orgu | 15 | 16 | 1 / 0.8 | 2 / 3.4 | 13 / 5.9 |
| perde | 73 | 23 | 19 / 2.7 | 41 / 2.3 | 26 / 3.7 |
| rasta | 148 | 23 | 19 / 2.5 | 103 / 4.2 | 54 / 5.7 |
| spagetti | 149 | 26 | 9 / 1.1 | 112 / 2.4 | 62 / 4.7 |
| topuz | 20 | 18 | 0 / 0.0 | 2 / 1.1 | 18 / 2.4 |
| tuy_topuz | 21 | 17 | 1 / 0.7 | 2 / 1.1 | 18 / 2.4 |
| yan | 23 | 23 | 12 / 1.9 | 2 / 1.9 | 19 / 3.2 |
| yildirim | 24 | 23 | 12 / 2.3 | 2 / 1.7 | 20 / 3.0 |
| afro | 133 | 19 | 17 / 6.3 | 107 / 4.6 | 34 / 5.1 |
| uzay | 29 | 18 | 2 / 3.1 | 9 / 5.1 | 18 / 2.6 |
| pompadur | 61 | 21 | 4 / 3.1 | 28 / 2.8 | 31 / 4.5 |
| ananas | 24 | 18 | 2 / 1.4 | 4 / 1.1 | 18 / 2.4 |
| ruzgar | 106 | 19 | 4 / 4.1 | 69 / 6.6 | 53 / 8.8 |
| alev | 94 | 18 | 3 / 1.9 | 81 / 5.6 | 13 / 3.4 |

## Oyundaki yer (22 Ara, ekran turu r515 ve r522)

Oyunun saç çerçevesi (bas/goz işaretleri) başın gerçek yerine göre birkaç mm geride ve hafif eğik kuruluyor; önizlemede bu fark yok. İnce
saçlarda alından ten çıktı. `PlayerView.SacOturt` farkı kafa bandı ağından ölçer (`s_beden.bytes` içindeki bant ortası) ve saçı başa oturtur;
`kabuk` alın üstünde en az ~7 mm kalınlık bırakır. Ekran turu raporunda `saç yeri … eğim …` bu farktır. Şapkalar da aynı yere ve
eğime oturur; yüz eşyaları eski çerçevede kalır, yerleri orada elle ayarlandı. Saçların oyun kareleri: `ekran/kisa-sac-*` dalı (ön, yan, arka, bant, şapka, maç).

## Şapkanın saça oturması (22 Ara)

Şapkalar tepesi .95'te olan eski başa göre çizilmişti, Sprint'in tepesi .72. `Game/SapkaOturus.cs` (ölçümde `sapka.py`) şapkayı takılı saçın
yüksekliğine indirir: saçın ve başın üstten yükseklik haritası (`SacAg.Izgara`), şapka başına bir satır (halka, çift nokta, hava, sabit pay).
Yeni şapkaya tabloda satır aç; satırı olmayan şapka çizildiği yükseklikte kalır (kep, bere, miğferler). Omza inen başlıklar
(`DIK`: Kırmızı başlık, Hayalet, Balkabağı) başın eğimiyle dönmez, dik durur.
