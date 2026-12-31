# Servis animasyonu

Kaynak: yasin, 31 Aralık 2026, servis yönergesi. Bu belge servisin nasıl kurulduğunu, neyin kural neyin ayar olduğunu ve nasıl denendiğini anlatır.

## Tek plan (`Core/ServisPlan.cs`)

Servis başlarken topun çıkış hızı `Shuttle.Aim` ile bir kez hesaplanır. Salınım, raketin yüzü, topun bırakılması ve uçuş aynı plandan okur. Hesabın girdileri ve sırası eskisiyle aynıdır: uçuş, iniş, denge, bot, kayıt ve çevrimiçi paketler değişmez.

- **Görünen temas yeri:** kural bütün servisleri gövdenin .45 m önünden çıkarır (denge ve çevrimiçi maç bunu okur). Oyuncak oranında bu noktaya düz yüzle yetişilmiyor. Bu yüzden top *çizimde* raketin yetiştiği yerden çıkar, kayma kısa ve flick'te .3, uzunda .7 sn içinde söner (`Shuttle.Gor`). File üstünde fizik ve çizim payı ayrı ölçülür.
- **Dönüklük (`fark`):** kaydırılan hedef kutunun ortasından ne kadar ayrıysa gövde ve temas yeri ayaklar yerindeyken o kadar döner. Kol açısı bu yüzden her hedefte aynıdır.

## Kol (`Game/PlayerViewServisKol.cs`)

1. **Temas pozu kapalı çözüm:** tel merkezi mantarın gerisinde, tel yüzü görünen çıkış yönüne dik. El bu raketten ve tutuştan bulunur, kol iki kemik IK ile gider.
2. **Backhand (kısa, flick):** raket temastan geriye sarılır. Hazırlık ve geri çekiş ikisinde kare kare aynıdır (aynı klip, aynı yüz dikliği); fark yalnız son .13 saniyededir. Takipte kol göğse göre yerinde kalır. Raket eli göğsün önünde, dirsek omuz hizasında ve dışarıda, raket başı aşağı ve boştaki ele doğru eğik (yaklaşık 40°); top gövdenin önünde, iki omuz arasında karşılanır.
3. **Forehand uzun:** altı anahtar poz (`SV_*`) arasında Catmull–Rom; temastaki hız topun çıkış yönündedir. 0. anahtar kısa servis bekleyişinin kendisidir. Raket oradan bacakların önünden alçak bir sarkaçla raket yanına ve geriye gider; top önünden çekildikten sonra (`ST_GEC*`) raket yanına geçer: raket boştaki eli, topu ve bedeni kesmez.
4. **Tutuş (`Tutus`):** sap avuçta çapraz, parmaklar sapa teğet. Backhand'de baş parmak arka yüzde, forehand'de V. Ölçüler modelden bir kez okunur. El sapta servise göre durur (`SK_UZB`, `SK_UZF`): kısa ve kısa uzun serviste sapın içinde, şafta yakın; uzun ve uzun kısa serviste dibe yakın, ralliyle aynı yerde. İkisinin arası 12 cm (sargı 35 cm). Kaynak yönü söyler, sayı vermez (The Badminton Bible, Changing the grip length): bu iki sayı ayar değeridir. Beklerken el kısa servis tutuşundadır, uzun servis seçilince `SK_TUT` sn'de dibe kayar; sonra ralli tutuşuna `SK_CIK` sn'de geçer.
5. **Bedene göre yer (`ServisBeden`, `ServisPlan.Beden`, `TopTutma`):** figürün yarı omuz genişliği, omuz yüksekliği, kol boyu ve göğüs derinliği duruşta bir kez ölçülür. Topun elde durduğu yer ve temas yeri bu ölçülerden çıkar (uzun serviste raket sapın dibinden tutulduğu için uzaklığın çoğu raketin sabit payıdır: `FH_*` m); boştaki dirsek bükülü kalır. Kaydırılan yön seçilince temas yeri gövdeyle birlikte döner (`TemasSimdi`), el tek karede atlamaz. El topu bırakmadan hemen önce topa gideceği yatay hızı verir (`Atis`); bırakılan topa yalnız yerçekimi etki eder. Raketin eli kafasından 1 m uzakta, kol ise .51 m: yer sabit verilince top iki kol boyu yana kaçıyordu.
6. **Omuz (`ServisOmuz`):** leğen kayar, omuz topa göre aynı yere gelir; on bir beden yakın kol açısıyla vurur.
7. **Uzun kısa (`ServisPlan.KISA_FH`, forehand kısa):** uzun servisle aynı hazırlık ve aynı süre; gövde son .18 sn'de ayrılır, savurma son .055 sn'de yavaşlar. Oyunda kapalı. Yalnız laboratuvar ve ölçüm açar; ayarda yeri yok.

## Vuruştan sonra (`Game/PlayerViewServisDonus.cs`)

Kural servisçiyi temasın hemen ardından tabana koşturur (.45 sn'de 1,3 m). Figür o sırada raketi hâlâ savurduğu için ayakları yerde sürükleniyordu. Şimdi figür .18 sn yerinde bitirir, sonra kuraldaki yerine kendi adımlarıyla döner: adım klibi figürün kendi yolundan hesaplanır (`Match.AyakIsi`), rakip vurunca hızlanır, kendi vuruşunda kuralın yerindedir. Kuraldaki yer, hız ve menzil aynıdır.

Kare başına ayırma yok. Kod serviste değilken çalışmaz.

## Kural, ölçüm, ayar

| Ne | Değer | Kaynak |
|---|---|---|
| Topun tamamı temasta 1,15 m altında | gerçek boy en çok .72 / .72 / .81 m, çizilen boy en çok .85 / .85 / .93 m | kural, BWF 9.1.6 |
| İki ayak vuruşa kadar yerde ve sabit | kayma en çok 3 mm | kural, BWF 9.1.4 |
| Raket temasa kadar kesintisiz ileri | duraklama yok | kural, BWF 9.1.7 |
| Raket kafası hızı, kısa / flick | 6,2 / 13,7 m/sn | ölçüm: 6,2 ± .6 / 13,7 ± 1,2 (Chulalongkorn Univ. 2019, 14 oyuncu) |
| Dirsek, kısa / flick | 89–144° / 89–125° (ana karakterde 119° / 109°; kaynaktan daha bükülü) | ölçüm: 140 ± 10° / 149 ± 10° (aynı) |
| Dirsek, uzun | 106–160° (bedene ve hedefe göre) | ölçüm, zayıf: 148° (Hussain, 6 oyuncu) |
| Raket kafası hızı, uzun (17–18 m/sn); ön kol dönüşü; bilek açıları (en çok 34°) | ayar değeri | sayı veren kaynak bulunamadı |
| Topun elde yeri | belden aşağıda ya da belde, gövdenin önünde, dirsek bükülü | antrenör önerisi (Sikana, UVic); sayı vermezler, katsayılar ayardır |

## Deneme

- **Ölçüm testi:** `tool/unity_test/servis/servis_olc.sh` (Unity gerekmez; dotnet 8 ve numpy). 11 beden × iki el × üç servis × kutu × hedef × 30/60/90/120/değişken kare hızı × hareketi azalt = 5.292 servis, ayrıca aşağıdaki denetimler; yaklaşık 3 dakika. `kisa` CI'da koşar. Sınırlar: yüz 5°, mantar 5 mm, ayak 5 mm, kemik %0, tek temas, raket yerde ya da gövdede değil, kollar gövdeden geçmiyor.
- **İçten geçme:** `servis_olc.sh gir model=oyuncak tur=yuksek` (`RaketGir.cs`): sap dibi, sap, şaft, çerçeve ve tel bekleyişten ralliye dönüşe kadar her karede figürün kemiklere giydirilmiş ağıyla, topla ve zeminle karşılaştırılır; raket en çok 1 cm, ön kol 3,5 cm (yumurta ve kabuk gövdede 10 cm). Eski sürümde 198 servisin 59'unda raket boştaki ele ya da topa giriyordu.
- **Beklerken topun görünmesi:** `servis_olc.sh gorun model=panda` eldeki topun oyun kamerasında görünen payını ölçer (sağlakta sağ kutuda en az .6). İri başlı bedenlerde (panda, robot, kedi, tavşan, hamam böcekleri) el topu beklerken 12 cm açık tutar (`SB_DIS`), kaydırınca .12 sn'de vuruşun yerine getirir; bırakış ve vuruş aynı. Öbür kutuda bu bedenlerde top başın önünde kaldığı için görünmez (önceki sürümde de öyleydi).
- **Vuruş yeri:** ölçülen en çok .85 yarım omuz, dirsek omzun 10 cm ve daha üstünde. Kısa ve flick'te temas noktası, hedefe bakan çerçevede omuzların ortasından en çok yarım omuz genişliği kadar yanda; dirsek omzun en çok 5 cm altında.
- **Kayma ve tutuş:** `servis_olc.sh kayma|tutus|elyeri|ralli model=oyuncak`: vuruştan sonra ayak ve gövdenin gidişi; topun gövdeye göre yeri; elin saptaki yeri (sargının içinde, uzunda dibe yakın, karede en çok 2 cm kayma); bot maçında vuruş çevresindeki ayak kayması.
- **Görüntü:** `servis_resim.py <klasör> serit|aci tur=kisa`. Oyunun gerçek hareket kodunu sade bir çiziciyle çizer; **Unity çıktısı değildir.**
- **Laboratuvar:** Unity'de `Birdie Smash > Animation > Service Laboratory` (`Game/ServisLab.cs`). Karakter, el, servis, kutu, hedef, yön ve raket seçilir; kare kare, .1–1x; on kamera; iskelet, raket ekseni, tel normali, top yolu ve ayak yerleri. Yeşil geçerli, sarı uyarı, kırmızı geçersiz, camgöbeği fizik, turuncu animasyon. Yalnız Editor ve Development Build'de derlenir. Development Build'de `-bsservislab` ile açılır.

## Bilinen eksikler

- Telefonda ve Unity Profiler ile ölçülmedi. Laboratuvar derleniyor, Editor'de açılıp denenmedi.
- Tüycük'ün yumurta gövdesine ön kol uzun serviste vuruş anında en çok 10 cm girer (eskiden 23 cm); omzu gövdenin içindedir. Pandada 3, güçlü atlette 2 cm.
- Dev tüy kostümü gibi bütün gövdeyi saran eşyada kollar kostümün kabuğundan geçer (servise özgü değil). Pelerin, sırt ürünü ve şapkalı dokuz takım temiz.
- Uzun servisten sonraki ilk adımda arka ayak yerde en çok 25 cm sürünür (ana sürümde 81 cm).
- Uzun serviste top elden küçük bir atışla ayrılır ve düşerken yatayda 29–41 cm gider: raket kola göre uzun olduğu için el temas yerinin üstüne yetişmiyor. Yatay hız bırakışta süreklidir (sıçrama en çok .8 m/sn).
- Uzun kısa servis (kapalı) aynı hedefe atıldığında gövde uzun servisten 21° farklı döner; aldatma ancak aynı yöne bakınca kusursuzdur. Açılmadan önce düzeltilmeli.
- Raket kola göre uzun olduğu için top gövdeye gerçektekinden biraz uzaktır (omuzların ortasından 1,1–1,7 kol boyu).
- Çevrimiçi rakibin servis hazırlığı görünmez: haber vuruş anında gelir.
- Köprücük, ön kol burulma ve göz kemiği modellerde yok ya da kullanılmıyor.
