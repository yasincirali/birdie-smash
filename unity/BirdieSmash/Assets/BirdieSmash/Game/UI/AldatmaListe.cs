// Aldatıcı vuruşlar listesi (2026-10-26, Core/Aldatma; Antrenman sayfasının altında). Neden Antrenman: aldatma bir beceridir,
// ödül ya da eşya değil; oyuncu onu "ne öğrenebilirim" sorusunun yanında arar. Profil istatistik sayfası, Soyunma odası
// ekipman sayfası olarak kalır (ikisinin düzenine dokunulmadı).
// Her vuruş bir kart: adı, durumu (Açık ✓ / kilit + "Sv n"), ne yaptığı; açıksa tek satır "Pozisyon · Jest", kilitliyse yalnız
// eksik kapı ✗ ile (2026-11-15; önce dört sabit satırdı). Durum hiçbir yerde yalnız renkle verilmez (✓/✗ ve kelime). Satırlar bilgi
// (ekran okuyucu tek etiketle okur); dokunulur olan yalnız ekipmanı eksik satır (Atölye) ve grubun sonundaki "Görevde dene".
// 2026-12-03: kartlar tek liste grubunun satırları oldu (aşağıda AldatmaBolum).
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        void AldatmaBolum(VisualElement c)
        {
            c.Add(Grup(L.T("Aldatıcı vuruşlar")));
            // 2026-11-15 inceleme #4: giriş üç fikirli 3 satırdı; tek cümle. "Bonus yok, tutmazsa normal vuruş" kartlarda zaten okunuyor.
            // 2026-12-03 inceleme (fikir 22:06 #4): giriş 13 → 12 (§10.3 basamağı).
            var ac = Yazi(L.T("Seviye, ekipman ve pozisyon tutunca maçta ◆ ile görünür."), 12, "soluk"); Erisim.Etiket(ac, ac.text, "metin"); c.Add(ac);
            int sv = Ayar.gear != null ? Ayar.gear.Seviye() : 1; var gs = Ayar.GS;
            // 2026-12-03 inceleme (fikir 22:06 #2): altı kilit aynı ağırlıktaydı ("Sv 15" ile "Sv 25" aynı uzaklıkta). Yalnız sıradaki
            // açılış "n seviye kaldı" der (Clash/Brawl yol ekranı kalıbı), ötekiler "Sv n" kalır; olgu, baskı değil.
            int sira = 99; foreach (var t in Aldatma.Liste) if (t.sv > sv && t.sv < sira) sira = t.sv;
            // 2026-12-03 inceleme (fikir 22:06 #4, §6.4): her vuruş ayrı "dugum" (Kariyer yol düğümü) cam kartıydı; altı kenar alt alta
            // ilerleme yolu gibi okunuyordu. Liste = tek grup, satırlar arası ayırıcı (Ayarlar ile aynı ListeGrup).
            var satirlar = new System.Collections.Generic.List<VisualElement>(); bool acikVar = false;
            foreach (var t in Aldatma.Liste) { satirlar.Add(AldatmaKart(t, sv, gs, t.sv == sira)); acikVar |= sv >= t.sv && Aldatma.Ekipman(t, gs); }
            // 2026-12-03 inceleme (fikir 22:06 #1): açık kart çıkmaz sokaktı (adı ve jesti okunuyor, deneyecek yer yok; jest en zor
            // öğrenilen girdi). Nasıl oynanır'daki "Görevde dene" ile aynı görev kartı (antrenman.json "aldat"). Her açık satıra ayrı
            // bağlantı yerine grubun sonunda tek satır: altı satırın hepsi aynı göreve gidiyor, tekrar gürültü olurdu.
            if (acikVar && Dril.Bul("aldat") != null)
            {
                var d = new VisualElement(); d.AddToClassList("liste-satir"); var dy = Yazi(L.T("Görevde dene ›"), 14, "kalin"); dy.AddToClassList("nasil-dene"); dy.pickingMode = PickingMode.Ignore; d.Add(dy);
                d.AddManipulator(new Clickable(() => { Tik(); DrilKartAc("aldat"); })); Erisim.Etiket(d, L.T("Görevde dene"), "dugme"); satirlar.Add(d);
            }
            c.Add(ListeGrup(satirlar.ToArray()));
        }

        VisualElement AldatmaKart(HileTanim t, int sv, GearStats gs, bool sirada)
        {
            bool svOk = sv >= t.sv, ekOk = Aldatma.Ekipman(t, gs), acik = svOk && ekOk;
            var kart = new VisualElement(); kart.AddToClassList("liste-satir"); kart.AddToClassList("aldatma-satir"); if (!svOk) kart.style.opacity = .85f;
            var r = Satir("basamak-satir"); r.pickingMode = PickingMode.Ignore; kart.Add(r);
            var orta = new VisualElement(); orta.AddToClassList("basamak-orta"); orta.pickingMode = PickingMode.Ignore; r.Add(orta);
            if (K > 1.35f) { r.style.flexWrap = Wrap.Wrap; orta.style.flexBasis = Length.Percent(100); orta.style.marginRight = 0; }   // büyük yazıda durum alta iner, metin sütunu 66 noktaya düşmesin
            var ay = Yazi(L.T(t.ad), 16, "kalin"); SozcukSigdir(ay); orta.Add(ay);
            orta.Add(Yazi(L.T(t.kisa), 14, "soluk"));   // 13 → 14 (§10.3, fikir 22:06 #4)
            string durum = acik ? L.T("Açık") : !svOk ? (sirada ? (t.sv - sv == 1 ? L.T("1 seviye kaldı") : L.T("{0} seviye kaldı", t.sv - sv)) : L.T("Sv {0}", t.sv)) : L.T("Ekipman gerekli");
            if (!svOk) { var dr = Satir("rakip-satir"); dr.pickingMode = PickingMode.Ignore; dr.style.flexShrink = 0f;   // kilit + "Lv 15" daralmasın (2026-10-30 dil turu: İngilizce kabından taşıyordu)
                dr.Add(Ikon(Ikonlar.Kilit, 14, SOLUK)); var dy = Yazi(durum, 12, "durum-kilit"); dy.style.marginLeft = 4; dr.Add(dy); r.Add(dr); }
            else r.Add(acik ? IkonYazi(true, durum, 12, "durum-gecti", SOLUK) : Yazi(durum, 12, "durum-kilit"));
            // 2026-11-20 (fikir 17:06 #2): ✓/✗ öneki metinden kalktı (yazı tipi düşmesi); kapı satırında işaret ikon, okuyucuya söz.
            string s1 = L.T("Seviye") + ": " + (svOk ? L.T("Sv {0}", t.sv) : L.T("Sv {0} gerekli", t.sv));
            string s2 = L.T("Ekipman") + ": " + L.T(t.ekAd);
            string s3 = L.T("Pozisyon") + ": " + L.T(t.konum), s4 = L.T("Jest") + ": " + L.T(t.jest);
            // 2026-11-15 inceleme #4: kart başına dört sabit satır yerine: açık kartta yalnız nasıl yapılır (✓'li iki kapı bilgi taşımıyordu),
            // kilitli kartta yalnız eksik kapı(lar). Ekran okuyucu etiketi tüm bilgiyi okumaya devam eder.
            // 2026-12-05 inceleme (fikir 12:09 #4): seviye kilidini sağdaki durum zaten söylüyor, alt "Seviye: …" satırı tekrar ediyordu;
            // kalktı. Ekipman kilidinde ekipman adı ve Atölye yolu tek satır ("Kesici raket · Atölye'de ›").
            bool atolye = svOk && !ekOk;
            if (acik) kart.Add(Yazi(s3 + " · " + s4, 12, "soluk"));
            else if (!ekOk) kart.Add(IkonYazi(false, atolye ? L.T(t.ekAd) + " · " + L.T("Atölye'de") + " ›" : s2, 12, "soluk", SOLUK));
            // 2026-11-27 inceleme (fikir 07:06 #7): seviyesi yeten ama ekipmanı eksik kart sorunu söyleyip çözüme yol vermiyordu.
            // Yalnız o kart dokunulur ve Atölye'yi açar (Kariyer'deki "Atölye'ye git" ile aynı gerekçe); seviye kilidinin çözümü oynamak.
            if (atolye)
            {
                kart.AddToClassList("dokunulur-satir");   // grup içinde basma = zemin (§6.4), ölçek değil
                kart.AddManipulator(new Clickable(() => { Tik(kart); SekmeAc(Sekme.Atolye); }));
            }
            Erisim.Etiket(kart, L.T(t.ad) + ", " + durum + ". " + L.T(t.kisa) + " " + s1 + ". " + s2 + ". " + s3 + ". " + s4 + (atolye ? ". " + L.T("Atölye'yi aç") : ""), atolye ? "dugme" : "metin");
            return kart;
        }
    }
}
