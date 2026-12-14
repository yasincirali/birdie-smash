// Uzak raket kordajı: ince tel kenar yumuşatması (phone-wire AA, Emil Persson, GPU Pro 4 / Humus "Phone-wire AA").
// 2026-12-14 (yasin: "rakibin raketinin içi beyaz gözüküyor, bunu çözmüştük ama yeniden başımıza geldi; best-practice
// çözüm, kalıcı olsun"). Eski yol: 43 silindir tel + kare başına tahmini alfa (PlayerView.KordajGuncelle). Teller ekranda bir
// pikselin altına inince çoklu örnekleme ve çözünürlük basamağıyla örtü değişiyor, alfa tahmini 30 Eki ve 14 Kas'ta iki kez
// ayarlanmak zorunda kalmıştı. Bu gölgelendirici tahmin etmez, ölçer:
//   · Her tel tek şerit (RaketSekil.KordajAgi): köşe konumu tel ekseninde, uv2 = tel doğrultusu, uv3 = (yan −1/+1, yarıçap).
//   · Şerit kameraya döner (tel doğrultusu × bakış). Telin ekrandaki gerçek yarıçapı r px hesaplanır; çizilen yarı genişlik
//     H = 2·max(r, _MinPx). Kesit üçgen profil (ortada tepe, kenarda 0, kenar yumuşak) ve tepe alfası r / max(r, _MinPx):
//     şeridin ekrana bıraktığı toplam örtü her zaman 2r px, yani gerçek tel kadar. Uzakta teller üst üste binse de birikim
//     fiziksel örtüyle sınırlı (ince pus), yakında tel kendi kalınlığında, yumuşak kenarlı.
//   · Işıksız, gölgesiz, derinlik yazmaz, iki yüzlü (şerit tek kat: tel her açıdan bir kez çizilir).
// Resources/shader altında: build'e kendiliğinden girer (Kordaj.Malzeme bulamazsa eski tel yoluna döner ve günlüğe yazar).
Shader "Birdie/Kordaj"
{
    Properties
    {
        _Color ("Renk", Color) = (0.80, 0.84, 0.88, 0.22)
        _MinPx ("En ince yarıçap (px)", Float) = 0.75
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" "ForceNoShadowCasting" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _MinPx;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 yon : TEXCOORD1;
                float2 yan : TEXCOORD2;
            };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float s : TEXCOORD0;
                float tepe : TEXCOORD1;
            };

            v2f vert(appdata i)
            {
                v2f o;
                float3 wp = mul(unity_ObjectToWorld, float4(i.vertex.xyz, 1)).xyz;
                float3 d = mul((float3x3)unity_ObjectToWorld, i.yon);
                float olc = length(d); d = olc > 1e-6 ? d / olc : float3(0, 1, 0);
                float3 bak = _WorldSpaceCameraPos - wp;
                float3 c = cross(d, bak); float cl = length(c);
                float3 yan = cl > 1e-6 ? c / cl : float3(0, 0, 0);   // tel kameraya dik bakıyorsa şerit kapanır (uçtan görülen tel)
                float4 cp = mul(UNITY_MATRIX_VP, float4(wp, 1));
                float w = max(abs(cp.w), 1e-4);
                float pxM = abs(UNITY_MATRIX_P[1][1]) * _ScreenParams.y * 0.5 / w;   // dünya metresi başına piksel (bu derinlikte)
                float rW = i.yan.y * olc;                                            // tel yarıçapı, dünya ölçeğinde
                float r = rW * pxM;
                float rc = max(r, _MinPx);
                float H = 2 * rc;                                                    // üçgen profil: alan 2r için tepe r/rc
                wp += yan * (H / max(pxM, 1e-6)) * i.yan.x;
                o.pos = mul(UNITY_MATRIX_VP, float4(wp, 1));
                o.s = i.yan.x;
                o.tepe = saturate(r / rc);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = _Color;
                c.a *= i.tepe * saturate(1 - abs(i.s));
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
