// Kurgu: sahne sırası, kaynak klip ve süreler (30 fps). Klipler CI ekran turundan (Game/VideoTuru.cs, ekran-sonuc/rN/video/)
// public/shots/'a indirilir; repoya girmez. Maç bölümleri tek dilde kaydedilir (HUD'da metin az), menü bölümleri dil başına.
// r346: smaç karesi 50 / 111 (rapor.txt); klip kısa olduğu için smaç sahnesi 3,5 sn.
// y: başlık kartının üst kenarı; maçta skor satırının altı (tribün üstü; kort ve oyuncular açık kalır).
// kart: menü sahneleri kayıt küçültülüp yuvarlak kartta gösterilir, başlık üstte: tam ekran menüde başlık her yerde bir yazının
// üstüne biniyordu (ilk render). Maç tam ekran, menü kart: ritim de değişir.
export type Dil = "tr" | "en";
export type Sahne = { id: string; klip: (d: Dil) => string; bas: number; sure: number; baslik: Record<Dil, string>; y: number; kart?: boolean };
export const FPS = 30;
export const sahneler: Sahne[] = [
  { id: "oyna", klip: (d) => `${d}_oyna.mp4`, bas: 0, sure: 60, baslik: { tr: "Cebinde badminton", en: "Badminton in your pocket" }, y: 120, kart: true },
  { id: "ralli", klip: () => "tr_ralli.mp4", bas: 30, sure: 210, baslik: { tr: "Uzun ralliler,\ncoşan tribünler", en: "Long rallies,\nroaring crowds" }, y: 250 },
  { id: "smac", klip: () => "tr_smac.mp4", bas: 3, sure: 105, baslik: { tr: "Sıçra, smaçla,\nsayıyı bitir", en: "Jump. Smash.\nWin the point." }, y: 250 },
  { id: "imza", klip: () => "tr_imza.mp4", bas: 15, sure: 150, baslik: { tr: "Her rakibin bir\nimza vuruşu var", en: "Every rival has a\nsignature shot" }, y: 250 },
  { id: "kariyer", klip: (d) => `${d}_kariyer.mp4`, bas: 0, sure: 105, baslik: { tr: "Yerel salondan\nDünya Finallerine", en: "From the local hall\nto the World Finals" }, y: 120, kart: true },
  { id: "karakter", klip: (d) => `${d}_karakter.mp4`, bas: 10, sure: 135, baslik: { tr: "Oyuncunu\nkendin tasarla", en: "Make your player\nyour own" }, y: 120, kart: true },
];
export const toplam = sahneler.reduce((a, s) => a + s.sure, 0);
