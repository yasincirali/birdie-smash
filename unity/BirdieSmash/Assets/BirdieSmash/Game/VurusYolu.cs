// Vuruşta kolun başın dışından dolanması (2026-12-22, Court Pop saçlarından sonra: "raketin saça girmesi"). Ölçüm (tool/karakter/vurus_yolu):
// baş arkasından vuruşta (rth) el ve raket 13 cm başın İÇİNDEN geçiyor, clear/smaç takibinde, servis savurmasında ve arka backhand'lerde de
// birkaç karede aynısı oluyordu: ortak iskelette pişen kliplerin yolu oyuncağın büyük başını hesaba katmıyor, GirmeKoru yalnız ön kolu
// iter, bilek sınırı da raketi başın içine çevirebiliyordu. Yol artık klip başına önceden hesaplı: el kayması (kol boyu biriminde), dirsek
// dönüşü ve el dönüşü, kare kare (30/sn) ve zamanda yumuşatılmış; raket, el ve ön kol başın dışında, bilek insan sınırının içinde kalır.
// İki Sprint aynı satırı kullanır; Güçlü (@g) ve Uzun (@u) tipin gövdesi ayrı olduğu için kendi satırları var.
// Satır klip karesidir: faz, klibin kendisi gibi ClipTime ile kareye çevrilir (2026-12-23; önce faz × N idi, yarım-bir buçuk kare kayıyordu).
// Temas karesi ve komşuları sıfırdır: vuruş noktası, uzanma ölçüsü ve Core'daki hiçbir şey değişmez. Durum yok, ayırma yok.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public partial class PlayerView
    {
        string yolAd, yolGovde; short[] yolDizi;   // son klibin satırı (klip değişince bir kez aranır)
        static Dictionary<string, short[]> yolVeri; const int YOL_K = 7; const float YOL_OLC = 1f / 8192f;
        static short[] YolBul(string clip)
        {
            if (yolVeri == null)
            {
                yolVeri = new Dictionary<string, short[]>(); var ta = Resources.Load<TextAsset>("karakter/vurus_yolu"); if (ta == null) { Debug.LogWarning("vuruş yolu yok"); return null; }
                // 'BVY1', klip sayısı u8; klip: ad 16 bayt, kare u8, kare × (kayma x,y,z / dirsek / el dönüş vektörü x,y,z) i16/8192
                using (var r = new System.IO.BinaryReader(new System.IO.MemoryStream(ta.bytes)))
                    if (new string(r.ReadChars(4)) == "BVY1")
                        for (int n = r.ReadByte(); n > 0; n--)
                        { string ad = System.Text.Encoding.ASCII.GetString(r.ReadBytes(16)).TrimEnd('\0'); var a = new short[r.ReadByte() * YOL_K]; for (int i = 0; i < a.Length; i++) a[i] = r.ReadInt16(); yolVeri[ad] = a; }
                Resources.UnloadAsset(ta);
            }
            short[] v; return clip != null && yolVeri.TryGetValue(clip, out v) ? v : null;
        }
        // UstKol'dan hemen sonra, uzanma ve korumalardan önce. Yalnız insan başlı oyuncak modellerde (öbürlerinin başı ve raket yolu ayrı).
        void VurusYolu(string clip, float ph, float w)
        {
            if (hakem || w < .01f || PrefabAdi == null || !PrefabAdi.StartsWith("oyuncak")) return; if (clip != yolAd || PrefabAdi != yolGovde) { yolAd = clip; yolGovde = PrefabAdi; yolDizi = clip == null ? null : YolBul(PrefabAdi == "oyuncak_guclu" ? clip + "@g" : PrefabAdi == "oyuncak_uzun" ? clip + "@u" : clip); }
            var a = yolDizi; if (a == null) return;
            if (kKol == null) ZincirKur(); if (kKol == null) return; Transform S = kKol[3], E = kKol[4], H = kKol[5]; if (S == null || E == null || H == null) return;
            int n = a.Length / YOL_K; float x = ClipTime(clip, ph) * (n - 1); int i = Mathf.Min((int)x, n - 2); float f = x - i; int p = i * YOL_K, q = p + YOL_K; float k = YOL_OLC * w;
            Vector3 d = new Vector3(Mathf.Lerp(a[p], a[q], f), Mathf.Lerp(a[p + 1], a[q + 1], f), Mathf.Lerp(a[p + 2], a[q + 2], f)) * k; float fi = Mathf.Lerp(a[p + 3], a[q + 3], f) * k;
            Vector3 ro = new Vector3(Mathf.Lerp(a[p + 4], a[q + 4], f), Mathf.Lerp(a[p + 5], a[q + 5], f), Mathf.Lerp(a[p + 6], a[q + 6], f)) * k;
            if (d.sqrMagnitude < 1e-8f && ro.sqrMagnitude < 1e-7f && Mathf.Abs(fi) < 1e-3f) return;
            Quaternion y = yaw.rotation * Quaternion.Inverse(calib), rot = H.rotation; float L = (E.position - S.position).magnitude + (H.position - E.position).magnitude;
            Vector3 hedef = H.position + y * d * L, u = (hedef - S.position).normalized, dirsek = E.position - (S.position + H.position) * .5f; dirsek -= u * Vector3.Dot(dirsek, u);
            IK(S, E, H, hedef, Quaternion.AngleAxis(fi * Mathf.Rad2Deg, u) * dirsek);
            H.rotation = y * Quaternion.AngleAxis(ro.magnitude * Mathf.Rad2Deg, ro) * Quaternion.Inverse(y) * rot;
        }
    }
}
