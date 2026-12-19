// Maç görüntüsü son işlemi (2026-12-19, yasin gelişim listesi madde 4: "bloom, renk ayarı, hafif vinyet"). Yerleşik boru hattı
// (URP/son işlem paketi yok): Game/SonIslem.cs kameranın OnRenderImage'ında bu geçişleri sırayla çağırır. Yalnız kalite 2'de.
// yasin (aynı gün): "Vuruşlar adımlamaları ... çok net görmek istiyorum ... ışık patlama vs gibi şeylerle görünmez kılmayalım".
// Bu yüzden parlama kaynağı ekranın parlak her yeri DEĞİL: yalnız ışık ve panolar (SonIslem.Parlak listesi, adla seçilir) bir
// kaynak maskesine çizilir, eşik o maskenin içinde uygulanır. Oyuncuların, raketlerin ve tüyün ekran elipsleri (_Maske) hem
// kaynaktan hem birleştirmeden çıkarılır: hiçbir parlama oyuncunun ve tüyün üstüne binmez. Çizgiler (beyaz, ışıksız) kaynak
// değildir; neon çizgi halesi de listede yok (2026-11-26 "neon saha çizimi bulanık olmuş" kuralı).
// Geçişler: 0 ön süzgeç (tam → yarım), 1 aşağı (çift süzgeç), 2 yukarı (eklemeli), 3 birleştirme + LUT + vinyet.
// Renk uzayı: eşik ve LUT kodlanmış (sRGB) değerle çalışır; projede Linear seçiliyse okunan değer önce kodlanır, sonra geri açılır.
Shader "Hidden/Birdie/SonIslem"
{
    Properties { _MainTex ("", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex; float4 _MainTex_TexelSize;
    sampler2D _Kaynak;      // parlama kaynağı maskesi (yarım çözünürlük, 1 = ışık/pano)
    sampler2D _Bloom;       // yukarı örneklenmiş parlama (yarım çözünürlük)
    sampler2D _Lut;         // 32³ şerit LUT (1024 × 32), doğrusal okunur
    float4 _Esik;           // x eşik, y diz, z 2·diz, w 1/(4·diz)
    float _BloomGuc, _Yayilma, _Vinyet, _VinIc, _VinDis, _Oran, _LutKatki;
    float4 _Maske0, _Maske1, _Maske2, _Maske3;   // xy merkez (uv), zw yarıçap (uv); zw 0 = kapalı

    inline float3 Kodla(float3 c)
    {
    #if defined(UNITY_COLORSPACE_GAMMA)
        return c;
    #else
        return LinearToGammaSpace(max(c, 0));
    #endif
    }
    inline float3 Ac(float3 c)
    {
    #if defined(UNITY_COLORSPACE_GAMMA)
        return c;
    #else
        return GammaToLinearSpace(c);
    #endif
    }
    inline float Elips(float2 uv, float4 m)
    {
        if (m.z <= 0) return 0;
        float d = length((uv - m.xy) / m.zw);
        return 1 - smoothstep(.75, 1, d);
    }
    // 1 = oyuncu/raket/tüy bölgesi (parlama yok). Elipsler kameranın görüş alanı koordinatında (alt-sol 0,0); kaynak doku
    // kenar yumuşatmalı çizimde ters gelirse (_MainTex_TexelSize.y < 0, Metal/D3D) uv çevrilir. Yalnız _MainTex kaynakken geçerli.
    inline float OyuncuMaske(float2 uv)
    {
    #if UNITY_UV_STARTS_AT_TOP
        if (_MainTex_TexelSize.y < 0) uv.y = 1 - uv.y;
    #endif
        return saturate(max(max(Elips(uv, _Maske0), Elips(uv, _Maske1)), max(Elips(uv, _Maske2), Elips(uv, _Maske3))));
    }

    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
    v2f vert(appdata_img v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; return o; }

    // 0: ön süzgeç. Tam çözünürlükten 4 çift doğrusal örnek (4×4 tekselin ortalaması), yumuşak dizli eşik (en parlak kanal),
    // kaynak maskesi ve oyuncu maskesiyle çarpılır.
    float4 fragOn(v2f i) : SV_Target
    {
        float2 t = _MainTex_TexelSize.xy;
        float3 a0 = Kodla(tex2D(_MainTex, i.uv + t * float2(-1, -1)).rgb), a1 = Kodla(tex2D(_MainTex, i.uv + t * float2(1, -1)).rgb);
        float3 a2 = Kodla(tex2D(_MainTex, i.uv + t * float2(-1, 1)).rgb), a3 = Kodla(tex2D(_MainTex, i.uv + t * float2(1, 1)).rgb);
        float3 c = (a0 + a1 + a2 + a3) * .25;
        // Eşik dört örneğin en parlağına bakar (r423: LED noktaları 390 px'te 1 px, ortalamada eşiğin altında kalıp parlamıyordu;
        // cihazda 3 px). Renk ortalamadır: tek parlak piksel patlamaz, nokta matrisi çözünürlükten bağımsız ışır.
        float3 mx = max(max(a0, a1), max(a2, a3));
        float p = max(mx.r, max(mx.g, mx.b));
        float yum = clamp(p - _Esik.x + _Esik.y, 0, _Esik.z); yum = yum * yum * _Esik.w;
        float k = max(yum, p - _Esik.x) / max(p, 1e-4) * (p / max(max(c.r, max(c.g, c.b)), 1e-4));
        k = min(k, 1.5);
        float2 ku = i.uv;
    #if UNITY_UV_STARTS_AT_TOP
        if (_MainTex_TexelSize.y < 0) ku.y = 1 - ku.y;   // kaynak maskesi normal hedef düzeninde çizildi
    #endif
        float kaynak = tex2D(_Kaynak, ku).r;
        return float4(c * k * kaynak * (1 - OyuncuMaske(i.uv)), 1);
    }
    // 1: aşağı (Marius Bjørge çift süzgeç: merkez ×4 + dört köşe, /8)
    float4 fragAsagi(v2f i) : SV_Target
    {
        float2 t = _MainTex_TexelSize.xy * .5;
        float3 c = tex2D(_MainTex, i.uv).rgb * 4 + tex2D(_MainTex, i.uv - t).rgb + tex2D(_MainTex, i.uv + t).rgb
                 + tex2D(_MainTex, i.uv + float2(t.x, -t.y)).rgb + tex2D(_MainTex, i.uv - float2(t.x, -t.y)).rgb;
        return float4(c * .125, 1);
    }
    // 2: yukarı (çift süzgeç, 8 örnek), hedefe eklenir (Blend One One)
    float4 fragYukari(v2f i) : SV_Target
    {
        float2 t = _MainTex_TexelSize.xy * .5;
        float3 c = tex2D(_MainTex, i.uv + float2(-t.x * 2, 0)).rgb + tex2D(_MainTex, i.uv + float2(t.x * 2, 0)).rgb
                 + tex2D(_MainTex, i.uv + float2(0, -t.y * 2)).rgb + tex2D(_MainTex, i.uv + float2(0, t.y * 2)).rgb
                 + (tex2D(_MainTex, i.uv + float2(-t.x, t.y)).rgb + tex2D(_MainTex, i.uv + float2(t.x, t.y)).rgb
                 + tex2D(_MainTex, i.uv + float2(t.x, -t.y)).rgb + tex2D(_MainTex, i.uv + float2(-t.x, -t.y)).rgb) * 2;
        return float4(c * (_Yayilma / 12), 1);
    }
    inline float3 Lut(float3 c)
    {
        const float N = 32;
        float3 s = saturate(c) * (N - 1);
        float b0 = floor(s.b); float f = s.b - b0; float b1 = min(b0 + 1, N - 1);
        float2 uv0 = float2((s.r + .5 + b0 * N) / (N * N), (s.g + .5) / N);
        float2 uv1 = float2((s.r + .5 + b1 * N) / (N * N), uv0.y);
        return lerp(tex2D(_Lut, uv0).rgb, tex2D(_Lut, uv1).rgb, f);
    }
    // 3: birleştirme. Parlama (oyuncu bölgesi hariç) + renk ayarı (LUT) + hafif vinyet (dikey ekranda en-boy düzeltmeli).
    float4 fragSon(v2f i) : SV_Target
    {
        float4 kaynak = tex2D(_MainTex, i.uv);
        float3 c = Kodla(kaynak.rgb);
        float m = OyuncuMaske(i.uv);
        float3 b = tex2D(_Bloom, i.uv).rgb * _BloomGuc * (1 - m);
        c = c + b * (1 - c);                       // ekran harmanı: beyaz patlamaz, renk kanalı 1'i aşmaz
        c = lerp(c, Lut(c), _LutKatki);
        float2 d = i.uv - .5; d.x *= _Oran;
        c *= 1 - _Vinyet * smoothstep(_VinIc, _VinDis, length(d));
        return float4(Ac(c), kaynak.a);
    }
    ENDCG

    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragOn
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragAsagi
            ENDCG }
        Pass { Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragYukari
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragSon
            ENDCG }
        // 4: parlama kaynağı maskesi (ışık/pano ağları düz beyaz; derinlik sınaması yok, oyuncu maskesi kapatır)
        Pass { Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma vertex vertMaske
            #pragma fragment fragMaske
            float4 vertMaske(float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
            float4 fragMaske() : SV_Target { return 1; }
            ENDCG }
    }
    Fallback Off
}
