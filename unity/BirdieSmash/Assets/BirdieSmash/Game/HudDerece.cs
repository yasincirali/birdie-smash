// Dereceli maç sonu anı (2026-12-19, gelişim belgesi madde 8: "akan kupa sayacı, lig çubuğu, terfi/düşme anı; altı lig için ayrı
// amblem"). Önce dereceli kartta kupa değişimi yalnız dipnotta tek satırdı ("+24 kupa · Altın II", GameRoot.EndMatchOnline).
// Şimdi skorun altında kendi kutusu: solda lig amblemi (Game/LigAmblem), ortada lig adı, sağda akan kupa sayacı ve farkı;
// altında ligin tabanından bir sonraki lige çubuk (kademe sınırları iki ince çentik). Sahne sırası (Hud.cs §10.4 bir anda tek
// hareket): önce kupa akar ve çubuk dolar (DER_SURE), terfi ya da kademe değiştiyse şerit gelir, sonra Tüy ve XP (TuyBasT kayar).
//   · Terfi: çubuk eski ligin sonuna kadar dolar, amblem yenisine yaylanarak döner, limon şerit "▲ Terfi · Platin III";
//     menünün "odul" sesi + "ralli" titreşimi (seviye şeridiyle aynı dil: senin ilerlemen limon, §8.1).
//   · Kademe yükseldi: "▲ Altın II'ye çıktın" (tık sesi). Kademe indi: soluk satır "▼ Altın III'e indin · lig tabanın korunur"
//     (suçlamayan ilke, Core/Lig: lig tabanının altına inilmez, o yüzden ligden düşme maç sonunda görülmez).
//   · Yerleşme: beş yuva, bu maçınki dolarak gelir; beşinci maçta "Ligin belli oldu" şeridi ve kupa 0'dan akar.
//   · Kazanç/kayıp yalnız renkle değil: ▲/▼ ve +/− işareti (§8.2.5). Hareketi azaltta son hâl, şerit yalnız solar.
// Veri: GameRoot.dereceAni (Core/LigAni, Derece.Uygula). Ayrı dosya: Hud.cs aynı gün maç HUD'u işinde değişiyor; burada yalnız
// bu kutu var, Hud.cs'te üç bağlantı satırı (TuyBasT, SahneSonT, Over) ve SonucZaman'da ses.
using BirdieSmash.Core;
using UnityEngine;

namespace BirdieSmash.Game
{
    public partial class Hud
    {
        const float DER_SURE = .9f, DER_SERIT = .35f;
        bool DereceSeritVar(LigAni a) { return a != null && (a.tur == LigAniTur.Terfi || a.tur == LigAniTur.KademeUst || a.tur == LigAniTur.KademeAlt || a.tur == LigAniTur.YerlesmeBitti || a.tur == LigAniTur.Dusme); }
        // Sahnedeki payı: Tüy bu kadar sonra başlar (TuyBasT). Kutu yoksa 0 (öbür maç sonları değişmez).
        float DereceSure() { var a = root.dereceAni; return a == null ? 0 : DER_SURE + (DereceSeritVar(a) ? DER_SERIT + .15f : 0) + .1f; }
        float DereceBasT() { return YildizAn(YeniYildizSon()); }
        float derSesT0 = -99; bool derSesCaldi;
        void DereceZaman(float t)
        {
            var a = root.dereceAni; if (a == null) return;
            if (derSesT0 != overT0) { derSesT0 = overT0; derSesCaldi = !DereceSeritVar(a); }
            if (derSesCaldi || t < (Ayar.reduce ? .25f : DereceBasT() + DER_SURE)) return;
            derSesCaldi = true;
            if (a.tur == LigAniTur.Terfi || a.tur == LigAniTur.YerlesmeBitti) { root.sfx.UiSes("odul"); Yerel.Hap("ralli"); }
            else if (a.tur == LigAniTur.KademeUst) { root.sfx.Tik(1320); Yerel.Hap("tick"); }
        }

        // Kutunun kendi taban stilleri: Stil() önbelleğindeki paylaşılan stil değiştirilmez (hizası öbür satırları bozardı). Taban stiller
        // ölçek/dil değişince (AStil yeniden kurar, aIz yeni nesne) yeniden türetilir.
        GUIStyle dzBaz, dSag, dSol, dBas;
        void DerStil()
        {
            if (dzBaz == aIz && dSag != null) return; dzBaz = aIz;
            dSag = new GUIStyle(aIz) { alignment = TextAnchor.MiddleRight, wordWrap = false };
            dSol = new GUIStyle(aIz) { alignment = TextAnchor.UpperLeft, wordWrap = true };
            dBas = new GUIStyle(aLv) { alignment = TextAnchor.MiddleLeft, wordWrap = false };
        }
        // Kutu: döner y. t: sahne saati (Over'daki t), rm: hareketi azalt, al: kart solması.
        float DereceCiz(float x, float y, float w, float s, float t, bool rm, float al)
        {
            var a = root.dereceAni; if (a == null) return y; DerStil();
            float p = 14 * s, em = 46 * s, rh = 26 * s, t0 = DereceBasT();
            float e = rm ? 1 : Mathf.Clamp01((t - t0) / DER_SURE), es = rm ? 1 : Mathf.SmoothStep(0, 1, e);
            bool yer = a.tur == LigAniTur.Yerlesme, serit = DereceSeritVar(a);
            float sa = !serit ? 0 : rm ? al : Mathf.Clamp01((t - t0 - DER_SURE) / .25f);
            float srH = serit ? 34 * s : 0, cubH = yer ? 14 * s : 10 * s, altH = aIz.CalcHeight(Ic("Ag"), w);
            float h = p + Mathf.Max(em, rh * 2) + 10 * s + cubH + 6 * s + altH + (serit ? 8 * s + srH : 0) + p;
            var r = new Rect(x, y, w, h); KutuCiz(r, aKutuS, al);
            float yy = y + p, rx = x + w - p;

            // amblem: terfide çubuk eski ligin sonuna gelince (e = .6) yenisine yaylanarak döner; yerleşme bitince ilk kez belirir
            int kupaG = yer ? 0 : Mathf.RoundToInt(Mathf.Lerp(a.kupaOnce, a.kupaSonra, es));
            const float DON = .6f; bool donmus = a.tur != LigAniTur.Terfi || e >= DON;
            int ligG = yer ? -1 : donmus ? a.ligSonra : a.ligOnce;
            float esc = 1;
            if (!rm && a.tur == LigAniTur.Terfi && e >= DON) esc = Mathf.LerpUnclamped(1.35f, 1, GeriYay(Mathf.Clamp01((t - t0 - DER_SURE * DON) / .35f)));
            if (!rm && a.tur == LigAniTur.YerlesmeBitti) esc = Mathf.LerpUnclamped(.4f, 1, GeriYay(Mathf.Clamp01((t - t0) / .45f)));
            var er = new Rect(x + p, yy + (Mathf.Max(em, rh * 2) - em) / 2, em, em); var m0 = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(esc, esc), er.center);
            if (ligG >= 0) Tex(er, LigAmblem.Doku(ligG), new Color(1, 1, 1, al));
            else Tex(new Rect(er.x + em * .15f, er.y + em * .15f, em * .7f, em * .7f), Ikonlar.Kupa, new Color(A_ALTIN.r, A_ALTIN.g, A_ALTIN.b, al));
            GUI.matrix = m0;

            float lx = x + p + em + 12 * s;
            string ust = yer ? L.T("Yerleşme maçı {0}/{1}", a.mac, Lig.YERLESTIRME) : L.T(Lig.Ad(kupaG));
            string alt0 = yer ? L.T("Ligin {0} maç sonra belli olur", Lig.YERLESTIRME - a.mac) : L.T("Dereceli lig");
            // sağ: akan kupa ve fark (yerleşmede kupa gizli, sayı yok)
            float sw = 0;
            if (!yer)
            {
                string ks = kupaG.ToString(); var kst = aSayi; sw = kst.CalcSize(Ic(a.kupaSonra.ToString())).x + 4 * s;   // genişlik son değerden: sayı akarken titremez
                Yaz(new Rect(rx - sw, yy, sw, rh + 6 * s), ks, kst, A_YAZI, al);
                if (a.tur != LigAniTur.YerlesmeBitti)
                {
                    bool art = a.fark >= 0; string fs = (art ? "▲ +" : "▼ −") + Mathf.Abs(Mathf.RoundToInt(a.fark * es));
                    var fst = Stil(dSag, Mathf.RoundToInt(13 * aK));
                    { var fc = art ? A_LIMON : A_SOLUK; fc.a *= al; SimgeliYaz(new Rect(rx - sw - 40 * s, yy + rh + 4 * s, sw + 40 * s, rh - 6 * s), fs, fst, fc); }   // 2026-12-28: ▲ ▼ yazı tiplerinde yok, çizilmiş ok
                }
                else { var fst = Stil(dSag, Mathf.RoundToInt(12 * aK)); Yaz(new Rect(rx - sw - 40 * s, yy + rh + 4 * s, sw + 40 * s, rh - 6 * s), L.T("kupa"), fst, A_SOLUK, al); }
            }
            float mw = rx - (sw > 0 ? sw + 46 * s : 0) - lx;
            var ust_ = Sigdir(Stil(dBas, Mathf.RoundToInt(17 * aK)), ust, mw);
            Yaz(new Rect(lx, yy, mw, rh + 4 * s), ust, ust_, A_YAZI, al);
            var a0 = Stil(dSol, Mathf.RoundToInt(12 * aK));
            Yaz(new Rect(lx, yy + rh + 2 * s, mw, rh), alt0, a0, A_SOLUK, al);
            yy += Mathf.Max(em, rh * 2) + 10 * s;

            if (yer)
            {   // beş yuva: oynanmış dolu limon (senin ilerlemen), bu maçınki dolarak gelir; yuva biçimi + sayı başlıkta (yalnız renk değil)
                int n = Lig.YERLESTIRME; float g = 8 * s, yw = (w - 2 * p - g * (n - 1)) / n;
                for (int i = 0; i < n; i++)
                {
                    var br = new Rect(x + p + i * (yw + g), yy, yw, cubH); Fill(br, new Color(1, 1, 1, .12f * al));
                    float d = i < a.mac - 1 ? 1 : i == a.mac - 1 ? es : 0;
                    if (d > 0) Fill(new Rect(br.x, br.y, br.width * d, br.height), new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, al));
                }
                yy += cubH + 6 * s;
                var yz = Stil(dSol, Mathf.RoundToInt(12 * aK));
                Yaz(new Rect(x + p, yy, w - 2 * p, altH), L.T("Kupa ve lig yerleşmeden sonra görünür."), yz, A_SOLUK, al);
                return y + h + 10 * s;
            }

            // lig çubuğu: ligin tabanı → sonraki lig. Terfide önce eski ligde sona kadar, sonra yeni ligde 0'dan.
            float oOnce = a.tur == LigAniTur.YerlesmeBitti ? 0 : LigAni.Oran(a.kupaOnce), oSonra = LigAni.Oran(a.kupaSonra), dol;
            if (a.tur == LigAniTur.Terfi) dol = e < DON ? Mathf.Lerp(oOnce, 1, Mathf.SmoothStep(0, 1, e / DON)) : Mathf.Lerp(0, oSonra, Mathf.SmoothStep(0, 1, (e - DON) / (1 - DON)));
            else dol = Mathf.Lerp(oOnce, oSonra, es);
            var bar = new Rect(x + p, yy, w - 2 * p, cubH);
            Fill(bar, new Color(1, 1, 1, .12f * al)); Fill(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(dol), bar.height), new Color(A_LIMON.r, A_LIMON.g, A_LIMON.b, al));
            if (ligG < Lig.LIGLER.Length - 1)   // kademe sınırları (III | II | I): mürekkep çentik, dolu ve boş kısımda okunur
                for (int c = 1; c <= 2; c++) Fill(new Rect(bar.x + bar.width * c / 3f - 1 * s, bar.y, 2 * s, bar.height), new Color(A_CTA_MUREKKEP.r, A_CTA_MUREKKEP.g, A_CTA_MUREKKEP.b, .55f * al));
            yy += cubH + 6 * s;
            int st = LigAni.SonrakiTaban(kupaG);
            string ss = st < 0 ? L.T("En üst lig") : L.T("{0} ligine {1} kupa", L.T(Lig.LIGLER[Lig.LigNo(kupaG) + 1].ad), Mathf.Max(0, st - kupaG));
            var ast = Stil(dSag, Mathf.RoundToInt(12 * aK));
            Yaz(new Rect(x + p, yy, w - 2 * p, altH), ss, ast, A_SOLUK, al);
            yy += altH;

            if (serit)
            {
                yy += 8 * s;
                string sm; bool iyi = a.tur != LigAniTur.KademeAlt && a.tur != LigAniTur.Dusme;
                switch (a.tur)
                {
                    case LigAniTur.Terfi: sm = "▲ " + UiKok.Buyuk(L.T("Terfi")) + " · " + L.T(Lig.Ad(a.kupaSonra)); break;
                    case LigAniTur.YerlesmeBitti: sm = L.T("Ligin belli oldu: {0}", L.T(Lig.Ad(a.kupaSonra))); break;
                    case LigAniTur.KademeUst: sm = "▲ " + L.T("{0} kademesine çıktın", L.T(Lig.Ad(a.kupaSonra))); break;
                    case LigAniTur.KademeAlt: sm = "▼ " + L.T("{0} kademesine indin · lig tabanın korunur", L.T(Lig.Ad(a.kupaSonra))); break;
                    default: sm = "▼ " + L.T("{0} ligine indin", L.T(Lig.Ad(a.kupaSonra))); break;
                }
                float ssc = rm || !iyi ? 1 : Mathf.LerpUnclamped(1.25f, 1, GeriYay(Mathf.Clamp01((t - t0 - DER_SURE) / DER_SERIT)));
                var sr = new Rect(x + p, yy, w - 2 * p, srH); var m1 = GUI.matrix; GUIUtility.ScaleAroundPivot(new Vector2(ssc, ssc), sr.center);
                if (iyi) KutuCiz(sr, aKutuSen, sa);
                var sst = Sigdir(Stil(aLv, Mathf.RoundToInt((iyi ? 15 : 13) * aK)), sm, sr.width - 16 * s);
                { var sc = iyi ? A_LIMON : A_SOLUK; sc.a *= sa; SimgeliYaz(new Rect(sr.x + 8 * s, sr.y, sr.width - 16 * s, srH), sm, sst, sc); }
                GUI.matrix = m1;
            }
            return y + h + 10 * s;
        }
    }
}
