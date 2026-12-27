// Ders akışı (2026-12-26, Core/Rehber notu): vuruş başına üç basamak.
//   0 İzle        : oyuncunun kendi karakteri vuruşu gerçekten yapar; ekrandaki parmak gerçek hızıyla kayar (Gosteri).
//   1 Dene        : top vuruş yerine gelince oyun durur, hayalet iz yolu gösterir. Zaman baskısı yok.
//   2 Maçtaki gibi: aynı top, oyun durmaz, iz yok.
// Tutmayan vuruşta ne çıktığı ve tek düzeltme söylenir (Rehber.Ipucu). İki ıskada bir basamak geri: 2 → 1, 1 → 0 (yeniden izle).
// İzlerken dokunan oyuncu hemen dener (kimse izlemeye zorlanmaz). Antrenör topu görevlerdeki gibi elle besler (Dril.Besle) ve
// geri oynamaz; topun yeri ve türü derste her seferinde aynı ki değişen tek şey oyuncunun parmağı olsun.
// Maç kuralı, kaydırma eşlemesi ve denge değişmedi: ders yalnız hangi topun geleceğini ve oyunun ne zaman duracağını seçer.
using System;
using System.Collections.Generic;

namespace BirdieSmash.Core
{
    // Ekrandaki öğretici parmak: yolun (Rehber.Yol) o anki yeri. Ders, Nasıl oynanır sahnesi ve hayalet iz aynı nesneyi çizer.
    public class Gosteri
    {
        public Rehber.Iz iz; public string jest; public float T = -1, once = .45f; public bool vurdu;
        public bool Acik { get { return iz != null && T >= 0; } }
        public void Basla(string j, float k, float once_, bool ayna) { jest = j; iz = Rehber.Yol(j, k, ayna); T = 0; once = once_; vurdu = false; }
        public void Kapat() { T = -1; iz = null; vurdu = false; }
        // Yolun hangi örneğindeyiz (−1: parmak henüz yaklaşıyor; n: kalktı).
        public int Yer { get { if (!Acik) return -1; float ms = (T - once) * 1000; if (ms < 0) return -1; for (int i = 0; i < iz.n; i++) if (iz.t[i] > ms) return Math.Max(0, i - 1); return iz.n; } }
        public bool Bitti { get { return Acik && (T - once) * 1000 >= iz.Sure; } }
    }

    public partial class Match
    {
        public readonly Gosteri gosteri = new Gosteri();
        public DersSonuc dersSonuc; public string dersIpucu; public bool dersTuttu; public int dersNo;   // son vuruşun sonucu (HUD kartı); No her vuruşta artar
        public Rehber.Iz dersParmak;   // oyuncunun son kaydırması (topa göre, referans px): hayalet izle yan yana çizilir (Game yazar)
        string[] dersListe; string dersBolum; bool dersDongu; bool dersVurdu, dersOk, dersGosterdi; int dersBos; string dersEl;
        public Vurus DersV { get { var a = OgrA(); return a != null ? a.v : null; } }
        public bool DersGosterim { get { return DersV != null && ogr.asama == 0; } }

        static OgrAdim DersAdim(string id)
        {
            var v = Rehber.Bul(id);
            if (v == null) { foreach (var b in OGR_BILGI) if (b.bilgi == id || b.drill && id == "cagri") return b; throw new InvalidOperationException("Birdie Smash: ders adımı " + id); }
            return new OgrAdim { v = v, bas = v.ad, met = v.nasil, neden = v.zaman, servis = v.servis, besle = v.besle, slice = v.slice, tip = v.tip ?? new[] { v.hile != null ? "hile" : "clear" }, guc = v.guc, iz = v.jest };
        }
        void DersKur(string[] ids, bool dongu)
        {
            ogr.liste = new List<OgrAdim>(); foreach (var id in ids) ogr.liste.Add(DersAdim(id)); dersDongu = dongu; ogr.asama = NisanAdim ? 1 : 0;
        }
        // Nişan ölçümü (2026-12-27, Core/Nisan): üç top durarak, üç top maç hızında; her topta bir hedef parlar. Parmağın yolu gösterilmez,
        // yoksa oyuncunun kendi nişanı değil gösterilen ölçülür. Topun nereye düştüğü sayılmaz: yukarı her kaydırma örnektir.
        public const int NISAN_TOP = 6; static readonly int[] NISAN_SIRA = { -1, 0, 1, 1, -1, 0 };
        bool NisanAdim { get { var a = OgrA(); return a != null && a.v != null && a.v.nisan; } }
        public float[] NisanAlan() { if (!NisanAdim || ogr.n >= NISAN_TOP) return null; float x = Court.MID + NISAN_SIRA[ogr.n] * 1.8f; return Alan4(x - .75f, x + .75f, 2.7f, 4.7f); }   // arka çizgide değil: küçük telefonda ve iPad'de ders kartının altında kalıyordu

        // Top başı: antrenörün yeri, oyuncunun tabanı ve topun oyuncunun hangi yanına geleceği.
        void DersTopBasi()
        {
            var a = OgrA(); var v = a != null ? a.v : null; if (v == null) return;
            dersVurdu = dersOk = dersGosterdi = dersSplit = false; dersSonuc = null; dersIpucu = null; gosteri.Kapat(); dersEl = null; if (v.guc) energy = 1; else if (v.ust != 0 || v.tip != null) energy = 0; me.nefes = 1;
            if (v.servis != null) return;
            drBesleSu = v.besle; op.x = Court.MID; me.x = Court.MID; me.y = Court.NET + 3.4f; me.vx = me.vy = 0;
            string b = v.besle; float ters = Court.MID - me.el * 1.55f;   // oyuncunun backhand yanı
            if (v.nisan) op.y = 1.6f; else if (b == "smash") op.y = 3.0f; else if (b == "gevsek") op.y = Court.NET - 1.6f; else if (b == "file" || b == "bh_file") op.y = Court.NET - 1.0f;
            else if (b == "yarim") op.y = Court.NET - 3.0f; else if (b == "orta") op.y = Court.NET - 2.0f; else op.y = Court.NET - Court.SSL - 1.4f;
            if (b == "file" || b == "gevsek") me.y = Court.NET + 2.2f; else if (b == "yarim") me.y = Court.NET + 3.0f;
            else if (b == "bh_ust") { dersEl = "back"; me.y = Court.NET + 2.6f; } else if (b == "rth") { dersEl = "back"; me.x = Court.MID - me.el * .6f; me.y = Court.NET + 4.6f; }
            else if (b == "drive") me.y = Court.NET + 4.4f; else if (b == "bh_drive") { dersEl = "back"; me.y = Court.NET + 4.4f; } else if (b == "bh_yan") { dersEl = "back"; me.y = Court.NET + 3.2f; } else if (b == "bh_file") { dersEl = "back"; me.y = Court.NET + 2.2f; }
            wait = ogr.asama == 0 ? .75f : .6f;
        }
        // Antrenörün beslemesi: görevlerdeki türler (Dril.Besle), derste sapmasız ve backhand yanına gelenlerle birlikte.
        void DersBesle()
        {
            var v = DersV; float hx = op.x, hy = op.y, hz, vx, vy, vz, ters = -me.el; Emit(Ev.Hit, "op", "drop", hx, hy, 1);
            switch (v.besle)
            {
                // Bandı sıyırıp düşen top (bant üstü 5–15 cm): oyuncu maçtaki gibi bandın altında, raketi önde karşılar. Yüksek gelirse plan onu
                // "öldürülecek top" sayar ve lift ile file dibi öldürme klibiyle gösterilirdi. Push ve aldatmalar bant hizasındaki topu ister.
                case "file" when v.hile == null && v.id != "push": hz = 1.1f; hy += .6f; Shuttle.Aim(hx, hy, hz, Court.MID + .35f * me.el, Court.NET + 1.15f, true, .6f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); break;
                case "file": hz = .5f; Shuttle.Aim(hx, hy, hz, Court.MID + .35f * me.el, Court.NET + (v.hile != null ? 1.1f : .8f), true, v.hile != null ? 1.12f : 1.2f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); break;
                case "bh_file": hz = 1.1f; hy += .6f; Shuttle.Aim(hx, hy, hz, Court.MID + 1.25f * ters, Court.NET + 1.15f, true, .6f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); break;
                case "gevsek": hz = 1.2f; hy += 1.1f; Shuttle.Aim(hx, hy, hz, Court.MID + .3f * me.el, Court.NET + 1.2f, true, 1.02f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drop", false, "good"); break;
                case "yarim": hz = 1.1f; Shuttle.Aim(hx, hy, hz, Court.MID + .4f * me.el, Court.NET + 2.8f, true, .12f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); break;
                case "orta": hz = .9f; Shuttle.Aim(hx, hy, hz, Court.MID + .3f * me.el, Court.NET + 4.2f, true, LIFT_A, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "clear", false, "good"); break;
                case "smash":
                    hz = 2.5f; Shuttle.Aim(hx, hy, hz, Court.MID + .5f * me.el, Court.NET + 3.9f, false, 52 * .72f, out vx, out vy, out vz);
                    if (!FileGecer(hx, hy, hz, vx, vy, vz)) Shuttle.Aim(hx, hy, hz, Court.MID + .5f * me.el, Court.NET + 3.9f, true, .25f, out vx, out vy, out vz);
                    StartFlight("op", vx, vy, vz, hx, hy, hz, false, "smash", false, "good"); break;
                case "drive": hz = 1.25f; Shuttle.Aim(hx, hy, hz, Court.MID + .45f * me.el, Court.NET + 4.6f, true, .1f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); break;
                case "bh_drive": hz = 1.25f; Shuttle.Aim(hx, hy, hz, Court.MID + .75f * ters, Court.NET + 4.6f, true, .1f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); break;
                case "bh_yan": hz = 1.6f; Shuttle.Aim(hx, hy, hz, Court.MID + 1.0f * ters, Court.NET + 5.4f, true, .22f, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "drive", false, "good"); break;
                case "bh_ust": case "rth": hz = 1; Shuttle.Aim(hx, hy, hz, Court.MID + (v.besle == "rth" ? 1.5f : 1.75f) * ters, Court.L - (v.besle == "rth" ? 1.7f : 1.2f), true, v.besle == "rth" ? .95f : LIFT_A, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "clear", false, "good"); break;
                default: hz = 1; Shuttle.Aim(hx, hy, hz, Court.MID + .5f * me.el, Court.L - 1.6f, true, LIFT_A, out vx, out vy, out vz); StartFlight("op", vx, vy, vz, hx, hy, hz, false, "clear", false, "good"); break;
            }
        }

        // Çapraz vuruşun kort yönü (yan/ileri): vuruş noktasından karşı köşeye. Hud aynı yönü ekrana izdüşürüp izi eğer.
        public float DersYon()
        {
            var v = DersV; if (v == null || !v.capraz || s == null) return 0;
            float d = v.jest == "hizli" ? 4.2f : 1.1f, hedef = s.x < Court.MID + .01f && !(Math.Abs(s.x - Court.MID) < .6f && me.el > 0) ? Court.SR - .55f : Court.SL + .55f;
            return (hedef - s.x) / Math.Max(.6f, s.y - (Court.NET - d));
        }

        // Durma anı: planlanan temas noktası (figür yerine varmış, raket yukarıda). Vuruşun koşulu tutmuyorsa bekler.
        bool DersAn(Vurus v, Reach I)
        {
            if (icpt == null || icpt.who != "me" || s.t < icpt.t - .015f) return false;
            if (v.hile != null) return HileDenetle(Aldatma.Bul(v.hile)).ok;
            if (v.ust > 0 && !I.over || v.ust < 0 && I.over) return false;
            if (v.id == "kill") return I.kill; if (v.id == "drive" || v.id == "bh_drive") return !I.lunge && s.z > .8f; if (v.id == "push") return !I.lunge && s.z >= .8f;
            return true;
        }
        // Her karede (Adim, donma denetimi): true = oyun bu karede ilerlemez.
        bool DersDurdur(float dt)
        {
            var a = OgrA(); var v = a.v; bool izle = ogr.asama == 0; if (split && s != null && s.from == "op") dersSplit = true;
            if (ogr.dur)
            {
                if (izle) GosteriYurut(dt); return ogr.dur;
            }
            if (a.servis != null)
            {
                if (izle && s == null && server == "me" && wait <= 0 && !between && svPending == null) { if (!gosteri.Acik && !dersGosterdi) gosteri.Basla(v.jest, hizK, .9f, me.el < 0); GosteriYurut(dt); }
                return false;
            }
            if (izle && gosteri.Acik) { GosteriYurut(dt); return false; }   // parmak kalkarken (vuruştan sonra) söner
            if (ogr.asama == 2 || s == null || s.dead || s.from != "op" || between) return false;
            if (v.split && !split && ogr.top != s)
            {   // rakip vurduğu an: dokunuşun zamanı gösterilir
                if (clock - opHitAt < .06f || clock - opHitAt > .28f) return false;
                ogr.top = s; ogr.dur = true; if (izle) gosteri.Basla("dokun", 1, .35f, false); return true;
            }
            if (v.split && !split || !v.split && ogr.top == s || dersVurdu) return false;
            Reach I; if (!ReachInfo(out I) || !DersAn(v, I)) return false;
            if (v.split && !izle) return false;   // split'ten sonraki vuruş oyuncunun, oyun durmaz
            ogr.top = s; ogr.dur = true; if (izle) gosteri.Basla(v.split ? "orta" : v.jest, hizK, .55f, me.el < 0); return true;
        }
        // Gösterinin saati: parmak yolu biter bitmez aynı kaydırma oyuna verilir (SwipeShot / SwipeServe / OnTouchDown).
        void GosteriYurut(float dt)
        {
            if (!gosteri.Acik) return; gosteri.T += dt;
            if (!gosteri.vurdu && gosteri.Bitti)
            {
                gosteri.vurdu = true; dersGosterdi = true; var a = OgrA(); var v = a.v; var z = gosteri.iz;
                if (a.servis != null) { var g = Rehber.Girdi(z, 40); SwipeServe(z.x[z.n - 1] - z.x[0], z.y[z.n - 1] - z.y[0], g.speed); }
                else if (v.split && gosteri.jest == "dokun") { ogr.dur = false; DoSplit(); }
                else { ogr.dur = false; SwipeShot(Rehber.Girdi(z, 40, DersYon())); }
            }
            if (gosteri.vurdu && (gosteri.T - gosteri.once) * 1000 > gosteri.iz.Sure + 450) gosteri.Kapat();
        }
        // İzlerken ekrana dokunuldu: deneme başlar. Oyun duruyorsa top yerinde kalır, dokunuş oyuncunun vuruşudur.
        public void DersDokun()
        {
            if (!DersGosterim || dersDongu || gosteri.vurdu) return;
            gosteri.Kapat(); ogr.asama = 1; ogr.miss = 0; if (DersV.servis == null && s != null && !ogr.dur) ogr.top = null;
        }
        // Split dersi: oyun rakibin vurduğu anda durur; dokunuş split step'tir ve oyun sürer (GameRoot parmak basınca çağırır).
        public void DersSplitDokun() { var v = DersV; if (v != null && v.split && ogr.dur && !split) DoSplit(); if (v != null && v.split && split) ogr.dur = false; }
        public void DersIzle() { if (DersV == null || dersDongu) return; ogr.asama = 0; ogr.miss = 0; DersYeniTop(); }   // "Bir daha göster"
        // Bu vuruşu geç (öğrenilmiş sayılmaz). Son adımda ders biter.
        public void DersGec() { var a = OgrA(); if (a == null || dersDongu || ogr.bitisT > 0) return; if (a.bilgi != null) { OgrBilgiGec(); return; } OgrIlerle(a, false); DersYeniTop(); }
        void DersYeniTop() { ogr.dur = false; gosteri.Kapat(); if (OgrA() != null && OgrA().bilgi != null) { ogr.dur = true; return; } if (ogr.bitisT > 0) return; between = false; svPending = null; me.svAnim = null; SetupServe(); }

        // Vuruş yapıldı (OgrOlay): ne çıktı, istenen miydi. Basamak top yere değince değişir (DersTopBitti): uçuş izlensin.
        void DersOlay(string tip, string servis, bool slice, bool over_, float sp, bool bh, bool rth, bool tap, float bekle)
        {
            var v = DersV; var r = new DersSonuc { tip = tip, servis = servis, slice = slice, over = over_, sp = sp, bh = bh, rth = rth, tap = tap, split = dersSplit };
            if (s != null && servis == null)
            {
                r.fileTur = s.fileTur; r.dn = Math.Abs(s.hy - Court.NET); var u = Shuttle.Simulate(s.x, s.y, s.z, s.vx, s.vy, s.vz, false, s.kd); r.capraz = Math.Abs(u.x - s.hx) >= YAN_CAPRAZ;
                r.hile = hileYapilan; r.bekleKisa = bekle < Aldatma.BEKLE;
            }
            hileYapilan = null; dersSonuc = r; dersTuttu = dersOk = Rehber.Uyar(v, r); dersVurdu = true; dersNo++; dersIpucu = dersOk ? null : Rehber.Ipucu(v, r);
            if (ogr.asama > 0) Emit(Ev.Gorev, "ogr", dersOk ? "tuttu" : "tutmadi", s != null ? s.x : me.x, s != null ? s.y : me.y);
        }
        string hileYapilan; bool dersSplit;

        // Top bitti (Point başı): basamak ilerler ya da geri iner. Dönen yazı sayı yazısının yerine geçer (null = yazı yok).
        string DersTopBitti(string winner, string why)
        {
            var a = OgrA(); var v = a.v; bool icerde = winner == "me" && dersVurdu;
            if (dersDongu) return "";
            if (v.nisan)
            {
                if (!dersOk) { if (!dersVurdu) dersIpucu = "Top kaçtı: sana gelince kaydır"; return ""; }
                ogr.miss = 0; if (++ogr.n == NISAN_TOP / 2) { ogr.asama = 2; return "Güzel! Şimdi maçtaki gibi"; } if (ogr.n < NISAN_TOP) return "";
                ogr.nisanSonuc = NisanOlcu.Hesapla(ogr.nisan); ogr.nisanBitti = true; bool olcu = ogr.nisanSonuc.var; OgrIlerle(a, true); return olcu ? "Nişanın sana göre ayarlandı" : "Nişanın ölçülemedi, eski ayar sürüyor";
            }
            if (ogr.asama == 0) { if (dersOk || ++dersBos >= 3) { ogr.asama = 1; dersBos = 0; ogr.miss = 0; } return ""; }
            if (dersOk && (icerde || ogr.asama == 1))   // duran topta vuruşun türü yeter; dışarı kaçması ancak maçtaki gibi vururken sayılmaz
            {
                ogr.miss = 0; ogr.n++; if (ogr.asama == 1) { ogr.asama = 2; return "Güzel! Şimdi maçtaki gibi"; }
                OgrIlerle(a, true); return "";
            }
            if (dersOk) return why == "Fileye takıldı" ? "Doğru vuruş, file kaptı: bir daha" : "Doğru vuruş, dışarı kaçtı: bir daha";
            ogr.miss++; if (!dersVurdu) dersIpucu = "Top kaçtı: sana gelince kaydır";
            if (ogr.miss >= 2) { ogr.miss = 0; ogr.asama--; if (ogr.asama == 0) return "Bir daha göstereyim"; return "Bir de duran topta dene"; }
            return "";
        }
    
        // ---- Maç içi koç (yeni oyuncunun ilk maçları) ----
        // Dersler üç vuruşla başlar; gerisi maçta, tam işe yaradığı topta tek satırla tanıtılır. Oyun durmaz, yazı topu örtmez (Hud).
        // Bu top için önerilecek vuruş: topun yeri ve türünden, öğrenilmiş olanlar atlanır; uygun yenisi yoksa null.
        public Vurus KocOner(Func<string, bool> bilinen)
        {
            var I = icpt; if (ogr != null || uzak != null || s == null || s.dead || s.from != "op" || s.serve || I == null || I.who != "me" || I.lunge) return null;
            string[] aday = I.kill ? KOC_KILL : s.type == "smash" ? KOC_SMAC : I.overhead ? (energy >= 1 ? KOC_GUC : KOC_UST) : Math.Abs(I.y - Court.NET) < FILE_BOLGE ? KOC_FILE : s.vurus == "drive" ? KOC_DRIVE : null;
            if (aday != null) foreach (var id in aday) if (!bilinen(id)) return Rehber.Bul(id);
            return null;
        }
        static readonly string[] KOC_KILL = { "kill" }, KOC_SMAC = { "blok", "smac_lift" }, KOC_GUC = { "sicra" }, KOC_UST = { "smac", "drop", "capraz_smac", "atak_clear", "slice" }, KOC_FILE = { "file_dibi", "lift", "capraz_file", "spin_file" }, KOC_DRIVE = { "drive" };
    }
}
