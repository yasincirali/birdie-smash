// Rakip raketinin kafa maskesi (2026-12-15): tel ağının elipsi (RaketSekil.KafaMaskesi) renk ve derinlik yazmadan stencil'e
// bit 64 yazar. Tüm saydamlardan önce çizilir (Transparent-50); Birdie/Iz bu bitin olduğu pikselde çizilmez, yani salınım izi
// kafanın ekrandaki alanına hiç giremez. Derinlik sınaması açık: gövdenin arkasında kalan kafa maske yazmaz.
Shader "Birdie/KafaMaske"
{
    SubShader
    {
        Tags { "Queue" = "Transparent-50" "IgnoreProjector" = "True" "RenderType" = "Transparent" "ForceNoShadowCasting" = "True" }
        ColorMask 0
        ZWrite Off ZTest LEqual Cull Off
        Stencil { Ref 64 WriteMask 64 Comp Always Pass Replace }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 vert(float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
            fixed4 frag() : SV_Target { return 0; }
            ENDCG
        }
    }
}
