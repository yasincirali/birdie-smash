// Işın raketinin halesi (2026-12-17, yasin: "double çizgi oluyor artık onun da olmaması gerekiyor"). Eski hale çerçeve ağının
// kafa merkezinden %9 büyütülmüş eklemeli kopyasıydı: kopya borunun etrafında değil, kafanın dışına kaymış ikinci bir halka
// olarak çiziliyordu (uzaktan çift çerçeve). Olağan yol (kabuk/dış hat): aynı ağ, her köşe kendi normali boyunca _Kalin kadar
// şişirilir; kabuk borunun çevresini eşit sarar. Parlaklık bakış-normal açısıyla söner (borunun ortası dolu, kenarları yumuşak):
// çerçeve tek, kalın, parlayan bir çizgi okunur. Legacy Particles/Additive ile aynı renk sözleşmesi (_TintColor = renk · .5).
// Resources/shader altında: build'e kendiliğinden girer. Bulunamazsa hale kurulmaz (PlayerView.IsinKur), kaydırılmış kopya yok.
Shader "Birdie/Hale"
{
    Properties
    {
        _TintColor ("Renk", Color) = (0.5, 0.5, 0.5, 0.5)
        _Kalin ("Kalınlık (nesne birimi)", Float) = 0.01
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "ForceNoShadowCasting" = "True" }
        Blend SrcAlpha One
        ColorMask RGB
        Cull Back Lighting Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            fixed4 _TintColor; float _Kalin;
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { float4 pos : SV_POSITION; float k : TEXCOORD0; };
            v2f vert(appdata v)
            {
                v2f o; float3 n = normalize(v.normal); v.vertex.xyz += n * _Kalin; o.pos = UnityObjectToClipPos(v.vertex);
                float3 wn = normalize(UnityObjectToWorldNormal(n)); float3 bak = normalize(WorldSpaceViewDir(v.vertex));
                o.k = saturate(dot(wn, bak)); return o;
            }
            fixed4 frag(v2f i) : SV_Target { fixed4 c = 2.0f * _TintColor; c.a *= i.k * i.k; return c; }
            ENDCG
        }
    }
}
