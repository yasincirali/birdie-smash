// Konsept 03 faz 4 (2026-12-22, yasin: menüler konsept görsellerinin havasında; konsept 03 "Rekabet ve rakipler"):
//   · Çevrimiçi sayfasının üç sekmesinde görsel bant (Dereceli: ligin adı ve sezon; Oda: özel oda; Arkadaşlar: Game Center).
//   · Rakip Defteri (Gezinti.DEFTER, Diğer modlar'dan): oyundaki her oyun tarzının kartı. Karşılaştığın (Hızlı maç havuzundaki:
//     ilk üç tarz + kariyerde yendiklerin) tarzda rakibin yüzü, adı, tarzı, oyundaki ipucu (stil.json "ipucu", zaten 9 dilde),
//     karnen ve "Bu rakiple oyna" (Hızlı maç'ı o rakiple açar). Henüz karşılaşmadığın tarz kilitli satır: ne zaman açılacağını söyler.
//     Konseptteki uydurma ad ("Nora") yok: adlar oyunun kendi rakip adları. Yeni ödül, sayaç ya da kaçırılan şey yok.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Çevrimiçi bantı: sekmeye göre.
        VisualElement OnlineBant(int sekme)
        {
            VisualElement b;
            if (sekme == 0) b = GorselBant("k3_arena", L.T("Dereceli lig"), Derece.LigAdi, Derece.Ben.mac > 0 ? L.T("Sezon: {0}", Derece.SezonKalan()) : L.T("Çevrimiçi maçlarda ekipmanlar eşit"), Ikonlar.Kupa);   // r498: figürle "PLACEMENT MATCHES 0/5" 208 px'e sığmadı; lig bandı figürsüz
            else if (sekme == 1) b = GorselBant("k3_sonsuz", L.T("Oda"), L.T("Özel oda"), L.T("Kodu arkadaşına gönder"));
            else b = GorselBant("k3_arena", "Game Center", L.T("Arkadaşlar"), null, Ikonlar.Arkadas, true);   // 2026-12-22 bitiş: arkadaş bandında senin karakterin
            b.AddToClassList("k3-bant--sayfa"); return b;
        }

        public void DefterAc() { var once = gez.sekme; if (gez.sekme != Sekme.Oyna) gez.SekmeSec(Sekme.Oyna); gez.Ac(Gezinti.DEFTER); Uygula(once, true); }

        void DefterKur(VisualElement p)
        {
            SayfaBasi(p, "Rakip Defteri");
            var sv = Kaydirma(p); sv.AddToClassList("govde-kaydir"); var c = sv.contentContainer; c.AddToClassList("sekme-icerik");
            var acik = new HashSet<string>(KariyerVeri.HizliHavuz(Ayar.ilerleme));
            int n = 0; foreach (var id in KariyerVeri.StilSira) if (KariyerVeri.Stil.ContainsKey(id) && acik.Contains(id)) n++;
            var oz = Yazi(L.T("Oyun tarzlarını tanı") + " · " + n + "/" + KariyerVeri.StilSira.Length, 14, "soluk"); oz.AddToClassList("k3-vitrin-ozet"); c.Add(oz);
            foreach (var id in KariyerVeri.StilSira)
            {
                if (!KariyerVeri.Stil.ContainsKey(id)) continue; var st = KariyerVeri.Stil[id];
                c.Add(acik.Contains(id) ? DefterKart(id, st) : DefterKilit(st));
            }
        }

        // Tarz → ipucundaki karşılığın drili (stil.json ipuçları: Smaşçı "derin clear", Duvar "drop", File oyuncusu "lift",
        // Drive'cı "topu yükselt, arkaya it", Aldatıcı "merkezde bekle", Komple "vuruşlarını karıştır").
        static readonly Dictionary<string, string> KARSILIK = new Dictionary<string, string> { { "smasci", "derin" }, { "duvar", "drop" }, { "file", "lift" }, { "nova", "derin" }, { "vex", "split" }, { "aria", "cesit" } };
        VisualElement DefterKart(string id, Style st)
        {
            var k = new VisualElement(); k.AddToClassList("k3-defter");
            var ust = new VisualElement(); ust.AddToClassList("k3-defter-ust"); k.Add(ust);
            // 2026-12-22 Konsept 03 bitiş (plan "Rakip Defteri: her kartta 3B temsilci"): yuvarlak yüz yerine sağda rakibin kendi 3B
            // figürü (Kahraman.Rakip, raket omuzda, sana dönük). Önbellekte yoksa açılış karesinde çizilmez: menü durgunken, kare başına
            // tek figür (IsitmaSirasi) ve yumuşak beliriş. Figür gelene kadar yer boş kalır (yazı sütunu zaten daralmış).
            k.AddToClassList("k3-defter--figur");
            var fg = new Image { scaleMode = ScaleMode.ScaleToFit }; fg.AddToClassList("k3-defter-figur"); fg.pickingMode = PickingMode.Ignore; k.Add(fg);
            { var rt = Kahraman.RakipHazir(st); if (rt != null) fg.image = rt; else { fg.style.opacity = 0; bool bitti = false;
                fg.schedule.Execute(() => { if (bitti || !IsitmaSirasi()) return; bitti = true; var t = Kahraman.Rakip(st); if (t == null) return; fg.image = t; fg.AddToClassList("k3-kahraman--belir"); fg.style.opacity = 1; }).Every(300).Until(() => bitti || fg.panel == null); } }
            var yz = new VisualElement(); yz.AddToClassList("k3-defter-yazilar"); ust.Add(yz);
            var et = Yazi(Buyuk(L.T(st.ad)), 12, "k3-etiket"); yz.Add(et);
            var ad = Yazi(st.isim, 28, "k3-baslik");   // 2026-12-26: kişi adı büyük harfe çevrilmez ("Mika" → "MİKA" yanlış okunuyordu)
            SatirSigdir(ad, .6f); yz.Add(ad);
            string ip = string.IsNullOrEmpty(st.ipucu) ? null : L.T(st.ipucu);
            if (ip != null) { var il = Yazi(ip, 14, "k3-defter-ipucu"); il.style.whiteSpace = WhiteSpace.Normal; k.Add(il); }
            // Karşılığın drili (plan: "Düğme o karşılığın drilini açar"): ipucunun söylediği vuruşun görev kartı; kilitliyse kart söyler.
            string dk; DrilTanim dt; if (KARSILIK.TryGetValue(id, out dk) && (dt = Dril.Bul(dk)) != null)
            {
                string dId = dt.id; var dr = Yazi(L.T("Antrenman") + ": " + L.T(dt.ad) + "  ›", 14, "k3-defter-dril"); dr.AddToClassList("dokunulur");
                dr.AddManipulator(new Clickable(() => { Tik(); AntrenmanAc(); DrilKartAc(dId); })); Erisim.Etiket(dr, L.T("Antrenman") + ", " + L.T(dt.ad), "dugme"); k.Add(dr);
            }
            var alt = new VisualElement(); alt.AddToClassList("k3-defter-alt"); k.Add(alt);
            int kG, kY; string karne = Ayar.Karne(id, out kG, out kY) ? L.T("Bu rakiple {0} galibiyet, {1} yenilgi", kG, kY) : null;
            var kl = Yazi(karne ?? "", 12, "soluk"); kl.AddToClassList("esnek-yatay"); kl.style.whiteSpace = WhiteSpace.Normal; alt.Add(kl);
            var oy = Dugme(L.T("Bu rakiple oyna"), () => { Ayar.hizliRakip = id; Ayar.KaydetSonra(); OyunSecimKirlet(); HizliMacAc(); }, "kucuk-dugme"); alt.Add(oy);
            Erisim.Etiket(k, st.isim + ", " + L.T(st.ad) + (ip != null ? ". " + ip : "") + (karne != null ? ". " + karne : ""), "metin");
            Erisim.Etiket(oy, L.T("Bu rakiple oyna") + ", " + st.isim, "dugme");
            return k;
        }

        VisualElement DefterKilit(Style st)
        {
            var k = new VisualElement(); k.AddToClassList("k3-defter"); k.AddToClassList("k3-defter--kilit");
            var ust = new VisualElement(); ust.AddToClassList("k3-defter-ust"); k.Add(ust);
            var av = new VisualElement(); av.AddToClassList("k3-defter-yuz"); av.pickingMode = PickingMode.Ignore; av.Add(Ikon(Ikonlar.Kilit, 22, SOLUK)); ust.Add(av);
            var yz = new VisualElement(); yz.AddToClassList("k3-defter-yazilar"); ust.Add(yz);
            yz.Add(Yazi(Buyuk(L.T(st.ad)), 12, "k3-etiket"));
            var nt = Yazi(L.T("Kariyerde yendiğinde açılır"), 14, "soluk"); nt.style.whiteSpace = WhiteSpace.Normal; yz.Add(nt);
            Erisim.Etiket(k, L.T(st.ad) + ", " + L.T("Kilitli") + ", " + L.T("Kariyerde yendiğinde açılır"), "metin");
            return k;
        }
    }
}
