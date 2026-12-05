// Kurgu v2 (2026-12-05, yasin: "oyunun en iyi, en eğlenceli, en ilgi çekici hâlleri ... smaç seslerini de koyabiliriz ... en güçlü
// özelliklerimizi müşteri görebilmeli"). Sıra: afiş (sen VS rakip) → tur mekânında ralli → sıçrayarak smaç (hız yazısı) → imza
// vuruşu → üç turdan kısa kesitler (her turda başka şehir ve rakip) → karakter → maç sayısı, zafer kamerası, sonuç kartı.
// Klipler CI ekran turundan (Game/VideoTuru.cs; scripts/klip_al.sh rN → public/shots/). Kare numaraları o koşunun rapor.txt ve
// *.olay.txt dosyalarından: yeni koşuda KOSU'daki sayılar güncellenir (smaç ve maç bitiş karesi dile göre değişir).
// y: başlık kartının üst kenarı (maçta skor satırının altı). kart: menü sahnesi küçültülmüş kartta, başlık üstte.
// baslik yoksa sahne yazısızdır (oyunun kendi yazısı konuşur: "SIÇRAYARAK SMAÇ · 303 km/s", "GALİBİYET").
export type Dil = "tr" | "en";
export type Sahne = { id: string; klip: string; bas: number; sure: number; baslik?: string; y: number; kart?: boolean };
export const FPS = 30;
// Koşu başına ölçüler: smac = tr_smac'ta smaç karesi; zaferSmac/zaferBitis = zafer klibinde son smaç ve maç bitiş karesi.
const KOSU: Record<Dil, { on: string; smac: number; zaferSmac: number; zaferBitis: number }> = {
  tr: { on: "tr", smac: 54, zaferSmac: 52, zaferBitis: 181 },
  en: { on: "tr", smac: 54, zaferSmac: 52, zaferBitis: 181 },   // r348 gelince "en" ve onun kareleri
};
const M: Record<string, Record<Dil, string>> = {
  oyna: { tr: "Cebinde badminton", en: "Badminton in your pocket" },
  ralli: { tr: "Uzun ralliler,\ncoşan tribünler", en: "Long rallies,\nroaring crowds" },
  smac: { tr: "Sıçra, smaçla,\nsayıyı bitir", en: "Jump. Smash.\nWin the point." },
  imza: { tr: "Her rakibin bir\nimza vuruşu var", en: "Every rival has a\nsignature shot" },
  m3: { tr: "Avrupa Turu", en: "Europe Tour" }, m6: { tr: "Amerika Turu", en: "Americas Tour" }, m8: { tr: "Efsaneler Kupası", en: "Legends Cup" },
  karakter: { tr: "Oyuncunu\nkendin tasarla", en: "Make your player\nyour own" },
  zafer: { tr: "Maç sayısı sende", en: "Match point is yours" },
};
export const sahneler = (d: Dil): Sahne[] => {
  const k = KOSU[d]; const o = k.on; const menu = d;
  return [
    { id: "oyna", klip: `${menu}_oyna`, bas: 0, sure: 60, baslik: M.oyna[d], y: 120, kart: true },
    { id: "ralli", klip: `${o}_ralli`, bas: 20, sure: 150, baslik: M.ralli[d], y: 250 },
    { id: "smac", klip: `${o}_smac`, bas: k.smac - 34, sure: 106, baslik: M.smac[d], y: 250 },
    { id: "imza", klip: `${o}_imza`, bas: 0, sure: 105, baslik: M.imza[d], y: 250 },
    { id: "m3", klip: `${o}_mekan_3`, bas: 5, sure: 40, baslik: M.m3[d], y: 250 },
    { id: "m6", klip: `${o}_mekan_6`, bas: 5, sure: 40, baslik: M.m6[d], y: 250 },
    { id: "m8", klip: `${o}_mekan_8`, bas: 5, sure: 40, baslik: M.m8[d], y: 250 },
    { id: "karakter", klip: `${menu}_karakter`, bas: 10, sure: 90, baslik: M.karakter[d], y: 120, kart: true },
    { id: "zaferA", klip: `${o}_zafer`, bas: k.zaferSmac - 24, sure: 60, baslik: M.zafer[d], y: 250 },
    { id: "zaferB", klip: `${o}_zafer`, bas: k.zaferBitis - 12, sure: 134, y: 250 },
  ];
};
export const toplam = sahneler("tr").reduce((a, s) => a + s.sure, 0);
