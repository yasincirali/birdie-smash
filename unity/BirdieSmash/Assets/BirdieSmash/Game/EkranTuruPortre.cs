// Ekran turu: rakibin kart resmi (Portre) Oyna sahnesindeki figürle (Afis) aynı mı (2026-12-24, r935: kartta turkuaz formalı kırmızı
// şapkalı Taco, sahnede şapkasız pembe maskot). `ekran/kisa-portre-*` dalı → `-bskip portre`.
//   · Sayım: kariyerin bütün basamakları, Şampiyon yolunun ilk 96'sı ve taban tarzlar; ikisi de gerçekten kurulur, kurulan görünüşler
//     karşılaştırılır. On iki forma rengi ve beş maskotla (sen de aynı maskotken) yinelenir. Maçtaki portre korttaki figürle ayrıca sayılır.
//   · Kart: formanı değiştirip Oyna'ya dönünce sayfadaki resim de yenileniyor mu.
//   · Kareler: rengi ya da şapkası ayrışan rakiplerde Oyna ve Kariyer.
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Ekranda duran rakip resimlerinin kaçı bugünkü portrenin kendisi (sinif: serit-av--rakip / kar-yuz--rakip).
        public string PortreDenetim(Style st, string sinif, out bool tamam)
        {
            var beklenen = Portre.RakipHazir(st); int n = 0, ayni = 0;
            kok.Query<VisualElement>(null, sinif).ForEach(v =>
            {
                for (VisualElement p = v; p != null; p = p.parent) if (p.resolvedStyle.display == DisplayStyle.None) return;
                n++; bool b = false; v.Query<Image>().ForEach(im => { if (beklenen != null && im.image == beklenen) b = true; }); if (b) ayni++;
            });
            tamam = n > 0 && ayni == n; return sinif + " " + ayni + "/" + n + (beklenen == null ? " (portre hazır değil)" : "");
        }
    }

    public partial class EkranTuru
    {
        IEnumerator PortreAyni()
        {
            var ui = root != null ? root.ui : null; if (ui == null || root.afis == null) { rap.AppendLine("portre: menü ya da afiş yok"); yield break; }
            var af = root.afis; var p0 = Ayar.ilerleme; string d0 = Ayar.dil, m0 = Ayar.model, r0 = Ayar.gear.renk; bool an0 = Ayar.antrenman; int yw = Screen.width, yh = Screen.height;
            Ayar.antrenman = true; Ayar.dil = "tr"; int xp0 = Ayar.gear.eko.xp; Ayar.gear.eko.xp = 0; for (int s = 1; s < 27; s++) Ayar.gear.eko.xp += Gear.SvEsik(s); RekabetBasamak(5);
            const int USTA = 96; var R = new List<KeyValuePair<string, Style>>();
            for (int g = 0; KariyerVeri.Var(g); g++) R.Add(new KeyValuePair<string, Style>("kariyer " + (g + 1), KariyerVeri.Rakip(g)));
            int kn = R.Count; for (int n = 0; n < USTA; n++) R.Add(new KeyValuePair<string, Style>("şampiyon " + (n + 1), UstaYolu.Rakip(n)));
            foreach (var kv in Match.STIL) R.Add(new KeyValuePair<string, Style>("tarz " + kv.Key, kv.Value));
            rap.AppendLine("portre · " + R.Count + " rakip: " + kn + " kariyer, " + USTA + " şampiyon yolu, " + Match.STIL.Count + " tarz · maskot " + R.Count(q => PlayerView.ModelAd(PlayerView.Rakip(q.Value, Color.white)) != "oyuncak") + " · şapkalı " + R.Count(q => Aksesuar.Var(PlayerView.Rakip(q.Value, Color.white).sapka)));
            ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20);
            int top = 0, ayni = 0, mTop = 0, mAyni = 0, eskiFark = 0;
            // 1) seçili renkte hepsi; öteki renklerde forması değişen rakipler; aynı maskotla o maskotun rakipleri
            var renkler = Gear.RENK.Keys.ToList(); renkler.Remove("mavi"); renkler.Insert(0, "mavi");
            var maskotlar = R.Select(q => PlayerView.ModelAd(PlayerView.Rakip(q.Value, Color.white))).Where(m => m != "oyuncak" && Ayar.ModelVar(m)).Distinct().ToList();
            var hal = renkler.Select(r => new[] { r, m0 }).Concat(maskotlar.Select(m => new[] { "mavi", m })).ToList();
            foreach (var h in hal)
            {
                Ayar.model = h[1]; Ayar.gear.renk = h[0]; Ayar.GearHesap(); int t0 = top, a0 = ayni;
                foreach (var q in R)
                {
                    var st = q.Value; var forma = Kit.Hex(Match.OpRenk(st, Ayar.FORMA)); string md = PlayerView.ModelAd(PlayerView.Rakip(st, forma)); bool degisti = Match.OpRenk(st, Ayar.FORMA) != st.renk;
                    if (h[1] != m0 ? md != h[1] : h[0] != "mavi" && !degisti) continue;
                    var t = Portre.Rakip(st); string pg = t != null ? t.name : "yok"; af.Yenile(st, forma); string sg = af.TaniGor; top++;
                    if (pg == sg) ayni++; else rap.AppendLine("portre FARK · " + q.Key + " " + st.isim + " · forma " + h[0] + " · portre " + pg + " · sahne " + sg);
                    var maclik = PlayerView.Rakip(st, forma); if (degisti || sg != PlayerView.GorOzet(maclik, false)) eskiFark++;
                    if (top % 8 == 0) yield return null;
                }
                rap.AppendLine("portre · formam " + h[0] + ", karakterim " + h[1] + " · portre = sahne " + (ayni - a0) + "/" + (top - t0));
            }
            Ayar.model = m0; Ayar.gear.renk = "mavi"; Ayar.GearHesap();
            foreach (var q in R)
            {   // maçtaki portre: korttaki figürün kurulduğu görünüş (GameRoot.Kur ile aynı çağrı), şapkasıyla
                var gm = PlayerView.Rakip(q.Value, Kit.Hex(Match.OpRenk(q.Value, Ayar.FORMA))); if (!Aksesuar.Var(gm.sapka) && mTop >= 12) continue;
                var t = Portre.RakipMac(q.Value); mTop++; if (t != null && Portre.RakipMacHazir(q.Value) == t && t.name == PlayerView.GorOzet(gm, false)) mAyni++; else rap.AppendLine("portre MAÇ FARK · " + q.Key + " " + q.Value.isim + " · " + (t != null ? t.name : "yok")); if (mTop % 8 == 0) yield return null;
            }
            // 2) Dolap'taki gibi: forma değişir, sayfa elle kirletilmez; Oyna'ya ve Kariyer'e dönünce kart resmi yeni görünüşte
            int kTop = 0, kAyni = 0; Guvenli.test = true; Guvenli.ust = 62; Guvenli.alt = 34; Guvenli.sol = Guvenli.sag = 0; yield return Boyut(402, 874);
            var ornek = new List<int>(); for (int n = 0; n < USTA && ornek.Count < 6; n++)
            { var st = UstaYolu.Rakip(n); var g = PlayerView.Rakip(st, Color.white); bool sp = Aksesuar.Var(g.sapka), mk = PlayerView.ModelAd(g) != "oyuncak"; Ayar.gear.renk = "mavi"; Ayar.GearHesap(); bool dg = Match.OpRenk(st, Ayar.FORMA) != st.renk; int tur = (sp && mk ? 1 : 0) + (dg ? 2 : 0); if (tur > 0 && (ornek.Count < 3 || mk)) ornek.Add(n); }
            foreach (int n in ornek)
            {
                Ayar.ilerleme = OhUsta(n); var st = UstaYolu.Rakip(n); ui.Kirlet(); ui.SekmeAc(Sekme.Kariyer); ui.SekmeAc(Sekme.Oyna);
                foreach (var rk in new[] { "mavi", "kirmizi", "yesil" })
                {
                    ui.SekmeAc(Sekme.Profil); Ayar.gear.renk = rk; Ayar.GearHesap(); ui.SekmeAc(Sekme.Oyna); bool ok = false; string s = "";
                    for (int i = 0; i < 40 && !ok; i++) { yield return new WaitForSecondsRealtime(.2f); s = ui.PortreDenetim(st, "serit-av--rakip", out ok); }
                    kTop++; if (ok) kAyni++; rap.AppendLine("portre kart · şampiyon " + (n + 1) + " " + st.isim + " · formam " + rk + " · " + s + (ok ? "" : " FARK")); af.TaniDt = 0; yield return Bekle(3); yield return Cek("pt_s" + (n + 1) + "_" + rk); int tn; rap.AppendLine(ui.TasmaDenetimi("pt_s" + (n + 1) + "_" + rk, out tn)); af.TaniDt = -1;
                }
            }
            foreach (int g in Enumerable.Range(0, kn).Where(g => { var st = KariyerVeri.Rakip(g); Ayar.gear.renk = "mavi"; Ayar.GearHesap(); var a = PlayerView.Rakip(st, Color.white); return Match.OpRenk(st, Ayar.FORMA) != st.renk || PlayerView.ModelAd(a) != "oyuncak" && Aksesuar.Var(a.sapka); }).Take(4).ToList())
            {
                RekabetBasamak(g); var st = KariyerVeri.Rakip(g); ui.Kirlet(); ui.SekmeAc(Sekme.Oyna); yield return Bekle(20); af.TaniDt = 0; yield return Cek("pt_k" + (g + 1) + "_oyna"); af.TaniDt = -1; ui.SekmeAc(Sekme.Kariyer); bool ok = false; string s = "";
                for (int i = 0; i < 40 && !ok; i++) { yield return new WaitForSecondsRealtime(.2f); s = ui.PortreDenetim(st, "kar-yuz--rakip", out ok); }
                kTop++; if (ok) kAyni++; rap.AppendLine("portre kart · kariyer " + (g + 1) + " " + st.isim + " · " + s + (ok ? "" : " FARK")); yield return Bekle(12); yield return Cek("pt_k" + (g + 1) + "_kariyer"); ui.MacKartAc(g); yield return Bekle(30); yield return Cek("pt_k" + (g + 1) + "_mackarti"); root.AnaMenu(); yield return Bekle(5);
            }
            // 3) şapkalı maskot rakiplerin hepsi sahnede (2026-12-24, #343'ten sonra şapkaları başlarında): baş, şapka ve kadraj
            int sTop = 0, sKotu = 0; Ayar.gear.renk = "mavi"; Ayar.GearHesap();
            for (int n = 0; n < USTA; n++)
            {
                var st = UstaYolu.Rakip(n); var g = PlayerView.RakipMenu(st); if (PlayerView.ModelAd(g) == "oyuncak" || !Aksesuar.Var(g.sapka)) continue;
                Ayar.ilerleme = OhUsta(n); yield return OhKur(ui, 12); af.TaniDt = 0; yield return Bekle(3); yield return new WaitForEndOfFrame(); int so; string s = ui.SahneDenetim(out so); sTop++; if (so > 0) sKotu++;
                rap.AppendLine("portre maskot · şampiyon " + (n + 1) + " " + st.isim + " · " + PlayerView.ModelAd(g) + " + " + g.sapka + " · " + s + (so > 0 ? " SORUN" : "")); yield return Cek("pt_m" + (n + 1) + "_" + PlayerView.ModelAd(g) + "_" + g.sapka); af.TaniDt = -1;
            }
            rap.AppendLine("portre özet · şapkalı maskot sahnesi " + (sTop - sKotu) + "/" + sTop + " temiz");
            rap.AppendLine("portre özet · portre = sahne " + ayni + "/" + top + " · eskiden ayrışan " + eskiFark + " · maçtaki portre = kort " + mAyni + "/" + mTop + " · sayfadaki kart " + kAyni + "/" + kTop + (ayni == top && mAyni == mTop && kAyni == kTop ? " · TEMİZ" : " · SORUN"));
            Guvenli.test = false; Ayar.gear.eko.xp = xp0; Ayar.ilerleme = p0; Ayar.dil = d0; Ayar.model = m0; Ayar.gear.renk = r0; Ayar.GearHesap(); Ayar.antrenman = an0; yield return Boyut(yw, yh); ui.Kirlet(); root.AnaMenu(); yield return Bekle(5);
        }
    }
}
