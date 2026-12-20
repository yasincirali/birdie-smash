// Profil › Vuruş ustalığı ve son maçlar formu (2026-12-20, yasin "Hepsine başla"; öneri belgesi
// https://claude.ai/artifact/CLPXdW41VLLdPhaKArkpNp #1 ve #6; kural ve eşikler Core/Ustalik.cs).
// Ustalık kartı: başlıkta toplam kademe ("5/27 kademe"), altında vuruş başına satır: madalya, ad, sıradaki kademe ve ince limon
// çubuk (§8.1 ilerleme rengi). Madalya renk + nokta sayısıyla okunur (bronz 1, gümüş 2, altın 3 nokta; renk tek başına anlam
// taşımaz, §8.2.5; metal tonları LigAmblem ile aynı). Kapalıyken altına en yakın 3 vuruş (kademeye en yakın önce; unvan/başarım
// listesinin "en yakın 3" kalıbı) + "Tümünü göster (9)"; açınca yerinde, veri sırasıyla, sayfa kurulmaz. Altın satırı unvanı söyler.
// İlk maçtan önce kart yok (Profil boş durumu, 26 Kas FTUE kuralı: yeni oyuncuya sıfır duvarı gösterilmez).
// Son maçlar formu: 10 maçlık G/M şeridi (en yeni solda; harf + dolgu, yalnız renk değil), başlığın sağında "Son 10: 6 galibiyet",
// altında iki küçük bilgi: genel galibiyet oranı (en az 10 maçtan sonra, Ilerleme.OranMac; 1 Ara kuralı) ve en çok kullandığın
// vuruş (Ustalik.EnCok, en az 30 temastan sonra). Oran eskiden İstatistikler ızgarasında "Maç · %62" idi; aynı sayı iki yerde
// yazılmasın diye ızgarada artık yalnız maç sayısı.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        bool ustalikTum;   // ustalık listesi açık (oturum boyunca)
        // Madalya rengi: lig amblemlerinin bronz/gümüş/altın metal kenarı (yeni ham renk yok, §3).
        static Color UstalikRenk(int k) { return LigAmblem.Renk(Mathf.Clamp(k, 1, 3) - 1); }

        void UstalikKur(VisualElement c)
        {
            var p = Ayar.ilerleme; if (p == null) return;
            int topK = 0; bool var_ = p.Mac > 0;
            for (int i = 0; i < Ustalik.N; i++) { int n = p.UstalikSay(i); topK += Ustalik.Kademe(i, n); if (n > 0) var_ = true; }
            if (!var_) return;
            int topE = Ustalik.N * Ustalik.KADEME;
            var sy = Yazi(L.T("{0}/{1} kademe", topK, topE), 12, "soluk"); Erisim.Etiket(sy, L.T("Vuruş ustalığı") + ", " + L.T("{0}/{1} kademe", topK, topE), "metin");
            c.Add(GrupSatir(L.T("Vuruş ustalığı"), sy));
            var kk = Kart("ustalik-kart"); c.Add(kk);
            var liste = new VisualElement(); kk.Add(liste);
            // Kapalı görünüm: altına ulaşmamışlar arasından sıradaki kademeye en yakın 3 (kararlı sıra: eşitlikte veri sırası).
            var yakin = new List<int>(); for (int i = 0; i < Ustalik.N; i++) if (Ustalik.Kademe(i, p.UstalikSay(i)) < Ustalik.KADEME) yakin.Add(i);
            yakin.Sort((a, b) => { int o = Ustalik.Oran(b, p.UstalikSay(b)).CompareTo(Ustalik.Oran(a, p.UstalikSay(a))); return o != 0 ? o : a.CompareTo(b); });
            if (yakin.Count > 3) yakin.RemoveRange(3, yakin.Count - 3);
            if (ustalikTum || yakin.Count == 0) for (int i = 0; i < Ustalik.N; i++) UstalikSatir(liste, i, p);
            else foreach (var i in yakin) UstalikSatir(liste, i, p);
            if (!ustalikTum && yakin.Count > 0 && yakin.Count < Ustalik.N)
            {
                VisualElement td = null;
                td = Dugme(L.T("Tümünü göster ({0})", Ustalik.N) + "  ›", () =>
                {
                    Tik(); ustalikTum = true; liste.Clear(); var yeni = new List<VisualElement>();
                    for (int i = 0; i < Ustalik.N; i++) { UstalikSatir(liste, i, p); if (!yakin.Contains(i)) yeni.Add(liste[liste.childCount - 1]); }
                    td.RemoveFromHierarchy(); if (!Ayar.reduce) Kademeli(yeni, 0, 30, .18f, 8, 8);
                }, "kucuk-dugme");
                kk.Add(td);
            }
            var dn = Yazi(L.T("Tam orta vuruşların sayılır. Altın kademe unvan verir, güç vermez."), 12, "soluk"); dn.style.whiteSpace = WhiteSpace.Normal; dn.style.marginTop = 6; kk.Add(dn);
        }

        void UstalikSatir(VisualElement kk, int i, Ilerleme p)
        {
            int n = p.UstalikSay(i), k = Ustalik.Kademe(i, n), se = Ustalik.SonrakiEsik(i, n);
            var sr = Satir("arali"); sr.AddToClassList("ustalik-satir"); sr.pickingMode = PickingMode.Ignore; kk.Add(sr);
            // madalya: dolgu metal tonu + k nokta; kademesizken boş halka
            var md = new VisualElement(); md.AddToClassList("ustalik-madalya"); md.pickingMode = PickingMode.Ignore; sr.Add(md);
            if (k > 0) { md.AddToClassList("ustalik-madalya--var"); md.style.backgroundColor = UstalikRenk(k); for (int j = 0; j < k; j++) { var nk = new VisualElement(); nk.AddToClassList("ustalik-nokta"); nk.pickingMode = PickingMode.Ignore; md.Add(nk); } }
            var sol = new VisualElement(); sol.AddToClassList("esnek-yatay"); sol.pickingMode = PickingMode.Ignore; sol.style.flexGrow = 1; sol.style.flexShrink = 1; sol.style.minWidth = 0; sr.Add(sol);
            // Ad tek başına üst satırda (yan yana etiket + değer yok: uzun dillerde ×2'de §1.2 kırılırdı); kademe adı alt satırın başında.
            var ad = Yazi(L.T(Ustalik.AD[i]), 16); ad.style.whiteSpace = WhiteSpace.Normal; sol.Add(ad);
            string kad = k > 0 ? L.T(Ustalik.KADEME_AD[k - 1]) : null, alt, etk;
            if (k >= Ustalik.KADEME)
            {
                var u = Ustalik.Unvan(i); alt = kad + (u != null ? " · " + L.T("Unvan: {0}", L.T(u.ad)) : "");
                etk = L.T(Ustalik.AD[i]) + ", " + alt;
            }
            else
            {
                string sn = L.T("Sonraki: {0} {1}/{2}", L.T(Ustalik.KADEME_AD[k]), n, se);
                alt = kad != null ? kad + " · " + sn : sn;
                etk = L.T(Ustalik.AD[i]) + ", " + (kad ?? L.T("Kademe yok")) + ", " + sn;
            }
            var ay = Yazi(alt, 12, "soluk"); ay.style.whiteSpace = WhiteSpace.Normal; ay.style.marginTop = 2; sol.Add(ay);
            if (k < Ustalik.KADEME) { var cb = Cubuk(Ustalik.Oran(i, n), LIMON, 4); cb.style.marginTop = 4; sol.Add(cb); }
            Erisim.Etiket(sr, etk, "metin");
        }

        // Ekran turu (Game/EkranTuruUstalik): ustalık listesini açık/kapalı kur.
        public bool UstalikTumTest { set { ustalikTum = value; } }

        // Son maçlar formu (ProfilKur çağırır; sm boş değil). smYeni: oturumda son görülenden beri değişti (en yeni harf bir kez oturur).
        void ProfilForm(VisualElement c, List<Ayar.SonMac> sm, bool smYeni)
        {
            var p = Ayar.ilerleme;
            var sk = Kart("profil-son"); c.Add(sk);
            int n = Mathf.Min(Ayar.SON_MAC_SINIR, sm.Count), gs = 0; for (int i = 0; i < n; i++) if (sm[i].g) gs++;
            var sr = Satir("arali"); sr.AddToClassList("profil-son-satir"); sk.Add(sr);
            // §1.2 etiket + değer: başlık daralmaz, sağdaki özet daralır ve kendi içinde sağa yaslı kırılır.
            var bs = Yazi(L.T("Son maçlar"), 14, "kalin"); bs.style.flexShrink = 0; bs.style.whiteSpace = WhiteSpace.NoWrap; bs.style.marginRight = 8; sr.Add(bs);
            var oz = Yazi(L.T("Son {0}: {1} galibiyet", n, gs), 12, "soluk"); oz.style.flexShrink = 1; oz.style.minWidth = 0; oz.style.whiteSpace = WhiteSpace.Normal; oz.style.unityTextAlign = TextAnchor.MiddleRight; sr.Add(oz);   // aralık başlıkta: ×2'de alt satıra inerse başlıkla aynı sol kenar (r457)
            var gm = new VisualElement(); gm.AddToClassList("profil-gm"); gm.AddToClassList("profil-gm--serit"); gm.pickingMode = PickingMode.Ignore; sk.Add(gm);
            var etk = new System.Text.StringBuilder();
            for (int i = 0; i < n; i++)
            {
                var m = sm[i];
                var h = Yazi(L.T(m.g ? "G" : "M"), 14, "kalin"); h.AddToClassList("profil-gm-harf"); h.AddToClassList(m.g ? "profil-gm-harf--g" : "profil-gm-harf--m"); gm.Add(h);
                if (i == 0 && smYeni && !Ayar.reduce) { h.style.scale = new Scale(new Vector2(.6f, .6f)); h.schedule.Execute(() => { ProfilGecis(h, P_SCALE, P_T20); h.style.scale = new Scale(Vector2.one); }).StartingIn(16); }
                etk.Append(", ").Append(L.T(m.g ? "Kazanılan maç" : "Kaybedilen maç")).Append(" ").Append(m.ben).Append("–").Append(m.rakip).Append(" ").Append(L.T(Ayar.ZORLUK_AD[m.zorluk]));
            }
            Erisim.Etiket(sr, L.T("Son {0}: {1} galibiyet", n, gs) + etk, "metin");
            if (p == null) return;
            // iki küçük bilgi: genel galibiyet oranı ve en çok vuruş (ikisi de eşikten sonra; yoksa satır yok)
            string oran = p.OranMac >= 10 ? L.T("%{0}", Mathf.RoundToInt(100f * p.OranGal / p.OranMac)) : null;
            int pay, top, en = Ustalik.EnCok(p.VurusKul, out pay, out top);
            string vurus = en >= 0 ? L.T(Ustalik.AD[en]) + " · " + L.T("%{0}", Mathf.RoundToInt(100f * pay / top)) : null;
            if (oran == null && vurus == null) return;
            var alt = new VisualElement(); alt.AddToClassList("profil-form-alt"); if (K >= 1.35f) alt.AddToClassList("profil-form-alt--dikey"); alt.pickingMode = PickingMode.Ignore; sk.Add(alt);
            System.Action<string, string> Bilgi = (et, d) =>
            {
                var b = new VisualElement(); b.AddToClassList("profil-form-bilgi"); b.pickingMode = PickingMode.Ignore; alt.Add(b);
                var ey = Yazi(et, 12, "soluk"); ey.style.whiteSpace = WhiteSpace.Normal; b.Add(ey);
                var dy = Yazi(d, 16, "kalin"); dy.style.whiteSpace = WhiteSpace.Normal; b.Add(dy);
                Erisim.Etiket(b, et + ", " + d, "metin");
            };
            if (oran != null) Bilgi(L.T("Galibiyet oranı"), oran + " · " + L.T("{0} maç", p.OranMac));
            if (vurus != null) Bilgi(L.T("En çok vuruşun"), vurus);
        }
    }
}
