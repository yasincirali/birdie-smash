# Oyun sesleri

Maç sesleri `unity/BirdieSmash/Assets/Resources/ses/` altında; `vurus_uret.py` hepsini açık lisanslı gerçek kayıtlardan keser (2026-12-27, yasin:
"freesounddan vuruş efektleri ve sfx efekleri arayabilir misin vuruşlarda kayıt kalite farklarımız var gibi"). Yapılan iş kesme, süzme, tonu ortak
eğriye yaklaştırma, sönüm, perde ve düzey; kodla üretilen ses eklenmez. Menü müziği (`muzik_dongu.py`) ve düğme sesleri (`ui_ses_ac.sh`) ayrıdır.

## Kaynaklar ve lisanslar

Her kaydın lisansı kendi Freesound sayfasından 2026-12-27'de okundu. CC0 hiçbir şey istemez; CC BY 4.0 sahibinin adını ister (Ayarlar > Lisanslar,
`Resources/lisanslar.txt`). İkisi de ticari kullanıma ve herkese açık depoya izin verir. CC BY-NC ve tek başına dağıtımı yasaklayan lisanslar kullanılmaz.

| Kayıt | Sahibi | Lisans | Oyunda nerede |
|---|---|---|---|
| [Badminton.wav](https://freesound.org/people/13FPanska_Marval_Lukas/sounds/379325/) (379325) | 13FPanska_Marval_Lukas | CC0 | smaç, sıçrayarak smaç, clear, drive, drop, servis |
| [13_Badminton-01.wav](https://freesound.org/people/16GStepankovaS/sounds/499399/) (499399) | 16GStepankovaS | CC0 | smaç, sıçrayarak smaç, clear, drive, drop, servis |
| [01_Badminton-6.wav](https://freesound.org/people/16HPanskaResatko_Matej/sounds/497962/) (497962) | 16HPanskaResatko_Matej | CC0 | smaç, drive, servis, sıyırma |
| [Badminton.wav](https://freesound.org/people/PerMagnusLindborg/sounds/324244/) (324244) | PerMagnusLindborg | CC0 | smaç, drive |
| [Badminton hit.WAV](https://freesound.org/people/14FPanskaBubik_Lukas/sounds/418533/) (418533) | 14FPanskaBubik_Lukas | CC0 | clear, sıyırma |
| [Fighting Whoosh 3.wav](https://freesound.org/people/studiobonk/sounds/648518/) (648518) | studiobonk | CC BY 4.0 | boşa sallama, savurma, tekrar geçişi (badminton raketi) |
| [cork_drops.wav](https://freesound.org/people/DirectD3D/sounds/555240/) (555240) | DirectD3D | CC0 | tüy topun yere düşüşü (masaya düşen mantar, küçük sekmeleriyle) |
| [Net Impact Tennis Ball Smacks Bounces](https://freesound.org/people/amsaenz03/sounds/788265/) (788265) | amsaenz03 | CC0 | file, file bandı (fileye vuran tenis topu, inceltildi) |
| [sneaker_skid.wav](https://freesound.org/people/shakaharu/sounds/68247/) (68247) | shakaharu | CC0 | ayakkabı gıcırtısı |
| [Wooden Floor Body Slams](https://freesound.org/people/Project_Trident/sounds/128103/) (128103) | Project_Trident | CC0 | balıklamada düşen gövde, smaçın alt gövdesi |
| [small_clapping_01.wav](https://freesound.org/people/joedeshon/sounds/367958/) (367958) | joedeshon | CC BY 4.0 | alkış |
| [Crowd Cheering - Strong Cheering and Soft Rhythmic Cheering.](https://freesound.org/people/GregorQuendel/sounds/481780/) (481780) | GregorQuendel | CC BY 4.0 | coşku |
| [CRWDReac_Crowd Gasping In Surprise, Voiced 02_ShaneVincent_G](https://freesound.org/people/ShangusBurger/sounds/764320/) (764320) | ShangusBurger | CC0 | seyircinin nefesi |
| [Small crowd reactions](https://freesound.org/people/IENBA/sounds/488472/) (488472) | IENBA | CC0 | seyircinin nefesi |
| [VCSL](https://github.com/sgossner/VCSL) (7f9e4b5), vibrafon, sert tokmak | Versilian Studios | CC0 | maç içi işaretler (mükemmel, akış, görev, sayı) |

Temiz kaydı bulunamayanlar: parkeye düşen tüy top ve tüy topla vurulan file. En yakın gerçek kayıtlar kullanıldı (düşen şişe mantarı, fileye vuran top).

## Yeniden üretme

`python3 tool/ses/vurus_indir.py <klasör>`, sonra `python3 tool/ses/vurus_uret.py <klasör>`; tek küme için sonuna adını yaz (numpy, scipy, soundfile).
Çıktı her klibin algılanan gücünü ve tepesini yazar; `!!` hedefi tutmayan kliptir. Bir kümeye en çok 8 klip (`Sfx.Kayit`).
