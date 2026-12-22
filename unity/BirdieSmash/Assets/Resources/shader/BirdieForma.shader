// Forma deseni (2026-12-22, yasin: "Varolan … forma … kalitesiz olan itemlerin de kalitelerini artırmalısın"). Desen dokusu renk değil
// maske taşır: r = beyaz (açık formada lacivert) baskı, g = vurgu çizgisi, b = ton (.89 = forma renginin kendisi: gölge, dikiş, file).
// Renkler malzemeden gelir; takım rengi değişince doku yeniden üretilmez, bütün renkler aynı sıkıştırılmış dokuyu paylaşır.
// UV2: KarakterImport yerleşimi (ön, arka, iki kol). _Dokuma döşenen kumaş dokusudur (yakında iplik görünür, uzakta mip ile söner).
// Işık Standard ile aynı (aynı GGX, aynı pürüzsüzlük). _EmissionColor: PlayerView.Parlat (yükseltme parlaması).
Shader "Birdie/Forma"
{
    Properties
    {
        _Color ("Forma", Color) = (0.31, 0.72, 1, 1)
        _Kar ("Baskı", Color) = (0.98, 0.96, 0.9, 1)
        _Vur ("Vurgu", Color) = (0.11, 0.16, 0.33, 1)
        _MainTex ("Maske", 2D) = "gray" {}
        _Dokuma ("Dokuma", 2D) = "gray" {}
        _DokumaGuc ("Dokuma gücü", Range(0, 1)) = 0.12
        _Kaldir ("Koyu renkte ton aralığı", Range(0, 0.4)) = 0
        _Glossiness ("Pürüzsüzlük", Range(0, 1)) = 0.25
        _EmissionColor ("Parlama", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+1" }
        LOD 200
        Offset 0, -1   // sırt biyesi gövdenin aynı üçgenleri üstüne ikinci kez çizilir (KarakterImport.BiyeUv): gövdeden sonra ve kıl payı önde. Eğime bağlı kaydırma (-1, …) kolda ince kırıklar açıyordu (r631)
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows exclude_path:deferred exclude_path:prepass nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        sampler2D _MainTex, _Dokuma; fixed4 _Color, _Kar, _Vur; half4 _EmissionColor; half _Glossiness, _DokumaGuc, _Kaldir;
        struct Input { float2 uv2_MainTex; };
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            fixed3 m = tex2D(_MainTex, IN.uv2_MainTex).rgb; half ton = m.b * 1.12h;
            half3 c = _Color.rgb * ton + _Kaldir * saturate(m.b - .35h);
            c = lerp(c, _Kar.rgb * ton, m.r); c = lerp(c, _Vur.rgb * ton, m.g);
            half d = tex2D(_Dokuma, IN.uv2_MainTex * float2(28, 14)).r * 2 - 1;   // 1024 px'lik yerleşimde ~4,6 px'te bir ilmek
            o.Albedo = saturate(c * (1 + d * _DokumaGuc)); o.Metallic = 0; o.Smoothness = _Glossiness; o.Emission = _EmissionColor.rgb; o.Alpha = 1;
        }
        ENDCG
    }
    Fallback "Legacy Shaders/VertexLit"
}
