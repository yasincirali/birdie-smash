// Seyirci (2026-12-19, yasin gelişim listesi madde 5: kapsül-küre figürler yerine alçak poligon, pozlu seyirci). Bütün tribün
// tek malzeme: figür ağları (Game/Seyirci.cs) köşe renginde bölge maskesi taşır (r ten, g giysi, b saç, a alt giysi); renkler
// figür başına MaterialPropertyBlock ile örnek özelliğidir, GPU örneklemesi aynı poz ağını tek çizimde gönderir. Işık yarım Lambert
// (eski Standard malzemeyle aynı yayın ışığı ve tavan spotları, ForwardAdd dahil); gölge almaz, vermez (tribün kortun dışında).
// Örnekleme türevi build'de kalsın diye Resources/shader/SeyirciMat.mat (DemoKurulum üretir) bu gölgelendiriciyi örneklemeli taşır.
Shader "Birdie/Seyirci"
{
    Properties
    {
        _Giysi ("Giysi", Color) = (0.9, 0.35, 0.3, 1)
        _Ten ("Ten", Color) = (0.95, 0.78, 0.65, 1)
        _Sac ("Saç", Color) = (0.12, 0.09, 0.06, 1)
        _Alt ("Alt giysi", Color) = (0.15, 0.18, 0.24, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 150
        CGPROGRAM
        #pragma surface surf Yumusak noshadow nolightmap nodynlightmap nodirlightmap nometa noshadowmask exclude_path:deferred exclude_path:prepass
        #pragma multi_compile_instancing
        #pragma instancing_options assumeuniformscaling
        #pragma target 3.0
        struct Input { float4 color : COLOR; };
        UNITY_INSTANCING_BUFFER_START(Seyirci)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Giysi)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Ten)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Sac)
            UNITY_DEFINE_INSTANCED_PROP(fixed4, _Alt)
        UNITY_INSTANCING_BUFFER_END(Seyirci)
        // Yarım Lambert (Valve): yüzün ışığa bakmayan tarafı tümüyle kararmaz, (n·l·½+½)². r414: düz Lambert'te tepeden gelen
        // yayın ışığında başın üst halkası parlak, yüz koyu bant gibi okunuyordu. Oyuncak çizgisine uyan yumuşak geçiş.
        half4 LightingYumusak(SurfaceOutput s, half3 lightDir, half atten)
        {
            half d = dot(s.Normal, lightDir) * .5h + .5h;
            half4 c; c.rgb = s.Albedo * _LightColor0.rgb * (d * d * atten); c.a = s.Alpha; return c;
        }
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 m = IN.color;
            fixed3 c = UNITY_ACCESS_INSTANCED_PROP(Seyirci, _Ten).rgb * m.r + UNITY_ACCESS_INSTANCED_PROP(Seyirci, _Giysi).rgb * m.g
                     + UNITY_ACCESS_INSTANCED_PROP(Seyirci, _Sac).rgb * m.b + UNITY_ACCESS_INSTANCED_PROP(Seyirci, _Alt).rgb * m.a;
            o.Albedo = c; o.Alpha = 1;
        }
        ENDCG
    }
    Fallback "Legacy Shaders/VertexLit"
}
