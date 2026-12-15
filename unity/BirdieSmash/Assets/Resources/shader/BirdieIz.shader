// Salınım izi (raket kafasının TrailRenderer'ı), 2026-12-15 (yasin: "hala raket kafası tamamen beyaz oluyor bazen, sadece
// takipte oluyor"). Legacy Shaders/Particles/Additive ile aynı çizim (renk = 2 · köşe rengi · _TintColor · doku, eklemeli),
// tek farkı stencil: rakip raketinin kafa maskesinin (Birdie/KafaMaske, bit 64) yazdığı pikselde iz çizilmez.
// Neden: TrailRenderer'ın genişlik eğrisi izin boyuna göredir, zamana göre değil. Takipte raket yavaşlayıp dönünce iz kısalır,
// "kafadan kopuk" (YAY_KOPUK) tam genişlik noktası kafanın birkaç santim gerisine, yani kafanın üstüne düşer; yayım kapansa da
// son .12 sn'nin noktaları çizilmeye devam eder ve geri dönen kafa onların içinden geçer. Eklemeli beyaz iki kat üst üste binince
// kafanın içi tamamen beyaz görünüyordu. Maske bunu hareketten bağımsız kılar: iz kafanın ekrandaki alanına hiç giremez.
// Stencil yoksa (tampon stencil'siz) eski çizim gibi davranır. Resources/shader altında: build'e kendiliğinden girer.
Shader "Birdie/Iz"
{
    Properties
    {
        _TintColor ("Renk", Color) = (0.5, 0.5, 0.5, 0.5)
        _MainTex ("Doku", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" "ForceNoShadowCasting" = "True" }
        Blend SrcAlpha One
        ColorMask RGB
        Cull Off Lighting Off ZWrite Off
        Stencil { Ref 64 ReadMask 64 Comp NotEqual }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_ST; fixed4 _TintColor;
            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            v2f vert(appdata i) { v2f o; o.pos = UnityObjectToClipPos(i.vertex); o.color = i.color; o.uv = TRANSFORM_TEX(i.uv, _MainTex); return o; }
            fixed4 frag(v2f i) : SV_Target { return 2.0f * i.color * _TintColor * tex2D(_MainTex, i.uv); }
            ENDCG
        }
    }
}
