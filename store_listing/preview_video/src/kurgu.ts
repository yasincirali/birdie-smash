// Kurgu v3 (2026-12-05 akşam, yasin: "Tüy kazanma anını da koy, o tüylerle skinleri de gez, en garip skinleri de göster"):
// karakter sahnesi çıktı; sonda zafer kartı (Tüy ve XP sayar) → Dolap'ta garip görünümler (2× hız, son kare tüm boy).
// Kurgu v2 (2026-12-05, yasin: "oyunun en iyi, en eğlenceli, en ilgi çekici hâlleri ... smaç seslerini de koyabiliriz ... en güçlü
// özelliklerimizi müşteri görebilmeli"). Sıra: afiş (sen VS rakip) → tur mekânında ralli → sıçrayarak smaç (hız yazısı) → imza
// vuruşu → üç turdan kısa kesitler (her turda başka şehir ve rakip) → karakter → maç sayısı, zafer kamerası, sonuç kartı.
// Klipler CI ekran turundan (Game/VideoTuru.cs; scripts/klip_al.sh rN → public/shots/). Kare numaraları o koşunun rapor.txt ve
// *.olay.txt dosyalarından: yeni koşuda KOSU'daki sayılar güncellenir (smaç ve maç bitiş karesi dile göre değişir).
// y: başlık kartının üst kenarı (maçta skor satırının altı). kart: menü sahnesi küçültülmüş kartta, başlık üstte.
// baslik yoksa sahne yazısızdır (oyunun kendi yazısı konuşur: "SIÇRAYARAK SMAÇ · 303 km/s", "GALİBİYET").
export type Dil = "tr" | "en";
export type Sahne = { id: string; klip: string; bas: number; sure: number; baslik?: string; y: number; kart?: boolean; hiz?: number };
export const FPS = 30;
// Koşu başına ölçüler (olay.txt): smac = smaç karesi; zaferSmac = sayıyı getiren vuruştan az önce (Point - 24); zaferBitis = MatchEnd.
const KOSU: Record<Dil, { smac: number; zaferSmac: number; zaferBitis: number }> = {
  tr: { smac: 153, zaferSmac: 169, zaferBitis: 235 },   // r353 tr_smac; zafer r370
  en: { smac: 117, zaferSmac: 123, zaferBitis: 189 },   // r355 en_smac; zafer r368
};
const M: Record<string, Record<Dil, string>> = {
  oyna: { tr: "Cebinde badminton", en: "Badminton in your pocket" },
  ralli: { tr: "Uzun ralliler,\ncoşan tribünler", en: "Long rallies,\nroaring crowds" },
  smac: { tr: "Sıçra, smaçla,\nsayıyı bitir", en: "Jump. Smash.\nWin the point." },
  imza: { tr: "Her rakibin bir\nimza vuruşu var", en: "Every rival has a\nsignature shot" },
  m3: { tr: "Avrupa Turu", en: "Europe Tour" }, m6: { tr: "Amerika Turu", en: "Americas Tour" }, m8: { tr: "Efsaneler Kupası", en: "Legends Cup" },
  garip: { tr: "En garip\ngörünümleri dene", en: "Try on the\nweirdest looks" },
  zafer: { tr: "Maç sayısı sende", en: "Match point is yours" },
};
export const sahneler = (d: Dil): Sahne[] => {
  const k = KOSU[d]; const o = d;
  return [
    { id: "oyna", klip: `${o}_oyna`, bas: 0, sure: 55, baslik: M.oyna[d], y: 120, kart: true },
    { id: "ralli", klip: `${o}_ralli`, bas: 20, sure: 115, baslik: M.ralli[d], y: 250 },
    { id: "smac", klip: `${o}_smac`, bas: k.smac - 34, sure: 100, baslik: M.smac[d], y: 250 },
    { id: "imza", klip: `${o}_imza`, bas: 0, sure: 90, baslik: M.imza[d], y: 250 },
    { id: "m3", klip: `${o}_mekan_3`, bas: 5, sure: 36, baslik: M.m3[d], y: 250 },
    { id: "m6", klip: `${o}_mekan_6`, bas: 5, sure: 36, baslik: M.m6[d], y: 250 },
    { id: "m8", klip: `${o}_mekan_8`, bas: 5, sure: 36, baslik: M.m8[d], y: 250 },
    { id: "zaferA", klip: `${o}_zafer`, bas: Math.max(0, k.zaferSmac - 24), sure: 60, baslik: M.zafer[d], y: 250 },
    { id: "zaferB", klip: `${o}_zafer`, bas: Math.max(0, k.zaferBitis - 12), sure: 115, y: 250 },
    { id: "garip", klip: `${o}_garip`, bas: 20, sure: 115, baslik: M.garip[d], y: 120, kart: true, hiz: 2 },
  ];
};
export const toplam = sahneler("tr").reduce((a, s) => a + s.sure, 0);
