// Kodlu oda (UGS Relay) bölümü (2026-11-27, yasin TestFlight'ta: "invite kısmında sadece kodla invite edilebilsin, tüm isim çok
// uzun; davet edince oyna adımına geçilemiyor, karşıya tekrar davet butonu çıkıyor, sonsuz döngü, maça geçemiyorum, eklediğim
// arkadaşı göremiyorum"). Kök neden: ad kodlu arkadaş + yalnız mesaj akışında davetin ulaşacağı bir maç taşıması yoktu ve alıcıda
// "Katıl" yerine yine "Davet et" çıkıyordu. Arkadaş ekleme/davet iletisi bu yüzden kalktı; yerine tek ve kısa yol: biri oda kurar,
// 6 haneli kodu (Paylaş ile) gönderir, öbürü kodu yazar, iki telefon aynı Relay'e bağlanır ve maç Game Center yoluyla aynı
// Oturum katmanından başlar. Game Center bölümleri (liste, davet, "Rastgele rakip bul") aynen kalır; UGS kurulamazsa bölüm tek
// cümle söyler (kartsız çalışıyoruz: kota bitince burası durur, Game Center sürer). Kod yazılırken bölüm yeniden kurulmaz.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // 2026-12-27: sayfanın görünüşü SalonEkran.cs'te; burada durum yoklama, sıralama yükleme, oda kurma ve katılma kalır.
        VisualElement ugsKab; string ugsGirdi = ""; int ugsGorulen = -1; bool ugsYaziyor;
        static int UgsSurum() { return Ugs.surum + UgsAg.surum + UgsEsles.surum; }
        // 2026-11-28 inceleme (fikir 07:06 #1): dereceli arama her 2 sn UgsEsles.surum'u yalnız sayaç için artırıyor; bölüm baştan
        // kurulunca İptal parmağın altında yeniden doğup dokunuş kayboluyordu. Yapı anahtarı sayacı saymaz: aramada yalnız bu
        // değişmediyse sayaç etiketinin metni yerinde güncellenir (tek string), öğe ayrılmaz.
        // BOT_SN: arama bu kadar sürünce "Botla oyna" görünür (yapı bir kez değişir, sayfa yeniden kurulur; 2026-12-14).
        const int BOT_SN = 20;
        static int UgsYapi() { return Ugs.surum + UgsAg.surum + (int)UgsEsles.hal * 100003 + (UgsEsles.Araniyor && UgsEsles.saniye >= BOT_SN ? 7 : 0); }
        Label ugsSayac; int ugsYapiGorulen = -1, ugsSayacSn = -1;
        List<UgsSira.Satir> ugsListe; bool ugsListeYukleniyor, ugsListeYok;

        void UgsYenile()
        {
            if (UgsEsles.Araniyor && ugsSayac != null && ugsSayac.panel != null && UgsYapi() == ugsYapiGorulen)
            {
                ugsGorulen = UgsSurum();
                if (ugsSayacSn != UgsEsles.saniye) { ugsSayacSn = UgsEsles.saniye; ugsSayac.text = UgsSayacMetni(); if (slHalka != null) slHalka.MarkDirtyRepaint(); }
                return;
            }
            SalonYenile();
        }
        static string UgsSayacMetni() { return UgsEsles.saniye / 60 + ":" + (UgsEsles.saniye % 60).ToString("00"); }

        // Sıralama sekme açılınca bir kez yüklenir; sayfa her açılışta tazeler (ArkadasAc ugsListe'yi sıfırlar).
        async void UgsListeYukle()
        {
            ugsListeYukleniyor = true; ugsListeYok = false;
            var l = await UgsSira.Getir(); ugsListe = l; ugsListeYok = l == null; ugsListeYukleniyor = false;
            if (ugsKab != null && ugsKab.panel != null && onlineSekme == 0 && !UgsEsles.Araniyor && !slBulundu) SalonYenile();
        }
        async void UgsOdaKur() { Online.Kapat(); await UgsAg.OdaKur(); if (ugsKab != null && ugsKab.panel != null && !slBulundu) SalonYenile(); }
        async void UgsKatil() { string g = ugsGirdi; Online.Kapat(); await UgsAg.Katil(g); if (ugsKab != null && ugsKab.panel != null && !slBulundu) SalonYenile(); }
    }
}
