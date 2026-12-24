// Vuruş, düşüş ve sayı efektlerinin tek malzemesi (2026-12-24, Core/EfektKume + Game/Fx). Olağan saydam karışım: hiçbir efekt eklemeli değil,
// arkasındaki figürü beyazlatmaz ve parlamaz (yasin 19 Ara: ayak ve vuruş hareketi ışıkla örtülmesin). Atlas: R ton, G aşınma eşiği, A biçim.
// uv.z aşınma (0 bütün, 1 bitti): fırça çizgisi soluklaşarak değil, telleri tek tek silinerek kaybolur. Derinlik yazmaz, gövde önde kalır.
Shader "Birdie/Efekt"
{
    Properties { _MainTex ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue" = "Transparent+1" "IgnoreProjector" = "True" "RenderType" = "Transparent" "ForceNoShadowCasting" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask RGB
        Cull Off Lighting Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float4 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float3 uv : TEXCOORD0; };
            v2f vert(appdata i) { v2f o; o.pos = UnityObjectToClipPos(i.vertex); o.color = i.color; o.uv = i.uv.xyz; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 t = tex2D(_MainTex, i.uv.xy); half k = saturate((t.g - i.uv.z * 1.15h + .15h) * 6.667h);
                return fixed4(t.r * i.color.rgb, t.a * i.color.a * (i.uv.z > 0 ? k : 1));
            }
            ENDCG
        }
    }
}
