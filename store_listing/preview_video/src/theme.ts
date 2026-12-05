// Tek tema (remotion-motion-graphics kuralı). Renkler oyunun kendi Stadyum Pop rolleri (docs/arayuz_tasarim_dili.md §8);
// skill paleti alınmadı. Yazı Baloo 2 ExtraBold: oyunun başlık yazısı.
import { Easing } from "remotion";
export const theme = {
  colors: {
    ink: "#2659BE", inkDeep: "#163C8E", card: "rgba(22, 60, 142, 0.82)", edge: "#14244F",
    sun: "#FFC93C",   // tek vurgu: başlık altı çizgisi
    text: "#FFFFFF", textDim: "#D6E2FF",
  },
  font: "Baloo2",
  ease: { out: Easing.bezier(0.16, 1, 0.3, 1), inOut: Easing.bezier(0.83, 0, 0.17, 1), in: Easing.bezier(0.7, 0, 0.84, 0) },
  spring: { snappy: { damping: 14, stiffness: 160, mass: 0.6 }, smooth: { damping: 20, stiffness: 90, mass: 1 } },
} as const;
