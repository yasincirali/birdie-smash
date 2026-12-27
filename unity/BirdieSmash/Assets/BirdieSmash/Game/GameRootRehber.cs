// Dersler ve "Nasıl oynanır" sahnesi (2026-12-26, Core/Rehber ve Core/Ders notları). GameRoot'un ders tarafı burada; ana dosyada
// yalnız çağrılar var.
//   · Öğrenilen vuruşlar cihazda (tuytop_ogrenilen) ve bulut kaydında: ders kaldığı yerden sürer, geri alınmaz, ödülü yok.
//   · Sahne: sayfanın üstündeki canlı gösterim. Ayrı bir figür ya da çizim yok: aynı kort, oyuncunun kendi karakteri ve gerçek maç
//     çekirdeği (dersDongu), ayrı bir kamera küçük bir dokuya çizer. Ana kamera menüde yine çizmez (UiKok.SahneCiz); sayfa kapanınca
//     kamera kapanır, doku bırakılır. Bekleyen maça (Maça devam et) dokunulmaz: sahnenin kendi Match'i var.
using System.Collections.Generic;
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class GameRoot
    {
        // ---- öğrenilen vuruşlar ----
        const string OGRENILEN = "tuytop_ogrenilen", KOC_ANAHTAR = "tuytop_koc";
        static HashSet<string> ogrenilen;
        public static HashSet<string> Ogrenilen
        {
            get
            {
                if (ogrenilen == null) { ogrenilen = new HashSet<string>(); foreach (var x in PlayerPrefs.GetString(OGRENILEN, "").Split(',')) if (Rehber.Bul(x) != null) ogrenilen.Add(x); }
                return ogrenilen;
            }
        }
        public static void OgrenilenYenile() { ogrenilen = null; }   // bulut kaydı yüklendi (Ayar.Yukle) ya da ekran turu
        static void Ogrendi(string id)
        {
            if (!Ogrenilen.Add(id)) return;
            var l = new List<string>(); foreach (var v in Rehber.LISTE) if (ogrenilen.Contains(v.id)) l.Add(v.id);
            PlayerPrefs.SetString(OGRENILEN, string.Join(",", l.ToArray())); Ayar.KaydetSonra();
        }
        public static int OgrenilenSay(string grup) { int n = 0; foreach (var v in Rehber.LISTE) if ((grup == null || v.grup == grup) && Ogrenilen.Contains(v.id)) n++; return n; }

        // ---- ders ----
        string[] dersIds; string dersBolum; int dersKayit; Training dersO;
        public void DersOyna(string grup) { hud.Perde(() => DersBaslat(Rehber.Adimlar(grup, Ogrenilen).ToArray(), grup)); }
        public void DersVurus(string id) { if (Rehber.Bul(id) != null) hud.Perde(() => DersBaslat(new[] { id }, null)); }
        public void DersBaslat(string[] ids, string grup)
        {
            var o = Secenek(true); o.easy = true; o.ders = ids; o.dersBolum = grup; dersIds = ids; dersBolum = grup;
            mod = Mod.Normal; MacKur(seed++ * 7919 + (int)(Time.realtimeSinceStartup * 1000), o);
        }
        // Menüden açılan ders mi (ilk açılış değil): bitince ya da bırakılınca Nasıl oynanır sayfasına, kaldığı vuruşa döner.
        public bool DersMi { get { var o = match != null ? match.ogr : null; return o != null && o.dril == null && !o.kisa; } }
        void DersBit(bool tamam)
        {
            if (dersIds != null && dersIds.Length == 1 && dersIds[0] == Rehber.NISAN.id) { hud.Perde(() => { AnaMenu(); if (ui != null) ui.AyarlarAc(); }); return; }   // nişan ölçümü Ayarlar'dan açılır, oraya döner
            var o = match.ogr; string son = o.ogrenilen.Count > 0 ? o.ogrenilen[o.ogrenilen.Count - 1] : dersIds != null ? dersIds[0] : null, grup = dersBolum;
            if (tamam) { OlcumUnity.MacBitti(this, true); if (grup != null && OgrenilenSay(grup) >= Rehber.Gruptan(grup).Count) Basarim.Ver(Basarim.ANTRENMAN); }   // "Antrenmanı atlamadan bitir": bir bölümün bütün vuruşları
            hud.Perde(() => { if (tamam) ekran = Ekran.Bitti; AnaMenu(); if (ui != null) ui.RehberAc(son, tamam ? grup : null); });
        }
        // Kare başı (Update, maç adımından sonra): yeni öğrenilen vuruş kaydedilir, oyuncunun son kaydırması hayalet izle karşılaştırma için saklanır.
        void DersTik()
        {
            var M = match; var o = M != null ? M.ogr : null; if (o == null) { dersO = null; return; }
            if (o != dersO) { dersO = o; dersKayit = 0; dersIzNo = M.dersNo; }
            while (dersKayit < o.ogrenilen.Count) Ogrendi(o.ogrenilen[dersKayit++]);
            if (M.dersNo != dersIzNo && M.dersTuttu && M.DersV != null && M.DersV.nisan && nisanVar) o.nisan.Add(nisanSon);
            if (o.nisanBitti) { o.nisanBitti = false; if (o.nisanSonuc.var) Ayar.NisanYaz(o.nisanSonuc); }
            if (M.dersNo == dersIzNo) return; dersIzNo = M.dersNo; M.dersParmak = null;
            if (o.asama == 0 || input.tam.Count < 2) return;
            Vector2 m = input.p0; if (M.s != null && M.s.from == "me" && !M.s.serve) m = RefPos(cam.WorldToScreenPoint(Kit.W(M.s.hx, M.s.hy, M.s.hz)));
            var t = input.tam; var z = new Rehber.Iz { n = t.Count, x = new float[t.Count], y = new float[t.Count], t = new float[t.Count] };
            for (int i = 0; i < z.n; i++) { z.x[i] = t[i].x - m.x; z.y[i] = t[i].y - m.y; z.t[i] = t[i].z - t[0].z; }
            M.dersParmak = z;
        }
        int dersIzNo;

        // ---- maç içi koç (Core/Ders.KocOner) ----
        // Yalnız ilk maçlarda (3 galibiyete dek), rallide en çok bir öneri, her vuruş cihazda en çok iki kez. Vuruşu maçta yapan öğrenmiş sayılmaz;
        // öneri yalnız azalır.
        Dictionary<string, int> kocSay; Shuttle kocTop; int kocRalli = -1; public Vurus Koc; public float KocT;
        void KocTik(float dt)
        {
            var M = match; if (Koc != null) { KocT -= dt; if (KocT <= 0 || M == null || M.between) Koc = null; }
            if (M == null || M.ogr != null || mod == Mod.Online || Ayar.wins >= 3 || !Ayar.antrenman || M.s == null || M.s == kocTop || M.s.from != "op") return;
            kocTop = M.s; if (kocRalli == M.sc[0] * 100 + M.sc[1]) return;
            if (kocSay == null) { kocSay = new Dictionary<string, int>(); foreach (var x in PlayerPrefs.GetString(KOC_ANAHTAR, "").Split(',')) if (x.Length > 2) { int n; if (int.TryParse(x.Substring(x.Length - 1), out n)) kocSay[x.Substring(0, x.Length - 2)] = n; } }
            var v = M.KocOner(id => { int n; return Ogrenilen.Contains(id) || kocSay.TryGetValue(id, out n) && n >= 2; }); if (v == null) return;
            kocRalli = M.sc[0] * 100 + M.sc[1]; int k; kocSay.TryGetValue(v.id, out k); kocSay[v.id] = k + 1; Koc = v; KocT = 3.2f;
            var l = new List<string>(); foreach (var kv in kocSay) l.Add(kv.Key + ":" + kv.Value); PlayerPrefs.SetString(KOC_ANAHTAR, string.Join(",", l.ToArray())); Ayar.KaydetSonra();
        }

        // ---- Nasıl oynanır sahnesi ----
        public class RehberSahne { public Match M; public string id; public Camera kam; public RenderTexture rt; public Vector3 p, b; public bool oturdu, alcak; public float gecis; public Shuttle son; }
        public RehberSahne Sahne;
        // Sayfa açılınca ve başka vuruş seçilince. en/boy: sayfadaki alanın pikseli.
        public void SahneAc(string id, int en, int boy)
        {
            en = Mathf.Clamp(en, 64, 1600); boy = Mathf.Clamp(boy, 64, 1200);
            if (Sahne == null)
            {
                var g = new GameObject("rehber_kamera"); g.transform.SetParent(transform, false); var c = g.AddComponent<Camera>(); c.CopyFrom(cam); c.cullingMask = ~0; c.depth = cam.depth - 1; c.ResetProjectionMatrix();
                Sahne = new RehberSahne { kam = c };
            }
            var S = Sahne; if (S.rt == null || S.rt.width != en || S.rt.height != boy)
            {
                if (S.rt != null) { S.kam.targetTexture = null; S.rt.Release(); Destroy(S.rt); }
                S.rt = new RenderTexture(en, boy, 24, RenderTextureFormat.ARGB32) { name = "rehber_sahne", antiAliasing = Mathf.Max(1, QualitySettings.antiAliasing) }; S.kam.targetTexture = S.rt; S.kam.aspect = en / (float)boy;
            }
            if (S.id != id || S.M == null) { S.id = id; var o = Secenek(true); o.easy = true; o.ders = new[] { id }; o.dersDongu = true; S.M = new Match(41, o); S.oturdu = false; var sv = Rehber.Bul(id); S.alcak = sv != null && sv.hile == null && id != "push" && (sv.besle == "file" || sv.besle == "bh_file" || sv.besle == "smash"); }
            S.kam.enabled = true;
        }
        public void SahneKapat() { var S = Sahne; if (S == null) return; Sahne = null; if (S.rt != null) { S.kam.targetTexture = null; S.rt.Release(); Destroy(S.rt); } Destroy(S.kam.gameObject); if (me != null && match != null && ekran == Ekran.Menu) shuttle.Show(match, null, 0, false, Vector2.zero); }
        // Oyuncunun arkasından ve raketinin yanından, omuz hizasının üstü: vuruşun gövdesi, parmak ve topun düştüğü yer aynı karede. Backhand'de
        // öbür yandan. Kesme yok; kamera figürle birlikte yumuşakça kayar, hareketi azaltta hedefine hemen oturur.
        void SahneTik(float dt)
        {
            var S = Sahne; if (S == null) return; if (ekran != Ekran.Menu) { SahneKapat(); return; }
            var M = S.M; M.Update(dt); M.events.Clear();
            var v = Rehber.Bul(S.id); bool ters = v != null && (v.bh || v.rth || v.hile == "arkadan"); float yan = M.me.el * (ters ? -1 : 1);
            var ayak = Kit.W(M.me.x, M.me.y, 0); float oran = S.kam.aspect, uz = oran < 1.1f ? 3.9f : 3.5f;
            // Alçak temas (file dibi, lift, blok): raket ve top sahnenin alt kenarında kalmasın, kamera bir adım geriden yere doğru bakar.
            if (M.icpt != null && M.icpt.who == "me" && M.s != null && M.s.from == "op") S.alcak = M.icpt.z < .9f;
            float bak = S.alcak ? .45f : 1.35f; if (S.alcak) uz += .4f;
            Vector3 hp = ayak + new Vector3(yan * 1.35f, 2.35f, -uz), hb = ayak + new Vector3(yan * -.15f, bak, 2.2f);
            // vuruştan sonra bakış topun düşeceği yere biraz açılır
            if (M.s != null && M.s.from == "me" && !M.s.dead) hb = Vector3.Lerp(hb, Kit.W(M.s.x, M.s.y, Mathf.Min(2.4f, M.s.z)), .28f);
            float k = !S.oturdu || Ayar.reduce ? 1 : 1 - Mathf.Exp(-dt * 4.5f); if (S.oturdu && (S.p - hp).sqrMagnitude > 9) k = 1; S.oturdu = true;
            S.p = Vector3.Lerp(S.p, hp, k); S.b = Vector3.Lerp(S.b, hb, k);
            S.kam.transform.SetPositionAndRotation(S.p, Quaternion.LookRotation(S.b - S.p, Vector3.up)); S.kam.fieldOfView = oran > 1.6f ? 38 : oran < 1.1f ? 52 : 46;
        }
        // ---- parmağın yolu ---- derste gösterge (HudDers), sayfada sahne (RehberEkran) sürer; ağ ilk gerektiğinde kurulur, menüde ve maçta yok.
        KilavuzIz kilavuz; public Vector3 OyuncuYeri { get { return me != null ? me.transform.position : Vector3.zero; } }
        void KilavuzCiz()
        {
            bool sahne = ekran == Ekran.Menu && Sahne != null, ders = ekran == Ekran.Oyun && match != null && match.ogr != null;
            if (kilavuz == null) { if (!sahne && !ders) return; kilavuz = new KilavuzIz(transform); }
            if (sahne && ui != null) ui.RehberIzKur(kilavuz); else if (ders && hud != null) hud.DersIzKur(kilavuz); else kilavuz.Temizle();
        }
        public Match GorunenMac { get { return Sahne != null && ekran == Ekran.Menu ? Sahne.M : match; } }
    }
}
