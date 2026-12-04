// App Preview (2026-12-04). Apple 2.3.4: görüntü uygulamanın kendi kaydı; üstüne yalnız açıklayıcı başlık ve müzik.
// Bu yüzden skill'in renk grade'i ve grain katmanı oyun görüntüsüne UYGULANMADI (oyunu olduğundan farklı gösterirdi);
// başlık kendi koyu kartında okunur. Geçiş: kısa itme (scale + opaklık), kesme hissi.
import React from "react";
import { AbsoluteFill, Audio, OffthreadVideo, Sequence, interpolate, spring, staticFile, useCurrentFrame, useVideoConfig, continueRender, delayRender } from "remotion";
import { theme } from "./theme";
import { Dil, sahneler } from "./kurgu";

const font = new FontFace(theme.font, `url(${staticFile("fonts/Baloo2-ExtraBold.ttf")})`);
const bekle = delayRender("font");
font.load().then((f) => { (document as any).fonts.add(f); continueRender(bekle); });

const Baslik: React.FC<{ metin: string; sure: number; y: number; kart?: boolean }> = ({ metin, sure, y, kart }) => {
  const f = useCurrentFrame(); const { fps } = useVideoConfig();
  const satirlar = metin.split("\n"); const cikis = Math.round(fps / 3);
  const gir = spring({ frame: f - 4, fps, config: theme.spring.smooth });
  const git = interpolate(f, [sure - cikis, sure], [0, 1], { easing: theme.ease.in, extrapolateLeft: "clamp", extrapolateRight: "clamp" });
  const nefes = Math.sin((f / fps) * Math.PI * 0.8) * 3;
  return (
    <div style={{ position: "absolute", top: y, left: 0, right: 0, display: "flex", justifyContent: "center",
      opacity: gir * (1 - git), transform: `translateY(${(1 - gir) * 40 - git * 24 + nefes}px) scale(${0.94 + 0.06 * gir})` }}>
      <div style={{ background: kart ? "transparent" : theme.colors.inkDeep, border: kart ? "none" : `3px solid ${theme.colors.edge}`, borderRadius: 32, padding: "20px 40px 24px",
        display: "flex", flexDirection: "column", alignItems: "center", maxWidth: 760 }}>
        {satirlar.map((s, i) => {
          const g = spring({ frame: f - 8 - i * 5, fps, config: theme.spring.snappy });
          return <div key={i} style={{ fontFamily: theme.font, color: theme.colors.text, fontSize: 58, lineHeight: "68px", textAlign: "center",
            opacity: g, transform: `translateY(${(1 - g) * 22}px)` }}>{s}</div>;
        })}
        <div style={{ marginTop: 16, height: 10, borderRadius: 5, background: theme.colors.sun,
          width: interpolate(spring({ frame: f - 16, fps, config: theme.spring.snappy }), [0, 1], [0, 120]) }} />
      </div>
    </div>
  );
};

const Sahn: React.FC<{ klip: string; bas: number; sure: number; baslik: string; y: number; kart?: boolean; ilk: boolean }> = ({ klip, bas, sure, baslik, y, kart, ilk }) => {
  const f = useCurrentFrame(); const { fps } = useVideoConfig(); const g = Math.round(fps / 4);
  const giris = ilk ? 1 : interpolate(f, [0, g], [0, 1], { easing: theme.ease.out, extrapolateLeft: "clamp", extrapolateRight: "clamp" });
  return (
    <AbsoluteFill style={{ background: theme.colors.inkDeep }}>
      {kart && <AbsoluteFill style={{ background: `linear-gradient(180deg, ${theme.colors.ink} 0%, ${theme.colors.inkDeep} 100%)` }} />}
      <AbsoluteFill style={{ opacity: 0.35 + 0.65 * giris, transform: `scale(${1.06 - 0.06 * giris})` }}>
        {kart ? (
          <div style={{ position: "absolute", left: (886 - 660) / 2, top: 400, width: 660, height: 1430, borderRadius: 44, overflow: "hidden",
            border: `4px solid ${theme.colors.edge}` }}>
            <OffthreadVideo src={staticFile(`shots/${klip}`)} startFrom={bas} muted style={{ width: "100%", height: "100%", objectFit: "cover" }} />
          </div>
        ) : (
          <OffthreadVideo src={staticFile(`shots/${klip}`)} startFrom={bas} muted style={{ width: "100%", height: "100%", objectFit: "cover" }} />
        )}
      </AbsoluteFill>
      <Baslik metin={baslik} sure={sure} y={y} kart={kart} />
    </AbsoluteFill>
  );
};

export const Onizleme: React.FC<{ dil: Dil }> = ({ dil }) => {
  let t = 0;
  return (
    <AbsoluteFill style={{ background: theme.colors.inkDeep }}>
      <Audio src={staticFile("audio/yatak.wav")} volume={0.8} />
      {sahneler.map((s, i) => {
        const from = t; t += s.sure;
        return (
          <Sequence key={s.id} from={from} durationInFrames={s.sure}>
            <Sahn klip={s.klip(dil)} bas={s.bas} sure={s.sure} baslik={s.baslik[dil]} y={s.y} kart={s.kart} ilk={i === 0} />
            {i > 0 && <Audio src={staticFile("audio/gecis.wav")} volume={0.25} />}
          </Sequence>
        );
      })}
    </AbsoluteFill>
  );
};
