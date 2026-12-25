// Profil › Koleksiyon albümü ve Sezon rozetleri (2026-12-19, gelişim belgesi madde 7; mantık Core/Koleksiyon.cs).
// Neden Profil: albüm "ne kadarını topladım, sırada ne var" sorusunun cevabı, kimlik sayfasının parçası; Dolap eşyayı satar ve
// giydirir (set çipleri orada kalır). Bir ekranda tek iş (§7): albüm kartı yalnız ilerlemeyi ve bekleyen ödülü gösterir.
//   · Başlıkta genel yüzde; tek çubuk (limon: senin ilerlemen, §8.1). Altında set başına satır: ad, "7/12", ince çubuk; sağda
//     durum. Tamamlanmış ve alınmamış set: "Ödülü al" (ikincil düğme; Profil'in birincil eylemi yok, sarı yalnız seçili/eylem).
//     Alınmış: ✓ + "Alındı" (yalnız renk değil). Eksik: "n eşya kaldı ›", satır Dolap'ı açar.
//   · Ödül anı: Tüy üst çubuğa uçar (Dükkân/reklam ödülüyle aynı dil, TuyUcur), "odul" sesi; sayfa kaydırma yeri korunarak yeniden
//     kurulur (unvan çipleri de yeni unvanı göstersin). Ödül süresizdir: düğme alınana kadar kalır.
//   · Kart çerçevesi: alınmış en az bir set varsa çip satırı (Yok + setler); seçim Profil kartının içinde ince set renkli bir
//     çerçeve çizer. Kartın kendi mürekkep konturu (§8.2.3 basılabilir) değişmez, çerçeve iç kenarda, dokunuşu almaz.
//   · Sezon rozetleri: her biten sezondan ligin amblemi (Game/LigAmblem) ve "Sezon n"; en yeni solda. Hiç yoksa tek cümlelik
//     boş durum (§10.3 boş durumlar da tasarlanır). En yeni rozet oyuncu kartında dünya sırasının altında küçük durur.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Set çerçeve renkleri: setin kendi temasından (kozmetik renkleri arayüz rolü taşımaz, §8.2.7; burada yalnız çerçevede).
        static readonly Dictionary<string, string> SET_RENK = new Dictionary<string, string> {
            { "yilbasi", "#2E9E5B" }, { "cadilar", "#7A3AA6" }, { "masal", "#C46BE0" }, { "gelenek", "#B0413E" }, { "tatli", "#E0679A" }, { "kort", "#1F7A4A" } };

        void KoleksiyonKur(VisualElement c)
        {
            var gr = Ayar.gear; var p = Ayar.ilerleme; int gs, gt; Koleksiyon.Genel(gr, out gs, out gt); int yz = Koleksiyon.Yuzde(gr);
            var yzY = Yazi(L.T("%{0}", yz), 12, "soluk"); Erisim.Etiket(yzY, L.T("Koleksiyon") + " " + L.T("%{0}", yz) + ", " + L.T("{0} eşyadan {1} tanesi senin", gt, gs), "metin");
            c.Add(GrupSatir(L.T("Koleksiyon"), yzY));
            var kk = Kart("koleksiyon-kart"); c.Add(kk);
            HazirNoktaEkle(kk, Koleksiyon.Bekleyen(gr) > 0);   // 2026-12-20 hazır noktası (HazirNokta.cs): alınmamış set ödülü
            var cb = Cubuk(gt > 0 ? gs / (float)gt : 0, LIMON, 6); kk.Add(cb);
            var gy = Yazi(L.T("{0}/{1} eşya", gs, gt), 12, "soluk"); gy.style.marginTop = 4; gy.style.marginBottom = 4; kk.Add(gy);
            // Büyük yazıda (K ≥ 1,35; r413 kol_x2_en: "Hallo/ween" harf ortasından bölünüyordu) satır dikey: ad ve sayı tam genişlik,
            // altında çubuk, durum ya da düğme en altta. Küçük yazıda yan yana (durum sağda).
            bool dikey = K >= 1.35f;
            foreach (var d in Koleksiyon.Setler(gr))
            {
                var sd = d; var sr = Satir("arali"); sr.AddToClassList("koleksiyon-satir"); sr.style.minHeight = 48; sr.style.alignItems = dikey ? Align.Stretch : Align.Center; sr.style.marginTop = 6; kk.Add(sr);
                if (dikey) sr.style.flexDirection = FlexDirection.Column;
                var sol = new VisualElement(); sol.AddToClassList("esnek-yatay"); sol.pickingMode = PickingMode.Ignore; sol.style.flexGrow = 1; sol.style.flexShrink = 1; sol.style.minWidth = 0; sol.style.marginRight = dikey ? 0 : 10; sr.Add(sol);
                var ust = Satir("arali"); ust.pickingMode = PickingMode.Ignore; sol.Add(ust);
                var ad = Yazi(L.T(sd.ad), 16); ad.style.flexShrink = 1; ad.style.whiteSpace = WhiteSpace.Normal; SozcukSigdir(ad); ust.Add(ad);   // 2026-12-24: 320 Malayca "Gelanggang" harf ortasından bölünüyordu
                var sy = Yazi(sd.sahip + "/" + sd.toplam, 12, "soluk"); sy.style.flexShrink = 0; sy.style.marginLeft = 6; ust.Add(sy);
                var sc = Cubuk(sd.toplam > 0 ? sd.sahip / (float)sd.toplam : 0, LIMON, 4); sc.style.marginTop = 4; sol.Add(sc);
                string odulY = L.T("Ödül: {0} unvanı, kart çerçevesi, +{1} Tüy", L.T(SetUnvanAd(sd.id)), sd.tuy);
                // 2026-12-24 set ödülünü katla (ReklamYerleri.cs, Core/ReklamKatla): ödülü alınmış sette reklamla bir kez daha; alınana kadar bekler.
                VisualElement skd = sd.alindi ? SetKatlaDugme(sd.id, sd.tuy, () => SekmeYerindeKur(Sekme.Profil)) : null;
                if (skd != null) { skd.style.flexShrink = 0; if (dikey) { skd.style.marginTop = 6; skd.style.alignSelf = Align.FlexStart; } sr.Add(skd); }
                else if (sd.alindi)
                {
                    var ok = IkonYazi(true, L.T("Ödül alındı"), 14, "durum-gecti", LIMON); ok.style.flexShrink = 0; if (dikey) { ok.style.marginTop = 6; ok.style.alignSelf = Align.FlexStart; } sr.Add(ok);
                    Erisim.Etiket(sr, L.T(sd.ad) + ", " + L.T("Set tamamlandı") + ", " + L.T("Ödül alındı"), "metin");
                }
                else if (sd.Tamam)
                {
                    VisualElement db = null;
                    db = Dugme(L.T("Ödülü al"), () => SetOdulAl(sd.id, db), "kucuk-dugme", null, 14); db.AddToClassList(SES_ODUL); db.style.flexShrink = 0; if (dikey) { db.style.marginTop = 6; db.style.alignSelf = Align.FlexStart; } sr.Add(db);
                    Erisim.Etiket(db, L.T("Ödülü al") + ", " + L.T(sd.ad) + ". " + odulY, "dugme");
                    var on = Yazi(odulY, 12, "soluk"); on.style.whiteSpace = WhiteSpace.Normal; on.style.marginTop = 2; sol.Add(on);
                }
                else
                {
                    int kal = sd.toplam - sd.sahip;
                    var ky = Yazi(L.T("{0} eşya kaldı", kal) + " ›", 12, "soluk"); ky.style.flexShrink = 0; ky.pickingMode = PickingMode.Ignore; if (dikey) ky.style.marginTop = 4; sr.Add(ky);
                    sr.AddToClassList("dokunulur"); sr.AddManipulator(new Clickable(() => { Tik(); SekmeAc(Sekme.Soyunma); }));
                    Erisim.Etiket(sr, L.T(sd.ad) + ", " + L.T("{0} eşyadan {1} tanesi senin", sd.toplam, sd.sahip) + ". " + odulY + ". " + L.T("Dolap'ta gör"), "dugme");
                }
            }
            // Kart çerçevesi seçimi (yalnız alınmış set varsa)
            var cl = Koleksiyon.Cerceveler(gr);
            if (cl.Count > 0)
            {
                var ct = Yazi(L.T("Kart çerçevesi"), 14, "kalin"); ct.style.marginTop = 12; kk.Add(ct);
                var cs = Satir("cip-sarar"); cs.style.marginTop = 4; kk.Add(cs); string sec = Koleksiyon.Cerceve(gr, p);
                cs.Add(Cip(L.T("Yok"), sec == null, () => { if (Koleksiyon.Cerceve(Ayar.gear, Ayar.ilerleme) == null) return; Ayar.ilerleme.Cerceve = null; Ayar.KaydetSonra(); SekmeYerindeKur(Sekme.Profil); }));
                foreach (var id in cl)
                {
                    string ci = id; int no = Koleksiyon.SetNo(ci);
                    cs.Add(Cip(L.T(no >= 0 ? Koleksiyon.SET_AD[no] : ci), sec == ci, () => { if (Koleksiyon.Cerceve(Ayar.gear, Ayar.ilerleme) == ci) return; Ayar.ilerleme.Cerceve = ci; Ayar.KaydetSonra(); SekmeYerindeKur(Sekme.Profil); }));
                }
            }

            // Sezon rozetleri
            var rl = Koleksiyon.Rozetler(gr);
            var rs = Yazi(rl.Count.ToString(), 12, "soluk"); Erisim.Etiket(rs, L.T("{0} sezon rozeti", rl.Count), "metin");
            c.Add(GrupSatir(L.T("Sezon rozetleri"), rs));
            var rk = Kart("rozet-kart"); c.Add(rk);
            if (rl.Count == 0)
            {
                var by = Yazi(L.T("İlk dereceli sezonunu bitirince ulaştığın ligin rozeti burada kalır."), 14, "soluk"); by.style.whiteSpace = WhiteSpace.Normal; rk.Add(by);
                var sk = Yazi(L.T("Sezon {0} · {1} kaldı", Sezon.Gorunen(System.DateTime.UtcNow), Derece.SezonKalan()), 12, "soluk"); sk.style.marginTop = 4; rk.Add(sk);
                return;
            }
            var raf = Satir("cip-sarar"); raf.pickingMode = PickingMode.Ignore; rk.Add(raf);
            foreach (var r in rl)
            {
                var o = new VisualElement(); o.pickingMode = PickingMode.Ignore; o.style.alignItems = Align.Center; o.style.width = Mathf.Round(76 * Mathf.Max(1f, K));   // r413 kol_x2_en_rozet: ×2'de "Diamo/nd" bölünüyordu; döşeme yazıyla büyür o.style.marginRight = 6; o.style.marginBottom = 6; raf.Add(o);
                o.Add(Ikon(LigAmblem.Doku(r.lig), 44, Color.white));
                var ly = Yazi(L.T(Lig.LIGLER[r.lig].ad), 12); ly.style.unityTextAlign = TextAnchor.MiddleCenter; ly.style.whiteSpace = WhiteSpace.Normal; o.Add(ly);
                var sy = Yazi(L.T("Sezon {0}", r.sezon + 1), 12, "soluk"); sy.style.unityTextAlign = TextAnchor.MiddleCenter; o.Add(sy);
                Erisim.Etiket(o, L.T("Sezon {0}", r.sezon + 1) + ", " + L.T(Lig.LIGLER[r.lig].ad), "metin");
            }
        }

        static string SetUnvanAd(string set) { foreach (var u in Karakter.Unvanlar) if (u.set == set) return u.ad; return set; }

        void SetOdulAl(string set, VisualElement kaynak)
        {
            var gr = Ayar.gear; int once = gr.eko.tuy; var kb = kaynak != null ? kaynak.worldBound : new Rect();
            int t = Koleksiyon.OdulAl(gr, set); if (t <= 0) return;
            Ayar.KaydetSonra(); root.sfx.UiSes("odul"); Yerel.Hap("win");
            // Seçili unvan yoksa yeni set unvanı kartta kendiliğinden görünür (Karakter.Gosterilen); çerçeve ilk set ödülünde takılır
            // (oyuncu "Yok" ile kaldırabilir), sonrakilerde seçimi değiştirmez.
            if (Ayar.ilerleme.Cerceve == null && Koleksiyon.Cerceveler(gr).Count == 1) Ayar.ilerleme.Cerceve = set;
            SekmeYerindeKur(Sekme.Profil); HazirYenile();
            if (ustTuy != null && ustTz != null && ustTuy.panel != null) TuyUcur(ustTuy, ustTz, once, gr.eko.tuy, null, kb);
        }

        // Ekran turu (EkranTuru kip "koleksiyon"): Profil gövdesini verilen sınıflı öğeye kaydırır. Dönüş: bulundu.
        public bool ProfilKaydir(string sinif)
        {
            var k = sekmeKok[(int)Sekme.Profil]; var sv = k != null ? k.Q<ScrollView>(null, "govde-kaydir") : null; var el = sv != null ? sv.Q(className: sinif) : null;
            if (el == null) return false; sv.ScrollTo(el); return true;
        }
        // Profil kartının çerçevesi (kartın içinde, dokunuşu almaz). Seçili ve alınmış set yoksa hiçbir şey eklenmez.
        void ProfilCerceve(VisualElement kart)
        {
            string c = Koleksiyon.Cerceve(Ayar.gear, Ayar.ilerleme); string hx; if (c == null || !SET_RENK.TryGetValue(c, out hx)) return;
            var f = new VisualElement(); f.pickingMode = PickingMode.Ignore; f.style.position = Position.Absolute; f.style.left = 4; f.style.right = 4; f.style.top = 4; f.style.bottom = 4;
            var r = Kit.Hex(hx); f.style.borderTopColor = f.style.borderBottomColor = f.style.borderLeftColor = f.style.borderRightColor = r;
            f.style.borderTopWidth = f.style.borderBottomWidth = f.style.borderLeftWidth = f.style.borderRightWidth = 3;
            f.style.borderTopLeftRadius = f.style.borderTopRightRadius = f.style.borderBottomLeftRadius = f.style.borderBottomRightRadius = 12;
            kart.Add(f);
        }
        // Oyuncu kartında en yeni sezon rozeti (dünya sırasının altında). Rozet yoksa yok.
        void ProfilSonRozet(VisualElement dk)
        {
            var r = Koleksiyon.SonRozet(Ayar.gear); if (r == null) return;
            var i = Ikon(LigAmblem.Doku(r.lig), 26, Color.white); i.style.marginTop = 4; i.style.alignSelf = Align.Center; dk.Add(i);
        }
    }
}
