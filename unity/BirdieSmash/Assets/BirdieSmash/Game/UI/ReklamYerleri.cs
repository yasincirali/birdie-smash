// İsteğe bağlı ödüllü reklam yerleri (2026-12-14, yasin: "oyun deneyimini baltalamayan reklam", rapor
// /mnt/project-files/birdie/reklam_onerileri.md, paket 1+2+3+5). Kural Core/OdulluReklam (Yer.Hediye, Yer.Deneme, Yer.Sezon):
// ilk 3 galibiyetten sonra, ortak günlük tavan 10 izleme, reklam yalnız oyuncu düğmeye basınca açılır. Reklam yüklü değilse
// düğme hiç çizilmez (boş bekleme yok). Yarıda kapanan reklam ödül vermez, sayaç yanmaz.
//  - Günlük hediye (Oyna, seviye satırının üstünde tek satır): her gün HEDIYE_TUY bedava (2026-12-19: o da şeride uçar), sonra bir kez "Bir hediye daha"
//    (HEDIYE_REKLAM_TUY, reklamla). Seri yok, kaçırınca kayıp yok.
//  - Kostüm denemesi (Dolap'ın deneme kartı): alınabilir (Tüy ile satılan) bir kozmetiği bir sonraki maçta giy (Ayar.DenemeGiy).
//    Ayakkabı (güç verir), tip (model değiştirir) ve özel eşyalar dışında. Günde DENEME_GUNLUK.
//  - Sezon katlama (Çevrimiçi › lig kartı): sezon sonu Tüy ödülü bir kez daha (Derece.SezonKatlaTuy).
//  - 2026-12-24 (yasin: "Hepsini hazırla", "Maks reklam gösterimi ama oyuncuyu da rahatsız etmeyecek şekilde"; rapor
//    https://claude.ai/artifact/SuP7YpdtdkZeqRhCQ5XnQH): Dükkân'da "Bedava Tüy" kartı (DUKKAN_TUY, günde DUKKAN_GUNLUK), hedef eşyaya
//    az kalınca "Eksiği tamamla" (Dükkân'ın hedef satırı ve Dolap'taki hedef düğmesi, EKSIK_TUY), seviye ödülünü katlama (seviye anı
//    ve Seviye yolu) ve set ödülünü katlama (Profil › Koleksiyon). Katlamalar Core/ReklamKatla kaydında alınana kadar bekler.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        bool rekAcik;   // bir reklam açılırken ikinci basış yok

        bool YerUygun(OdulluReklam.Yer yer, OdulluReklam.Durum d, string gun)
        {
            bool ok = OdulluReklam.Uygun(yer, d, gun, Ayar.wins, 0, false, false, ReklamSdk.OdulluHazir);
            if (!ok && !ReklamSdk.OdulluHazir) ReklamSdk.OdulluHazirla();   // menüde de yüklensin (60 sn kuralı SDK'da)
            if (ok && !rekAcik) TeklifOlc(yer);
            return ok && !rekAcik;
        }
        // Ölçüm (2026-12-14): menü yerinin teklifi göründü. Sayfa sık yeniden kurulur; aynı yer 60 sn içinde bir kez sayılır.
        static readonly System.Collections.Generic.Dictionary<OdulluReklam.Yer, float> teklifT = new System.Collections.Generic.Dictionary<OdulluReklam.Yer, float>();
        static void TeklifOlc(OdulluReklam.Yer yer)
        {
            float t; float simdi = Time.realtimeSinceStartup;
            if (teklifT.TryGetValue(yer, out t) && simdi - t < 60) return;
            teklifT[yer] = simdi; Olcum.Reklam(Olcum.YerAdi(yer), Olcum.R_TEKLIF);
        }

        // Reklamı açar; izlenirse ver() çalışır (ana iş parçacığında, MobileAds.RaiseAdEventsOnUnityMainThread). sonra() her durumda.
        void RekGoster(Action ver, Action sonra, OdulluReklam.Yer yer)
        {
            if (rekAcik) return; rekAcik = true; Tik();
            string yad = Olcum.YerAdi(yer); Olcum.Reklam(yad, Olcum.R_DOKUNULDU);   // açıldı / tamamlandı / yarıda: ReklamSdk.OdulluGoster
            ReklamSdk.OdulluGoster(k =>
            {
                rekAcik = false;
                if (k) { ver(); Yerel.Hap("tick"); if (root.sfx != null) root.sfx.UiSes("odul"); root.ReklamKaydiErtele(); }
                if (sonra != null) sonra();
            }, yad);
        }

        // 2026-12-17 (yasin: "Reklamdan kazandığı tutarı ayrıca görebilmeli, reklam bitince o da tüy paralarına uçuşmalı"):
        // menüde reklamla gelen Tüy, reklam kapanınca teklif satırından/düğmesinden üst şeritteki Tüy hapına uçar ve sayı
        // sayarak artar (dükkân alımıyla aynı TuyUcur). Satır kendi "+N"ini zaten gösteriyor. Gösterilen değer burada
        // güncellenir ki şerit yeniden kurulunca OdulAnlari aynı artışı ikinci kez uçurmasın. Hareketi azaltta yalnız sayı yazılır.
        void RekTuyUcur(int once, VisualElement kaynak)
        {
            int hedef = Ayar.gear.eko.tuy; gosterilenTuy = hedef;
            var tuy = ustTuy; var tz = ustTz; if (tz == null || tz.panel == null || tuy == null) { ustKirli = true; return; }
            if (Ayar.reduce || root.ekran != Ekran.Menu || hedef <= once) { tz.text = Sayi(hedef); return; }
            tz.text = Sayi(once);
            Rect? sb = null; if (kaynak != null && kaynak.panel != null) sb = kaynak.worldBound;   // sayfa ver()'den sonra yeniden kurulur, yer şimdi alınır
            tz.schedule.Execute(() => TuyUcur(tuy, tz, once, hedef, null, sb)).StartingIn(250);
        }

        // ---- günlük hediye ----
        VisualElement HediyeSatir(VisualElement k)
        {
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun(); int a = OdulluReklam.HediyeAsama(d, gun);
            if (a >= 2 || a == 1 && !YerUygun(OdulluReklam.Yer.Hediye, d, gun)) return null;
            int adet = d.HediyeSayi(gun), t = a == 0 ? OdulluReklam.HEDIYE_TUY * adet : OdulluReklam.HEDIYE_REKLAM_TUY;   // 2026-12-31: bekleyen hediyeler tek dokunuşta
            string bas = a == 0 ? L.T("Günlük hediye") : L.T("Bir hediye daha"), alt = a == 0 ? L.T(adet > 1 ? "Bekleyen hediyelerin hazır, dokun al" : "Bugünkü hediyen hazır, dokun al") : L.T("Reklam izle, al");
            var r = new VisualElement(); r.AddToClassList("sv-hedef");
            var sol = new VisualElement(); sol.AddToClassList("sv-hedef-sol"); sol.pickingMode = PickingMode.Ignore; r.Add(sol);
            sol.Add(Yazi(bas, 14, "kalin")); sol.Add(Yazi(alt, 12, "soluk"));
            var sag = new VisualElement(); sag.AddToClassList("sv-hedef-sag"); sag.pickingMode = PickingMode.Ignore; r.Add(sag);
            sag.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); sag.Add(Yazi("+" + t, 16, "rakam"));
            r.AddToClassList("basilir"); if (a == 0) r.AddToClassList(SES_ODUL);
            r.AddManipulator(new Clickable(() =>
            {
                var d2 = GameRoot.RekDurum(); string g2 = GameRoot.RekGun();
                if (a == 0)
                {
                    t = OdulluReklam.HEDIYE_TUY * d2.HediyeSayi(g2); if (!OdulluReklam.HediyeAl(d2, g2)) return;
                    // 2026-12-19 (yasin: gelişim listesi #2): bedava hediye yalnız ses çalıyordu, üst şerit eski Tüy'de kalıyordu
                    // (OynaKur yalnız sayfayı kurar, şeridi değil). Reklamlı hediyeyle aynı uçuş: satırdan şeride, sayarak.
                    int once0 = Ayar.gear.eko.tuy;
                    GameRoot.RekYaz(d2); Ayar.gear.ReklamOduluSabit(t); RekTuyUcur(once0, r); Olcum.Kaydet(Olcum.OYUN, "gunluk_hediye_alindi", "tuy", t); HazirYenile(); Tik(); Yerel.Hap("tick"); if (root.sfx != null) root.sfx.UiSes("odul"); root.ReklamKaydiErtele();
                    k.schedule.Execute(() => OynaKur(k)); return;
                }
                RekGoster(() =>
                {
                    var d3 = GameRoot.RekDurum(); string g3 = GameRoot.RekGun(); if (OdulluReklam.HediyeAsama(d3, g3) != 1) return;
                    OdulluReklam.Izlendi(d3, g3, OdulluReklam.Yer.Hediye); GameRoot.RekYaz(d3);
                    int once = Ayar.gear.eko.tuy; Ayar.gear.ReklamOduluSabit(t); RekTuyUcur(once, r);
                }, () => k.schedule.Execute(() => OynaKur(k)), OdulluReklam.Yer.Hediye);
            }));
            Erisim.Etiket(r, bas + ", " + L.T("+{0} Tüy", t) + (a == 1 ? ", " + L.T("Reklam izle, al") : ""), "dugme");
            return r;
        }

        // ---- kostüm denemesi (Dolap deneme kartı) ----
        static bool DenemeOlur(string kat) { return kat != "ayakkabi" && kat != Kozmetik.TIP && Array.IndexOf(Kozmetik.KAT, kat) >= 0; }
        void ReklamDenemeDugme(VisualElement kart, string kat, string id, ModelDurum du)
        {
            if (gez.sekme != Sekme.Soyunma || du != ModelDurum.Alinir || !DenemeOlur(kat)) return;
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun();
            if (!YerUygun(OdulluReklam.Yer.Deneme, d, gun)) return;
            kart.Add(Dugme(L.T("Bir maç giy · reklam izle"), () => RekGoster(() =>
            {
                var d2 = GameRoot.RekDurum(); string g2 = GameRoot.RekGun();
                OdulluReklam.Izlendi(d2, g2, OdulluReklam.Yer.Deneme); GameRoot.RekYaz(d2);
                Ayar.DenemeGiy(kat, id); var vt = root.vitrin; if (vt != null) { vt.DeneYaz(kat, null); vt.Yenile(); }
                root.GorunumDegisti(); kirli[(int)Sekme.Profil] = true;
            }, () => SoyunmaGovdeKur(true), OdulluReklam.Yer.Deneme), null, L.T("Sonraki maçında giyersin, sonra eski seçimin döner"), 14));
        }

        // ---- sezon ödülünü katla (Çevrimiçi › lig kartı) ----
        void SezonKatlaDugme(VisualElement c, Action yenile)
        {
            int t = Derece.SezonKatlaTuy; if (t <= 0) return;
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun();
            if (!YerUygun(OdulluReklam.Yer.Sezon, d, gun)) return;
            VisualElement b = null;
            b = Dugme(L.T("+{0} Tüy · reklam izle", t), () => RekGoster(() =>
            {
                int t2 = Derece.SezonKatlaTuy; if (t2 <= 0) return;
                var d2 = GameRoot.RekDurum(); OdulluReklam.Izlendi(d2, GameRoot.RekGun(), OdulluReklam.Yer.Sezon); GameRoot.RekYaz(d2);
                Derece.SezonKatlandi(); int once = Ayar.gear.eko.tuy; Ayar.gear.ReklamOduluSabit(t2); RekTuyUcur(once, b);
            }, yenile, OdulluReklam.Yer.Sezon), null, L.T("Sezon ödülünü bir kez daha al"), 14);
            b.style.marginTop = 8; c.Add(b);
        }

        // ---- Dükkân "Bedava Tüy" (Tüy dükkânı, paketlerin üstünde) ----
        // Reklamsız kartıyla aynı yerleşim (dukkan-rk: yazı solda, düğme sağda, dar ekranda düğme alta sarar); ucuz reklam kutusu
        // gibi durmasın diye ayrı renk, rozet, sayaç ve "BEDAVA" büyük yazısı yok. İzlenince Tüy cüzdan kartındaki sayıya uçar
        // (paket alımıyla aynı yol: dukkanUcusOnce), not satırı "Reklam ödülü: +25 Tüy" der.
        void DukkanReklamKart(VisualElement c)
        {
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun();
            if (!YerUygun(OdulluReklam.Yer.Dukkan, d, gun)) return;
            int t = OdulluReklam.DUKKAN_TUY;
            var k = Kart("dukkan-kart"); k.AddToClassList("dukkan-bedava"); c.Add(k);
            var sat = new VisualElement(); sat.AddToClassList("dukkan-rk"); k.Add(sat);
            var ry = new VisualElement(); ry.AddToClassList("dukkan-rk-yazi"); ry.pickingMode = PickingMode.Ignore; sat.Add(ry);
            var bs = Satir(null); bs.pickingMode = PickingMode.Ignore; bs.style.alignItems = Align.Center; ry.Add(bs);
            bs.Add(Ikon(Ikonlar.Tuy, 16, ALTIN)); { var by = Yazi(L.T("Bedava Tüy"), 16, "kalin"); by.style.marginLeft = 4; bs.Add(by); }
            { var a = Yazi(L.T("Kısa bir reklam izle, cüzdanına +{0} Tüy gelir. Günde {1} kez.", t, OdulluReklam.DUKKAN_GUNLUK), 15, "soluk"); a.style.whiteSpace = WhiteSpace.Normal; ry.Add(a); }
            VisualElement b = null;
            b = Dugme(L.T("İzle · +{0}", t), () => RekGoster(() =>
            {
                var d2 = GameRoot.RekDurum(); string g2 = GameRoot.RekGun(); if (d2.Dukkan(g2) >= OdulluReklam.DUKKAN_GUNLUK) return;
                OdulluReklam.Izlendi(d2, g2, OdulluReklam.Yer.Dukkan); GameRoot.RekYaz(d2);
                int once = Ayar.gear.eko.tuy; Ayar.gear.ReklamOduluSabit(t);
                dukkanNot = L.T("Reklam ödülü: +{0} Tüy", t); dukkanAlinan = null; if (!Ayar.reduce) dukkanUcusOnce = once; gosterilenTuy = Ayar.gear.eko.tuy; ustKirli = true;
            }, DukkanYenile, OdulluReklam.Yer.Dukkan), null, null, 15);
            sat.Add(b);
            Erisim.Etiket(k, L.T("Bedava Tüy") + ", " + L.T("Kısa bir reklam izle, cüzdanına +{0} Tüy gelir. Günde {1} kez.", t, OdulluReklam.DUKKAN_GUNLUK), "dugme");
        }

        // ---- "Eksiği tamamla" (hedef eşyaya EKSIK_ESIK'ten az kalınca; Dükkân'ın hedef satırı ve Dolap'ın hedef düğmesi) ----
        // Eksik 40'tan azsa "Eksiği tamamla" (hedef hazır olur), değilse "Hedefe yaklaş": söz tutulsun. Satış dili ve geri sayım yok.
        // ana verilirse düğme o yazıyla kurulur (Dolap: hedef kartının kendisi düğme olur, yükseklik değişmez).
        VisualElement EksikDugme(int eksik, Action yenile, string ana = null)
        {
            if (!OdulluReklam.EksikYakin(eksik)) return null;
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun();
            if (!YerUygun(OdulluReklam.Yer.Eksik, d, gun)) return null;
            int t = OdulluReklam.EKSIK_TUY;
            VisualElement b = null;
            b = Dugme(ana ?? (eksik <= t ? L.T("Eksiği tamamla") : L.T("Hedefe yaklaş")), () => RekGoster(() =>
            {
                var d2 = GameRoot.RekDurum(); string g2 = GameRoot.RekGun(); if (d2.Eksik(g2) >= OdulluReklam.EKSIK_GUNLUK) return;
                OdulluReklam.Izlendi(d2, g2, OdulluReklam.Yer.Eksik); GameRoot.RekYaz(d2);
                int once = Ayar.gear.eko.tuy; Ayar.gear.ReklamOduluSabit(t); RekTuyUcur(once, b);
            }, yenile, OdulluReklam.Yer.Eksik), null, L.T("Reklam izle, +{0} Tüy", t), 14);
            return b;
        }

        // ---- seviye ödülünü katla ----
        static string SvKatlaKayit(int taban)
        {
            string k = PlayerPrefs.GetString(ReklamKatla.SV_ANAHTAR, ""), y = ReklamKatla.SeviyeBaslat(k, taban);
            if (y != k) PlayerPrefs.SetString(ReklamKatla.SV_ANAHTAR, y);
            return y;
        }
        // Seviye anı (taban: anın önceki seviyesi) ve Seviye yolu (taban: bugünkü seviye) çağırır. Bekleyen yoksa ya da reklam
        // uygun değilse hiçbir şey eklemez. Bir izleme en eski bekleyen seviyenin ödülünü bir kez daha verir.
        VisualElement SeviyeKatlaDugme(int taban, Action sonra, bool kisa = false)
        {
            int sv = Ayar.gear.Seviye(); string k = SvKatlaKayit(taban); int lv = ReklamKatla.SeviyeBekleyen(k, sv);
            if (lv <= 0) return null;
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun();
            if (!YerUygun(OdulluReklam.Yer.Seviye, d, gun)) return null;
            int t = Gear.SvOdul(lv);
            VisualElement b = null;
            // kisa: seviye anı (ödül satırı hemen üstünde, başlık "Ödülü katla"); Seviye yolu'nda seviyeyi söyler.
            // 2026-12-24: seviye anında da başlık "Ödülü katla" (öteki yerlerle aynı), alt satır reklamı söyler; Seviye yolu'nda seviyeyi söyler.
            b = Dugme(kisa ? L.T("Ödülü katla") : L.T("Sv {0} ödülünü katla", lv), () => RekGoster(() =>
            {
                string k2 = PlayerPrefs.GetString(ReklamKatla.SV_ANAHTAR, ""); if (ReklamKatla.SeviyeBekleyen(k2, Ayar.gear.Seviye()) != lv) return;
                PlayerPrefs.SetString(ReklamKatla.SV_ANAHTAR, ReklamKatla.SeviyeKatlandi(k2, lv));
                var d2 = GameRoot.RekDurum(); OdulluReklam.Izlendi(d2, GameRoot.RekGun(), OdulluReklam.Yer.Seviye); GameRoot.RekYaz(d2);
                int once = Ayar.gear.eko.tuy; Ayar.gear.ReklamOduluSabit(t); RekTuyUcur(once, b);
            }, sonra, OdulluReklam.Yer.Seviye), null, L.T("Reklam izle, +{0} Tüy", t), 14);
            return b;
        }

        // ---- set ödülünü katla (Profil › Koleksiyon, ödülü alınmış set) ----
        VisualElement SetKatlaDugme(string set, int tuy, Action sonra)
        {
            if (tuy <= 0 || ReklamKatla.SetKatlandiMi(PlayerPrefs.GetString(ReklamKatla.SET_ANAHTAR, ""), set)) return null;
            var d = GameRoot.RekDurum(); string gun = GameRoot.RekGun();
            if (!YerUygun(OdulluReklam.Yer.Set, d, gun)) return null;
            VisualElement b = null;
            b = Dugme(L.T("Ödülü katla"), () => RekGoster(() =>
            {
                string k2 = PlayerPrefs.GetString(ReklamKatla.SET_ANAHTAR, ""); if (ReklamKatla.SetKatlandiMi(k2, set)) return;
                PlayerPrefs.SetString(ReklamKatla.SET_ANAHTAR, ReklamKatla.SetKatlandi(k2, set));
                var d2 = GameRoot.RekDurum(); OdulluReklam.Izlendi(d2, GameRoot.RekGun(), OdulluReklam.Yer.Set); GameRoot.RekYaz(d2);
                int once = Ayar.gear.eko.tuy; Ayar.gear.ReklamOduluSabit(tuy); RekTuyUcur(once, b);
            }, sonra, OdulluReklam.Yer.Set), "kucuk-dugme", L.T("Reklam izle, +{0} Tüy", tuy), 14);
            return b;
        }
    }
}
