import React from "react";
import { Composition } from "remotion";
import { Onizleme } from "./Onizleme";
import { FPS, toplam } from "./kurgu";
// App Store 6,9"/6,5" önizleme boyu: 886×1920 dikey, 30 fps, 15–30 sn.
export const Root: React.FC = () => (
  <>
    <Composition id="OnizlemeTR" component={Onizleme} durationInFrames={toplam} fps={FPS} width={886} height={1920} defaultProps={{ dil: "tr" as const }} />
    <Composition id="OnizlemeEN" component={Onizleme} durationInFrames={toplam} fps={FPS} width={886} height={1920} defaultProps={{ dil: "en" as const }} />
  </>
);
