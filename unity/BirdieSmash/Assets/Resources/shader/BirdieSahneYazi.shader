// Sahnede duran yazı (2026-12-27, maç sonu yayın bandı): sonuç kartının başlığı ve arkasındaki koyuluk oyuncunun ARKASINDA kalır,
// raket ve saç yazının önünden geçer. Işıksız, derinlik yazmaz, derinlik sınar; örtü dokunun alfasından (yazı tipi atlası da öyle).
// Saydam kuyrukta uzaklığa göre sıralanır: arka duvarın (Sprites/Default, saydam) önünde, raketin tellerinin arkasında (r1231: kuyruk 2990'da
// duvar yazının üstüne çiziliyordu). Bulunamazsa başlık IMGUI'de çizilir (HudBant.cs).
Shader "Birdie/SahneYazi"
{
    Properties { _MainTex ("Doku", 2D) = "white" {} _Color ("Renk", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "ForceNoShadowCasting" = "True" }
        ZWrite Off ZTest LEqual Cull Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; fixed4 _Color;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata i) { v2f o; o.pos = UnityObjectToClipPos(i.vertex); o.uv = i.uv; return o; }
            fixed4 frag(v2f i) : SV_Target { fixed4 c = _Color; c.a *= tex2D(_MainTex, i.uv).a; return c; }
            ENDCG
        }
    }
    Fallback Off
}
