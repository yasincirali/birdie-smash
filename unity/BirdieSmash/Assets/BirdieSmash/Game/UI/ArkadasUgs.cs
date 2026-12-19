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

        // Bölüm, durum değişince (hazırlanıyor → kod hazır → bağlandı / hata) yalnız kendi kabını yeniden kurar; yoklama yalnız
        // tamsayı karşılaştırır (ayırma yok) ve sayfa kapanınca durur. Bağlandığında Online.Tik maçı kurar, sayfa zaten kapanır.
        void UgsBolumKur(VisualElement c)
        {
            if (!Ugs.Bayrak) return;
            var kab = ugsKab = new VisualElement(); c.Add(kab); UgsKur();
            IVisualElementScheduledItem iz = null;
            iz = kab.schedule.Execute(() => { if (kab.panel == null) { iz.Pause(); return; } if (ugsKab == kab && UgsSurum() != ugsGorulen && !ugsYaziyor) UgsYenile(); }).Every(400);
        }

        void UgsYenile()
        {
            if (UgsEsles.Araniyor && ugsSayac != null && ugsSayac.panel != null && UgsYapi() == ugsYapiGorulen)
            {
                ugsGorulen = UgsSurum();
                if (ugsSayacSn != UgsEsles.saniye) { ugsSayacSn = UgsEsles.saniye; ugsSayac.text = UgsSayacMetni(); }
                return;
            }
            UgsKur();
        }

        static string UgsSayacMetni() { return L.T("Rakip aranıyor… {0} sn", UgsEsles.saniye) + " " + L.T("Uygulamayı açık tut."); }

        // Alt eylem (Rakip bul / Oda kur) arama sürerken ya da oda açıkken gizlenir: o anda sayfanın işi İptal'dir.
        void UgsAltGoster()
        {
            if (onlineAlt == null) return;
            bool gizle = onlineSekme == 0 ? UgsEsles.Araniyor || UgsAg.Aktif : UgsAg.Aktif || UgsEsles.Araniyor;
            onlineAlt.style.display = gizle ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // 2026-11-28 (yasin: "anlaşılır olmalı"): bölüm sekmeye göre tek işi kurar. Dereceli: lig kartı, durum, sıralama (açılınca
        // kendiliğinden yüklenir; düğme yok). Oda: ne olduğunu söyleyen tek cümle, açık oda varsa büyük kod + gönder + iptal, yoksa
        // kod alanı + Katıl. Birincil eylemler sayfanın altındadır (ArkadasKur).
        void UgsKur()
        {
            if (ugsKab == null) return; ugsKab.Clear(); ugsGorulen = UgsSurum(); ugsYapiGorulen = UgsYapi(); ugsSayac = null;
            UgsAltGoster();
            if (onlineSekme == 0) UgsDereceliKur(); else UgsOdaKur2();
        }

        void UgsDereceliKur()
        {
            var lk = Kart("lig-kart"); lk.style.marginTop = 8; ugsKab.Add(lk);
            // 2026-12-03 (öneri sayfası 4QAdSsZvzRWJy8AcNncUaC): kart üç satır düz yazıydı. Solda kupa karosu; yerleşmemiş oyuncuda
            // "0/5" yazısının altında beş basamak (oynanan kadar dolu): kaç yerleşme maçı kaldığını şekil de söyler, sayı başlıkta
            // durur (yalnız renkle değil). Metinler aynı.
            var lu = new VisualElement(); lu.AddToClassList("lig-ust"); lu.pickingMode = PickingMode.Ignore; lk.Add(lu);
            // 2026-12-19 (gelişim belgesi madde 8): altı ligin hepsinde aynı kupa vardı; yerleşmiş oyuncuda ligin kendi amblemi (Game/LigAmblem,
            // lig yükseldikçe süs artar: renk tek başına anlam taşımaz). Yerleşmede kupa kalır (henüz lig yok).
            var lkp = new VisualElement(); lkp.AddToClassList("lig-kupa"); lkp.pickingMode = PickingMode.Ignore; lu.Add(lkp);
            if (Derece.Kupa >= 0) { var am = Ikon(LigAmblem.Doku(BirdieSmash.Core.Lig.LigNo(Derece.Kupa)), 40, Color.white); lkp.Add(am); } else lkp.Add(Ikon(Ikonlar.Kupa, 28, ALTIN));
            var ly = new VisualElement(); ly.AddToClassList("lig-yazilar"); ly.pickingMode = PickingMode.Ignore; lu.Add(ly);
            ly.Add(Yazi(L.T("Ligin"), 12, "soluk"));
            { var la = Yazi(Derece.LigAdi, 22, "kalin"); la.style.whiteSpace = WhiteSpace.Normal; ly.Add(la); }
            if (Derece.Kupa >= 0) ly.Add(Yazi(Derece.Kupa + " " + L.T("kupa"), 16, null));
            else
            {
                var lb = new VisualElement(); lb.AddToClassList("lig-basamaklar"); lb.pickingMode = PickingMode.Ignore; ly.Add(lb);
                for (int i = 0; i < BirdieSmash.Core.Lig.YERLESTIRME; i++) { var b = new VisualElement(); b.AddToClassList("lig-basamak"); if (i < Derece.Ben.mac) b.AddToClassList("lig-basamak--dolu"); lb.Add(b); }
            }
            // 2026-12-14 sezon (Core/Sezon): başlıkta kalan süre; geçen sezonun sonucu bir kez, sonra bu sezonun ödülü tek satır.
            ly.Add(Yazi(L.T("Sezon {0} · {1} kaldı", BirdieSmash.Core.Sezon.Gorunen(System.DateTime.UtcNow), Derece.SezonKalan()), 12, "soluk"));
            var ac = Bilgi(L.T("Puanına yakın biriyle 11 sayılık maç. Kazanınca kupa ve Tüy kazanırsın, kaybedince kupa gider. İlk 5 maç yerleşme.")); ac.style.marginTop = 6; lk.Add(ac);
            // 2026-12-14 bekleyen yenilgi (Derece.YarimNot): yarıda bırakılan maçın sonucu bir kez söylenir.
            string yn = Derece.YarimNot();
            if (yn != null) { var yb = Bilgi(yn); yb.style.marginTop = 6; lk.Add(yb); Derece.YarimNotGoruldu(); }
            string snLig; int snTuy;
            if (Derece.SezonNotu(out snLig, out snTuy))
            {
                var sn = Bilgi(snTuy > 0 ? L.T("Sezon bitti. En yüksek ligin {0} oldu: +{1} Tüy eklendi.", L.T(snLig), snTuy) : L.T("Yeni sezon başladı. Kupaların sezon sonunda azaldı, ligin tabanı korunur."));
                sn.style.marginTop = 6; lk.Add(sn); Derece.SezonNotuGoruldu();
            }
            else if (Derece.SezonOdulu > 0)
            {
                var so = Bilgi(L.T("Sezon sonu ödülün şu an {0} Tüy. Daha yüksek lige çıkarsan artar.", Derece.SezonOdulu)); so.style.marginTop = 6; lk.Add(so);
            }
            SezonKatlaDugme(lk, UgsKur);   // 2026-12-14 reklam paketi 3: sezon ödülünü bir kez katla (ReklamYerleri.cs)
            if (UgsAg.Aktif && !UgsEsles.Araniyor) { ugsKab.Add(Bilgi(L.T("Açık bir odan var. Dereceli aramak için Oda sekmesinden iptal et."))); }
            if (UgsEsles.Araniyor)
            {
                ugsSayacSn = UgsEsles.saniye; ugsSayac = Yazi(UgsSayacMetni(), 16, "kalin"); ugsSayac.style.whiteSpace = WhiteSpace.Normal; ugsSayac.style.marginTop = 10; ugsKab.Add(ugsSayac);
                var ia = Dugme(L.T("Aramayı iptal et"), () => { Online.Kapat(); UgsKur(); }, null, null, 14); ia.style.marginTop = 4; ugsKab.Add(ia);
                if (UgsEsles.saniye >= BOT_SN) BotTeklif(L.T("Beklemek istemezsen bota karşı oynayabilirsin. Kupa değişmez, Tüy ve XP kazanırsın."));
            }
            else if (UgsEsles.hal == UgsEsles.Hal.Bulunamadi)
            {
                ugsKab.Add(Bilgi(L.T("Şu an uygun rakip bulunamadı. Biraz sonra dene ya da Oda sekmesinden arkadaşınla oyna.")));
                BotTeklif(L.T("Ya da bota karşı oyna. Kupa değişmez, Tüy ve XP kazanırsın."));
            }
            else if (UgsEsles.hal == UgsEsles.Hal.Hata) ugsKab.Add(Bilgi(L.T("Dereceli arama şu an çalışmıyor. Arkadaşlar sekmesinden Game Center ile oynayabilirsin.")));

            ugsKab.Add(Grup(L.T("Sıralama · tüm oyuncular")));
            if (ugsListe == null && !ugsListeYukleniyor && !ugsListeYok) UgsListeYukle();
            if (ugsListeYukleniyor) ugsKab.Add(Bilgi(L.T("Sıralama yükleniyor…")));
            else if (ugsListe == null || ugsListeYok) ugsKab.Add(Bilgi(L.T("Sıralama henüz hazır değil.")));
            else if (ugsListe.Count == 0) ugsKab.Add(Bilgi(L.T("Henüz sıralamada kimse yok. İlk çevrimiçi maçını oyna.")));
            else foreach (var sr in ugsListe)
            {
                var rw = new VisualElement(); rw.AddToClassList("arkadas-satir"); rw.style.minHeight = 0f;
                var no = Yazi("#" + sr.sira, 12, "soluk"); no.style.width = 46f; no.style.flexShrink = 0f; rw.Add(no);
                var ad = Yazi(sr.ad + (sr.ben ? " · " + L.T("sen") : ""), 16, sr.ben ? "kalin" : null); ad.style.flexGrow = 1f; ad.style.flexShrink = 1f; ad.style.minWidth = 0f; rw.Add(ad);
                // 2026-12-19: kupanın solunda o kupanın lig amblemi (sıralamada kimin hangi ligde olduğu tek bakışta)
                var la = Ikon(LigAmblem.Doku(BirdieSmash.Core.Lig.LigNo(sr.kupa)), 22, Color.white); la.style.marginRight = 6; la.style.flexShrink = 0f; rw.Add(la);
                var kp = Yazi(sr.kupa.ToString(), 16, "kalin"); kp.style.flexShrink = 0f; rw.Add(kp);
                ugsKab.Add(rw);
            }
        }

        // Bot rakip teklifi (GameRoot.BotBaslat; 2026-12-14, profil değerlendirmesi C4): neyin değişmediği düğmenin üstünde yazılı.
        void BotTeklif(string aciklama)
        {
            var b = Bilgi(aciklama); b.style.marginTop = 10; ugsKab.Add(b);
            var d = Dugme(L.T("Botla oyna"), () => root.BotBaslat(), null, null, 14); d.style.marginTop = 4; ugsKab.Add(d);
        }

        void UgsOdaKur2()
        {
            // 2026-12-03 (öneri sayfası): iki satırlık açıklama yalnız oda açıkken/kurulurken durur; boş hâlde sayfa kendini anlatır
            // (kod kutuları, "ya da", alttaki "Oda kur") ve tek kısa satır kalır.
            bool odaBos = !UgsEsles.Araniyor && UgsAg.hal != UgsAg.Hal.Kuruyor && UgsAg.hal != UgsAg.Hal.Bekliyor && UgsAg.hal != UgsAg.Hal.Bagli;
            if (!odaBos) ugsKab.Add(Bilgi(L.T("Arkadaşınla özel maç: biri oda kurar ve 6 haneli kodu gönderir, öbürü kodu yazıp katılır. Kupa değişmez.")));
            if (UgsEsles.Araniyor) { ugsKab.Add(Bilgi(L.T("Dereceli arama sürüyor. Oda kurmak için Dereceli sekmesinden iptal et."))); return; }
            switch (UgsAg.hal)
            {
                case UgsAg.Hal.Kuruyor:
                    ugsKab.Add(Bilgi(L.T("Oda hazırlanıyor…"))); return;
                case UgsAg.Hal.Bekliyor:
                case UgsAg.Hal.Bagli:
                    var ok = Kart("oda-kart"); ok.style.marginTop = 8; ugsKab.Add(ok);
                    if (!string.IsNullOrEmpty(UgsAg.kod))
                    {
                        // Kurucu: büyük kod + paylaş + rakip bekleniyor. Katılan taraf (kod yok) yalnız "bağlanıyor…" görür.
                        string k = UgsAg.kod;
                        ok.Add(Yazi(L.T("Oda kodun"), 12, "soluk"));
                        var kod = Yazi(string.Join(" ", k.ToCharArray()), 28, "kalin"); kod.style.unityTextAlign = TextAnchor.MiddleCenter; kod.style.marginTop = 2; ok.Add(kod);
                        Erisim.Etiket(kod, L.T("Oda kodun: {0}", string.Join(" ", k.ToCharArray())), "metin");
                        if (Yerel.PaylasVar)
                        {
                            var pd = Dugme(L.T("Kodu gönder"), () => Yerel.Paylas(L.T("Birdie Smash'te maça gel! Kod: {0}", k)), null, null, 16); pd.style.marginTop = 8; ok.Add(pd);
                            Erisim.Etiket(pd, L.T("Oda kodunu gönder"), "dugme");
                        }
                        ok.Add(Bilgi(L.T("Arkadaşın bu kodu yazınca maç başlar. Uygulamayı açık tut.")));
                    }
                    else ok.Add(Bilgi(L.T("Odaya bağlanıyor…")));
                    var ip = Dugme(L.T("Odayı kapat"), () => { Online.Kapat(); UgsKur(); }, null, null, 14); ip.style.marginTop = 6; ugsKab.Add(ip);
                    return;
            }
            ugsKab.Add(Grup(L.T("Arkadaşının kodunu yaz")));
            // 2026-11-30 (yasin, cihaz görseli: "Join butonu sığmamış, bu tarz sorunların hiç olmaması lazım"): Katıl alanın yanında
            // içerik sütununun dışına taşıp kesiliyordu. 2026-12-03 (öneri sayfası): kod tek satırlık alan yerine altı kutu (kaç hane
            // kaldığı görünür, sıradaki kutu beyaz çerçeveli), Katıl altında tam genişlik ve altı hane dolunca canlanır; yan yana
            // sığma sorunu kalmaz. Gerçek giriş yine aynı TextField: kutuların üstünde görünmez durur (klavye, yapıştırma, erişim
            // etiketi onda), kutular yalnız değeri gösterir. Yeniden kurulum yok: yazarken yalnız altı etiketin metni değişir.
            var sat = new VisualElement(); sat.AddToClassList("oda-kod"); ugsKab.Add(sat);
            var kutu = new VisualElement[6]; var hane = new Label[6];
            for (int i = 0; i < 6; i++)
            {
                var kt = new VisualElement(); kt.AddToClassList("oda-kutu"); if (i == 5) kt.AddToClassList("oda-kutu--son"); kt.pickingMode = PickingMode.Ignore;
                var hn = Yazi("", 22, "kalin"); hn.pickingMode = PickingMode.Ignore; kt.Add(hn); kutu[i] = kt; hane[i] = hn; sat.Add(kt);
            }
            var tf = new TextField { value = ugsGirdi, maxLength = 6 }; tf.AddToClassList("ad-alan");
            Erisim.Etiket(tf, L.T("Arkadaşının oda kodu"), "metin_alani", false, false, ugsGirdi); sat.Add(tf);
            var kd = Dugme(L.T("Katıl"), UgsKatil, null, null, 16);
            ugsYaziyor = false;
            System.Action yaz = () =>
            {
                string g = (tf.value ?? "").Trim(); int n = Mathf.Min(g.Length, 6);
                for (int i = 0; i < 6; i++)
                {
                    hane[i].text = i < n ? char.ToUpperInvariant(g[i]).ToString() : "";
                    if (i == n && ugsYaziyor) kutu[i].AddToClassList("oda-kutu--sira"); else kutu[i].RemoveFromClassList("oda-kutu--sira");
                }
                bool tam = n >= 6; kd.SetEnabled(tam); kd.style.opacity = tam ? 1f : .5f;
            };
            tf.RegisterValueChangedCallback(e => { ugsGirdi = e.newValue; yaz(); });
            tf.RegisterCallback<FocusInEvent>(e => { ugsYaziyor = true; yaz(); }); tf.RegisterCallback<FocusOutEvent>(e => { ugsYaziyor = false; yaz(); });
            ugsKab.Add(kd); yaz();
            Erisim.Etiket(kd, L.T("Koda katıl"), "dugme");
            if (UgsAg.hal == UgsAg.Hal.Hata)
                ugsKab.Add(Bilgi(UgsAg.kodYanlis ? L.T("Bu kodla oda bulunamadı. Kodu kontrol et ya da arkadaşından yenisini iste.")
                                                 : L.T("Çevrimiçi oda şu an kurulamadı. Arkadaşlar sekmesinden Game Center ile çağırabilirsin.")));
            var yd = new VisualElement(); yd.AddToClassList("oda-yada"); yd.pickingMode = PickingMode.Ignore; ugsKab.Add(yd);
            { var c1 = new VisualElement(); c1.AddToClassList("oda-yada-cizgi"); yd.Add(c1); yd.Add(Yazi(L.T("ya da"), 12, "soluk")); var c2 = new VisualElement(); c2.AddToClassList("oda-yada-cizgi"); yd.Add(c2); }
            { var oz = Bilgi(L.T("Özel maç, kupa değişmez.")); oz.style.unityTextAlign = TextAnchor.MiddleCenter; oz.style.marginTop = 6; ugsKab.Add(oz); }
        }

        // Sıralama sekme açılınca bir kez yüklenir; sayfa her açılışta tazeler (ArkadasAc ugsListe'yi sıfırlar).
        async void UgsListeYukle()
        {
            ugsListeYukleniyor = true; ugsListeYok = false;
            var l = await UgsSira.Getir(); ugsListe = l; ugsListeYok = l == null; ugsListeYukleniyor = false;
            if (ugsKab != null && ugsKab.panel != null && onlineSekme == 0) UgsKur();
        }
        async void UgsOdaKur() { Online.Kapat(); await UgsAg.OdaKur(); if (ugsKab != null && ugsKab.panel != null) UgsKur(); }
        async void UgsKatil() { string g = ugsGirdi; Online.Kapat(); await UgsAg.Katil(g); if (ugsKab != null && ugsKab.panel != null) UgsKur(); }
    }
}
