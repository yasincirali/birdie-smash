// Oyna'daki rekabet sahnesinin tüy topu (2026-12-23, Game/AfisTop.cs; yasin: "Vs yerine aralarında tepede ağır dönen ve göz alıcı
// bir shuttlecock olsa"). Tek geçiş, sahne ışığı almaz: Standard'da dört nokta ışık için dört ek çizim olurdu. Işık bakış uzayında
// sabittir (sol üst önden), top dönse de parlak yanı yerinde kalır. Kenar ışığı iki renk: solda senin limonun, sağda rakibin
// orkidesi; yalnız topun kendi kenarını boyar, dışına taşan hale ya da patlama yok (yasin 19 Ara). Tüy arkadan ışığı biraz geçirir.
// Köşe rengi: rgb boya, a kapanma (etek içi ve dipler koyu). Doku a kanalı: 1 tüy (ışık geçirir), 0 mantar ve iplik.
Shader "Birdie/TuyTop"
{
    Properties
    {
        _MainTex ("Doku", 2D) = "white" {}
        _Sol ("Sol kenar ışığı", Color) = (0.8, 0.95, 0.31, 1)
        _Sag ("Sağ kenar ışığı", Color) = (0.94, 0.38, 0.67, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Geometry" "RenderType" = "Opaque" "ForceNoShadowCasting" = "True" }
        Cull Back Lighting Off ZWrite On
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; fixed4 _Sol, _Sag;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 v : TEXCOORD2; fixed4 c : COLOR; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.c = v.color;
                o.n = mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(v.normal)); o.v = -UnityObjectToViewPos(v.vertex); return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 t = tex2D(_MainTex, i.uv); float3 n = normalize(i.n), v = normalize(i.v); fixed3 b = t.rgb * i.c.rgb; float ao = i.c.a;
                float nl = dot(n, float3(-0.4, 0.28, 0.873)), g = saturate((nl + 0.3) / 1.3), geri = saturate(-nl) * 0.42 * t.a;
                fixed3 isik = lerp(fixed3(0.42, 0.45, 0.54), fixed3(0.58, 0.58, 0.60), n.y * 0.5 + 0.5) + fixed3(0.70, 0.67, 0.60) * (g + geri) + fixed3(0.40, 0.37, 0.29) * saturate(n.y * 0.9 + 0.1) * (0.55 + 0.45 * t.a);   // sondaki: tepedeki sahne ışığı, etek içini aydınlatır
                float k = 1 - saturate(dot(n, v)); k = k * k * (0.35 + 0.65 * k);
                k = saturate(k * saturate(abs(n.x) * 1.6) * 1.35); fixed3 kenar = lerp(_Sol.rgb, _Sag.rgb, smoothstep(-0.35, 0.35, n.x)) * k;
                float3 h = normalize(float3(-0.4, 0.28, 0.873) + v); float p = pow(saturate(dot(n, h)), 40) * 0.16 * (1 - 0.7 * t.a);
                return fixed4((b * isik + p) * ao * (1 - 0.6 * k) + kenar * (0.4 + 0.6 * ao), 1);
            }
            ENDCG
        }
    }
}
