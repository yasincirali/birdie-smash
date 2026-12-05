// App Preview (2026-12-04). Apple 2.3.4: görüntü uygulamanın kendi kaydı; üstüne yalnız açıklayıcı başlık ve müzik.
// Bu yüzden skill'in renk grade'i ve grain katmanı oyun görüntüsüne UYGULANMADI (oyunu olduğundan farklı gösterirdi);
// başlık kendi koyu kartında okunur. Geçiş: kısa itme (scale + opaklık), kesme hissi.
import React from "react";
import { AbsoluteFill, Audio, OffthreadVideo, Sequence, interpolate, spring, staticFile, useCurrentFrame, useVideoConfig, continueRender, delayRender } from "remotion";
import { theme } from "./theme";
import { Dil, sahneler } from "./kurgu";
import olaylar from "./olaylar.json";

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

// Ses (2026-12-05): vuruş anlarına oyunun kendi kayıtları (Resources/ses/vurus_*.ogg), Sfx.Hit'teki eşlemeyle: servis, sıçrayarak
// smaç, smaç, drop, drive, kalanı clear; rakibin vuruşu yarı düzeyde (oyundaki .5). Benim sayımda seyirci coşkusu (oyundaki
// sentezin aynısı, scripts/muzik_sentez.py). Kareler *.olay.txt'ten: ses, görüntüdeki vuruşla aynı karede.
type Olay = { kare: number; olay: string; tur: string; isabet: string; kim: string; buyuk: boolean; servis: boolean };
const vurusDosya = (e: Olay, i: number) => e.servis ? "vurus_servis" : e.tur === "jump" || (e.tur === "smash" && e.buyuk) ? "vurus_jump"
  : e.tur === "smash" || e.tur === "kill" ? `vurus_smash_${1 + (i % 2)}` : e.tur === "drop" || e.tur === "block" ? `vurus_drop_${1 + (i % 2)}`
  : e.tur === "drive" || e.tur === "push" ? "vurus_drive" : "vurus_clear";
const Sesler: React.FC<{ klip: string; bas: number; sure: number }> = ({ klip, bas, sure }) => {
  const l = ((olaylar as Record<string, Olay[]>)[klip] ?? []).filter((e) => e.kare >= bas && e.kare < bas + sure - 3);
  return (
    <>
      {l.map((e, i) => e.olay === "Hit" ? (
        <Sequence key={i} from={e.kare - bas} layout="none"><Audio src={staticFile(`audio/oyun/${vurusDosya(e, i)}.ogg`)} volume={e.kim === "me" ? 1 : 0.5} /></Sequence>
      ) : (e.olay === "Point" || e.olay === "MatchEnd") && e.kim === "me" ? (
        <Sequence key={i} from={e.kare - bas} layout="none"><Audio src={staticFile("audio/cosku.wav")} volume={e.olay === "MatchEnd" ? 1 : 0.7} /></Sequence>
      ) : null)}
    </>
  );
};

const Sahn: React.FC<{ klip: string; bas: number; sure: number; baslik?: string; y: number; kart?: boolean; hiz?: number; ilk: boolean }> = ({ klip, bas, sure, baslik, y, kart, hiz, ilk }) => {
  const f = useCurrentFrame(); const { fps } = useVideoConfig(); const g = Math.round(fps / 4);
  const giris = ilk ? 1 : interpolate(f, [0, g], [0, 1], { easing: theme.ease.out, extrapolateLeft: "clamp", extrapolateRight: "clamp" });
  return (
    <AbsoluteFill style={{ background: theme.colors.inkDeep }}>
      {kart && <AbsoluteFill style={{ background: `linear-gradient(180deg, ${theme.colors.ink} 0%, ${theme.colors.inkDeep} 100%)` }} />}
      <AbsoluteFill style={{ opacity: 0.35 + 0.65 * giris, transform: `scale(${1.06 - 0.06 * giris})` }}>
        {kart ? (
          <div style={{ position: "absolute", left: (886 - 660) / 2, top: 400, width: 660, height: 1430, borderRadius: 44, overflow: "hidden",
            border: `4px solid ${theme.colors.edge}` }}>
            <OffthreadVideo src={staticFile(`shots/${klip}.mp4`)} startFrom={bas} playbackRate={hiz ?? 1} muted style={{ width: "100%", height: "100%", objectFit: "cover" }} />
          </div>
        ) : (
          <OffthreadVideo src={staticFile(`shots/${klip}.mp4`)} startFrom={bas} playbackRate={hiz ?? 1} muted style={{ width: "100%", height: "100%", objectFit: "cover" }} />
        )}
      </AbsoluteFill>
      {baslik && <Baslik metin={baslik} sure={sure} y={y} kart={kart} />}
      <Sesler klip={klip} bas={bas} sure={sure} />
    </AbsoluteFill>
  );
};

export const Onizleme: React.FC<{ dil: Dil }> = ({ dil }) => {
  let t = 0;
  return (
    <AbsoluteFill style={{ background: theme.colors.inkDeep }}>
      <Audio src={staticFile("audio/yatak.wav")} volume={0.42} />
      {sahneler(dil).map((s, i) => {
        const from = t; t += s.sure;
        return (
          <Sequence key={s.id} from={from} durationInFrames={s.sure}>
            <Sahn klip={s.klip} bas={s.bas} sure={s.sure} baslik={s.baslik} y={s.y} kart={s.kart} hiz={s.hiz} ilk={i === 0} />
            {i > 0 && <Audio src={staticFile("audio/gecis.wav")} volume={0.18} />}
          </Sequence>
        );
      })}
    </AbsoluteFill>
  );
};
