// Uzak model (2026-12-22, akıcılık; yasin: "uygulama menü ve oyun içi akıcılığı denetlesin, iyileştirmeleri yapsın"). Sprint gövdeleri
// 40–46 bin üçgen; maçta rakip ~290 piksel, hakem ~500 piksel boyunda ve her piksel ışığı ile gölge onu yeniden çizer (r536: rallide 985
// bin üçgen, yarısından çoğu rakip ve hakemler). Editor/KarakterImport her büyük ağın ~%30 üçgenli hâlini FBX içe aktarımında üretir
// (Editor/AgSade: köşe yerleri, doku yeri, kemik ağırlıkları aynı köşelerden) ve bu bileşene bağlar; FBX dosyası değişmez, model
// yenilenince sade hâli de kendiliğinden yenilenir. PlayerView.Uzak(true) ağları değiştirir; malzeme, iskelet ve pozlar aynıdır.
// Kim: canlı oyunda rakip ve iki hakem. Kim değil: senin oyuncun, tekrar, maç sonu sevinci, maç girişi, Dolap, Oyna afişi (mimikler yakından
// görünür). Yüz ağı hiçbir yerde sadeleşmez.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public class UzakAg : MonoBehaviour
    {
        public Mesh[] tam = new Mesh[0], uzak = new Mesh[0];
        Dictionary<Mesh, Mesh> es;
        public Mesh Bul(Mesh m)
        {
            if (m == null) return null; if (es == null) { es = new Dictionary<Mesh, Mesh>(); for (int i = 0; i < tam.Length && i < uzak.Length; i++) if (tam[i] != null && uzak[i] != null) es[tam[i]] = uzak[i]; }
            Mesh u; return es.TryGetValue(m, out u) ? u : null;
        }
    }
}
