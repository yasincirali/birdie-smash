// Servisten sonra tabana dönüş (2026-12-31, yasin: "vuruş anında oyuncu kayıyor öne ya da yanlara"). Core servisçiyi temasın hemen ardından tabana koşturur
// (.45 sn'de 1,3 m); figür o sırada daha raketi savuruyordu ve ayakları yerde sürükleniyordu (.4–.6 m, 7,7 m/s). Burada figür vuruşu bastığı yerde bitirir,
// sonra Core'daki yerine kendi adımlarıyla döner: adım klibi ve fazı figürün kendi yolundan hesaplanır (Match.AyakIsi), ayak yere bastığı yerde kalır.
// Yalnız görünüm: Core'daki yer, hız ve menzil aynı. Rakibin dönüşü beklenen topa yetişecek kadar hızlanır; vuruşta figür Core'un yerindedir.
using UnityEngine;
using BirdieSmash.Core;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        // Athlete'in yer ve ayak işi alanları (kural okumaz; Core'unki saklanır, çizim bitince geri konur)
        struct AyakHal
        {
            public float x, y, qx, qy, svx, svy, vAn, runPh, adayT, ayakSure, yuruAltT, donus, donusAyak; public bool yuru; public int donSektor; public string klip, aday;
            public void Al(Athlete o) { x = o.x; y = o.y; qx = o.qx; qy = o.qy; svx = o.svx; svy = o.svy; vAn = o.vAn; runPh = o.runPh; adayT = o.adayT; ayakSure = o.ayakSure; yuruAltT = o.yuruAltT; donus = o.donus; donusAyak = o.donusAyak; yuru = o.yuru; donSektor = o.donSektor; klip = o.ayakKlip; aday = o.adayAd; }
            public void Ver(Athlete o) { o.x = x; o.y = y; o.qx = qx; o.qy = qy; o.svx = svx; o.svy = svy; o.vAn = vAn; o.runPh = runPh; o.adayT = adayT; o.ayakSure = ayakSure; o.yuruAltT = yuruAltT; o.donus = donus; o.donusAyak = donusAyak; o.yuru = yuru; o.donSektor = donSektor; o.ayakKlip = klip; o.adayAd = aday; }
        }
        // GD_BEKLE: temastan sonra yerinde kalış (sn). GD_HIZ, GD_IVME: dönüşün hızı ve ivmesi (m/s, m/s²); rakip vurunca GD_HIZ2, GD_IVME2.
        const float GD_BEKLE = .18f, GD_HIZ = 2.2f, GD_IVME = 9f, GD_HIZ2 = 4.6f, GD_IVME2 = 22f, GD_YAKIN = .02f;
        bool gdAcik, gdSira, gdTakas; float gdT, gdVx, gdVy; AyakHal gdFig, gdCore;
        public Vector2 TaniServisDonus { get { return gdAcik ? new Vector2(gdFig.x - gdCore.x, gdFig.y - gdCore.y) : Vector2.zero; } }

        void ServisDonusGir(Athlete o, Match M, float dt)
        {
            bool sira = ServisSirasi(o, M), vurdu = gdSira && !sira && M.s != null && M.s.serve && M.s.from == Kim && sdVar; gdSira = sira;
            if (vurdu && !hakem && kafa != null) { gdAcik = true; gdT = 0; gdVx = gdVy = 0; gdFig.Al(o); gdFig.x = gdFig.qx = sdX; gdFig.y = gdFig.qy = sdY; gdFig.svx = gdFig.svy = gdFig.vAn = 0; gdFig.yuru = false; gdFig.klip = null; yerYan = yerAc = 0; }
            if (!gdAcik) return;
            if (sira || dt <= 0 || dt >= .2f || M.matchDone || dansO != null) { gdAcik = false; return; }
            gdT += dt; float dx = o.x - gdFig.x, dy = o.y - gdFig.y, d = Mathf.Sqrt(dx * dx + dy * dy); if (d > 3f) { gdAcik = false; return; }   // yeni sayının dizilişi
            float x = gdFig.x, y = gdFig.y;
            if (gdT > GD_BEKLE)
            {
                bool gel = M.s != null && !M.s.dead && M.s.from != Kim; float hiz = gel ? GD_HIZ2 : GD_HIZ, iv = gel ? GD_IVME2 : GD_IVME;
                float cvx = (o.x - gdCore.x) / dt, cvy = (o.y - gdCore.y) / dt, cv = Mathf.Sqrt(cvx * cvx + cvy * cvy); if (cv > 9) cvx = cvy = 0;
                float v = Mathf.Min(hiz, Mathf.Sqrt(2 * iv * .7f * d)), ix = d > 1e-4f ? dx / d * v + cvx * Mathf.Clamp01(1 - d) : cvx, iy = d > 1e-4f ? dy / d * v + cvy * Mathf.Clamp01(1 - d) : cvy;
                float ex = ix - gdVx, ey = iy - gdVy, e = Mathf.Sqrt(ex * ex + ey * ey), k = e > iv * dt ? iv * dt / e : 1; gdVx += ex * k; gdVy += ey * k; x += gdVx * dt; y += gdVy * dt;
                if (gel && o.prepA > .08f && !float.IsNaN(o.prepT) && o.prepT < .25f) { float p = Mathf.Clamp01(dt / Mathf.Max(dt, o.prepT - .05f)); x += (o.x - x) * p; y += (o.y - y) * p; }   // vuruşta Core'un yerinde
                if (Mathf.Abs(o.x - x) + Mathf.Abs(o.y - y) < GD_YAKIN) { gdAcik = false; return; }
            }
            gdCore.Al(o); gdFig.x = x; gdFig.y = y; gdFig.Ver(o); Match.AyakIsi(o, dt, isMe); gdTakas = true;
        }
        void ServisDonusCik(Athlete o) { if (!gdTakas) return; gdTakas = false; gdFig.Al(o); gdCore.Ver(o); }
    }
}
