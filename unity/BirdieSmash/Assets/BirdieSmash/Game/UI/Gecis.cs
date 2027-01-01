// Menü geçişleri (2027-01-01, yasin: "her erkan geçişini yumuşak ve kalteli yapmak"). Önce: eski ekran dokunulduğu karede yok oluyor, yenisi boş
// zeminin üstünde beliriyordu (sekmede bir an boş mavi, geri dönüşte tek karede kesme). Şimdi eski ekran, yenisi yerini alana kadar durur:
//   1 sekme → sekme      eski söner, yeni aynı yerde belirir; Oyna'nın sahnesi de onunla söner ya da gelir
//   2 sekme → tam sayfa  sayfa sağdan gelir (.giris, eskisi gibi), altındaki ekran sayfa onu örtene kadar görünür
//   3 tam sayfa → sekme  sayfa geldiği yöne söner, altındaki ekran ilk karede yerinde
//   4, 5 sayfadan sayfaya ileri ve geri: iki sayfa katmanı sırayla kullanılır
// Gezinme beklemez: yeni bir dokunuş süren geçişi bitirir. Yalnız opaklık ve kayma oynar; duran
// ekranın boyu sabitlenir, yerleşim yeniden hesaplanmaz. Hareketi azaltta hiçbiri çalışmaz. Katmanların hareketi satır içi stille yazılır
// (KatmanGir, KatmanCik): kökte bir sınıf değişirse o ekranın bütün öğelerinin stili baştan hesaplanır. Küçük parçalar USS'te (.giris, .cikis).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class UiKok
    {
        // Ekran katmanı. Kapali: geçişte giden ekran. Sönerken basılan düğmesi çalışmaz (Geri hariç: o sıradaki ekranda da aynı işi yapar),
        // ekran okuyucu ve taşma denetimi onu saymaz.
        sealed class Katman : VisualElement
        {
            public bool Kapali; public int Sira;   // Sira: bekleyen adım eskidiyse çalışmaz
            public Katman() { RegisterCallback<PointerDownEvent>(e => { if (!Kapali) return; for (var v = e.target as VisualElement; v != null && v != this; v = v.parent) if (v.ClassListContains("geri-simge")) return; e.StopImmediatePropagation(); }, UnityEngine.UIElements.TrickleDown.TrickleDown); }
        }

        const int GC_AYNI = -1, GC_YOK = 0, GC_SEKME = 1, GC_AC = 2, GC_KAPAT = 3, GC_ILERI = 4, GC_GERI = 5;
        const int GC_KISA = 200, GC_UZUN = 290;   // ms: en uzun USS süresi + girişin iki karesi
        Katman sayfaA, sayfaB, sayfaGiden; bool gecisVar, gcZemin, gcUst, gcCubuk, gcSekmeDon, gcGiris; int gcSekme = -1, gcTur; IVisualElementScheduledItem gecisIs;
        bool uygVar; Sekme uygSekme; string uygTam; int uygDer; readonly Dictionary<string, float> sayfaKay = new Dictionary<string, float>(); float kayHedef;
        RenderTexture gcKopya; Image gcDonuk;

        void SayfaKatmanKur()
        {
            var y = kok.Q<VisualElement>("sayfa"); int i = alan.IndexOf(y); y.RemoveFromHierarchy();
            sayfaB = new Katman { name = "sayfa2" }; sayfaA = new Katman { name = "sayfa" };
            foreach (var k in new[] { sayfaB, sayfaA })
            {
                k.AddToClassList("sayfa"); k.AddToClassList("tam"); k.style.display = DisplayStyle.None; alan.Insert(i, k); var v = k;
                v.RegisterCallback<PointerDownEvent>(e => { if (v != sayfa) return; kenarX = e.position.x - v.worldBound.x < 24 ? e.position.x : -1; kenarDx = 0; kenarHiz = 0; kenarT = Time.realtimeSinceStartup; kenarSurukle = false; }, TrickleDown.TrickleDown);
                v.RegisterCallback<PointerMoveEvent>(e => { if (v == sayfa) KenarSurukle(e.position.x); }, TrickleDown.TrickleDown);
                v.RegisterCallback<PointerUpEvent>(e => { if (v == sayfa) KenarBirak(); }, TrickleDown.TrickleDown);
                v.RegisterCallback<PointerCancelEvent>(e => { if (v == sayfa) KenarBirak(); }, TrickleDown.TrickleDown);
            }
            sayfa = sayfaA;
        }

        bool GecisOlur { get { var h = root.HudKatman; return uygVar && !Ayar.reduce && kuruldu && sonGorunur && root.ekran == Ekran.Menu && !(h != null && h.PerdeVar); } }

        // Uygula'nın başında: nereden nereye gidildiğini bulur, giden ekranı yerinde tutar. Dönüş: geçişin türü.
        int GecisBasla(Sekme s, string tam, bool anim)
        {
            if (uygVar && uygTam == tam && uygSekme == s) return GC_AYNI;
            bool sekmeDon = gecisVar && gcTur == GC_SEKME && gcSekme == (int)s && tam == null;   // sönmekte olan sekmeye geri dönüldü: baştan girmez, kaldığı yerden belirir
            float donus = sekmeDon ? sekmeKok[(int)s].resolvedStyle.opacity : 0, giden = gecisVar ? (uygTam == null ? sekmeKok[(int)uygSekme] : sayfa).resolvedStyle.opacity : 1;   // yarım kalan geçiş bulunduğu yerden sürer
            GecisBitir(); bool olur = GecisOlur && anim; string eTam = uygTam; Sekme eS = uygSekme; int eDer = uygDer; bool vardi = uygVar;
            uygVar = true; uygTam = tam; uygSekme = s; uygDer = gez.Derinlik - (gez.AcikAltSayfa != null ? 1 : 0); gcSekmeDon = vardi && eTam != null && tam == null && s == eS;
            // Sayfanın altında açılan sayfadan dönünce kaydırma yeri kalır.
            kayHedef = 0; if (tam == null) sayfaKay.Clear(); else { if (eTam != null && uygDer > eDer) sayfaKay[eTam] = SayfaKaydirma(); else if (uygDer < eDer && sayfaKay.TryGetValue(tam, out float y)) kayHedef = y; }
            if (!olur) return GC_YOK;
            gecisVar = true; gcTur = eTam == null ? tam == null ? GC_SEKME : GC_AC : tam == null ? GC_KAPAT : uygDer > eDer ? GC_ILERI : GC_GERI;
            if (gcTur == GC_SEKME || gcTur == GC_AC)
            {
                gcSekme = (int)eS; var k = sekmeKok[gcSekme]; BoyTut(k); gcZemin = eS == Sekme.Oyna; gcUst = gcTur == GC_AC;
                if (gcTur == GC_SEKME) { KatmanCik(k, CIK_SEKME, CIK_DUZ, 0, giden); if (sekmeDon) KatmanGir(sekmeKok[(int)s], donus); if (gcZemin) zemin.AddToClassList("cikis"); else if (s == Sekme.Oyna && !sekmeDon) Giris(zemin); }
                else if (gcZemin && tam == Gezinti.ARKADAS) Dondur(afisImg);
            }
            else
            {
                sayfaGiden = (Katman)sayfa; sayfa = sayfaGiden == sayfaA ? sayfaB : sayfaA; BoyTut(sayfaGiden);
                if (gcTur == GC_ILERI) sayfa.PlaceInFront(sayfaGiden); else { sayfa.PlaceBehind(sayfaGiden); KatmanCik(sayfaGiden, CIK_SAYFA, CIK_YUMUSAK, 24, giden); }   // yer değiştiren hep boş katman
                if (eTam == Gezinti.ARKADAS && tam == null && s == Sekme.Oyna) Dondur(slFigur);
            }
            gcGiris = !sekmeDon; gecisIs = kok.schedule.Execute(GecisBitir).StartingIn(gcTur == GC_AC || gcTur == GC_ILERI ? GC_UZUN : GC_KISA); return gcTur;
        }

        // Giden ekran kalkar, sabitlenen her şey USS'teki hâline döner. Süren geçiş yoksa iş yapmaz.
        void GecisBitir()
        {
            if (gecisIs != null) { gecisIs.Pause(); gecisIs = null; } if (!gecisVar) return; gecisVar = false; bool oyna = uygTam == null && uygSekme == Sekme.Oyna;
            if (gcSekme >= 0) { var k = sekmeKok[gcSekme]; KatmanBirak(k); BoyBirak(k); k.style.display = uygTam == null && (int)uygSekme == gcSekme ? DisplayStyle.Flex : DisplayStyle.None; gcSekme = -1; }
            if (uygTam == null) KatmanBirak(sekmeKok[(int)uygSekme]); else KatmanBirak(sayfa);
            if (gcZemin) { gcZemin = false; zemin.RemoveFromClassList("cikis"); if (!oyna) { kok.EnableInClassList("koyu", true); if (afisImg != null) afisImg.style.display = DisplayStyle.None; if (afisZemin != null) afisZemin.style.display = DisplayStyle.None; } }
            if (gcUst) { gcUst = false; ust.style.display = uygTam == null ? DisplayStyle.Flex : DisplayStyle.None; }
            if (gcCubuk) { gcCubuk = false; sekmeCubugu.RemoveFromClassList("cikis"); sekmeCubugu.style.position = StyleKeyword.Null; sekmeCubugu.style.left = sekmeCubugu.style.right = sekmeCubugu.style.bottom = StyleKeyword.Null; SekmeCubuguGorunur(); }
            if (sayfaGiden != null) { var g = sayfaGiden; sayfaGiden = null; g.style.display = DisplayStyle.None; g.Clear(); KatmanBirak(g); BoyBirak(g); }
            if (gcKopya != null) { if (gcDonuk != null) gcDonuk.image = gcDonuk == afisImg ? root.afis.rt : null; gcDonuk = null; RenderTexture.ReleaseTemporary(gcKopya); gcKopya = null; }
        }
        // Giren katman iki kare başlangıç hâlinde durur, sonra USS'teki süreyle oturur. Satır içi değerleri GecisBitir kaldırır.
        void KatmanGir(VisualElement v, float bas = 0)
        {
            bool kay = v == sayfaA || v == sayfaB; int no = ++((Katman)v).Sira; v.style.transitionDuration = SURE_SIFIR; v.style.opacity = bas; if (kay) v.style.translate = new Translate(24, 0, 0);
            v.schedule.Execute(() => { if (((Katman)v).Sira != no) return; v.style.transitionDuration = StyleKeyword.Null; v.style.opacity = 1f; if (kay) v.style.translate = new Translate(0, 0, 0); }).StartingIn(33);
        }
        static readonly List<TimeValue> CIK_SEKME = new List<TimeValue> { new TimeValue(.12f, TimeUnit.Second) }, CIK_SAYFA = new List<TimeValue> { new TimeValue(.17f, TimeUnit.Second) }, CIK_ICERIK = new List<TimeValue> { new TimeValue(.1f, TimeUnit.Second) };
        static readonly List<EasingFunction> CIK_DUZ = new List<EasingFunction> { new EasingFunction(EasingMode.Linear) }, CIK_YUMUSAK = new List<EasingFunction> { new EasingFunction(EasingMode.EaseInOut) };
        static void KatmanCik(VisualElement v, List<TimeValue> sure, List<EasingFunction> egri, float kay, float bas = 1)
        {
            ((Katman)v).Sira++; if (bas < .99f) { v.style.transitionDuration = SURE_SIFIR; v.style.opacity = bas; } v.style.transitionDuration = sure; if (egri != null) v.style.transitionTimingFunction = egri; v.style.opacity = 0f; if (kay != 0) v.style.translate = new Translate(kay, 0, 0);
        }
        static void KatmanBirak(VisualElement v)
        {
            ((Katman)v).Sira++; v.style.transitionDuration = StyleKeyword.Null; v.style.transitionTimingFunction = StyleKeyword.Null; v.style.opacity = StyleKeyword.Null; v.style.translate = StyleKeyword.Null;
        }
        static void BoyTut(VisualElement v) { float h = v.layout.height; if (h > 1) { v.style.bottom = StyleKeyword.Auto; v.style.height = h; } ((Katman)v).Kapali = true; }
        static void BoyBirak(VisualElement v) { v.style.bottom = StyleKeyword.Null; v.style.height = StyleKeyword.Null; ((Katman)v).Kapali = false; }
        // Oyna ile Çevrimiçi aynı kamerayı ve dokuyu kullanır: giden ekran geçiş boyunca son karenin kopyasını gösterir (≤ .3 sn).
        void Dondur(Image im)
        {
            var r = root.afis != null ? root.afis.rt : null; if (im == null || r == null || !r.IsCreated()) return; var once = RenderTexture.active;
            gcKopya = RenderTexture.GetTemporary(r.width, r.height, 0, r.format); Graphics.Blit(r, gcKopya); RenderTexture.active = once; gcDonuk = im; im.image = gcKopya;
        }

        // Çevrimiçi sekme çubuğunun yerini de kullanır: çubuk yerleşimden hemen çıkar ama yerinde söner; dönüşte belirir.
        bool CubukVar { get { return sekmeCubugu.style.display.keyword == StyleKeyword.Undefined && sekmeCubugu.style.display.value == DisplayStyle.Flex; } }
        void CubukGecis(bool once, int tur)
        {
            bool simdi = CubukVar; if (once == simdi || tur == GC_AYNI || !GecisOlur || sekmeBekle) return;
            if (simdi) { Giris(sekmeCubugu); return; } if (tur == GC_YOK) return;
            gcCubuk = true; var c = sekmeCubugu; c.style.display = DisplayStyle.Flex; c.style.position = Position.Absolute; c.style.left = c.style.right = c.style.bottom = 0f; c.AddToClassList("cikis");
        }

        // Alan yer değiştirince (üstteki reklam bandı yalnız Oyna'da) içerik sıçramaz: eski yerinden yenisine kayar. Yerleşim bir kez değişir.
        void AlanKay()
        {
            if (!GecisOlur || alan == null || !(alan.layout.height > 1)) return; float y0 = alan.layout.y; EventCallback<GeometryChangedEvent> yer = null;
            yer = e =>
            {
                alan.UnregisterCallback(yer); float d = y0 - alan.layout.y; if (Mathf.Abs(d) < 1) return;
                alan.style.transitionDuration = SURE_SIFIR; alan.style.translate = new Translate(0, d, 0);
                alan.schedule.Execute(() => { alan.style.transitionDuration = StyleKeyword.Null; alan.style.translate = StyleKeyword.Null; }).StartingIn(20);
            };
            alan.RegisterCallback(yer);
        }

        float SayfaKaydirma() { var sv = sayfa.Q<ScrollView>(null, "govde-kaydir") ?? sayfa.Q<ScrollView>(); return sv != null ? sv.scrollOffset.y : 0; }

        // Aynı kabın içinde içerik değişimi (Kariyer şeridi): eskisi yerinde söner, yenisi belirir.
        void IcerikGecis(Katman eski, Katman yeni)
        {
            if (eski == null || eski.parent == null) return; if (Ayar.reduce) { eski.RemoveFromHierarchy(); return; }
            foreach (var o in new List<VisualElement>(eski.parent.Children())) if (o != eski && o != yeni && o.ClassListContains("icerik-degisen")) o.RemoveFromHierarchy();   // önceki geçişten kalan
            var l = eski.layout; eski.Kapali = true; eski.style.position = Position.Absolute; eski.style.left = l.x; eski.style.top = l.y; eski.style.width = l.width; eski.style.height = l.height; KatmanCik(eski, CIK_ICERIK, null, 0); KatmanGir(yeni);
            int no = yeni.Sira; yeni.schedule.Execute(() => { eski.RemoveFromHierarchy(); if (yeni.Sira == no) KatmanBirak(yeni); }).StartingIn(GC_KISA);
        }
    }
}
