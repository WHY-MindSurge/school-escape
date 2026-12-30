Shader "SchoolEscape/Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.02,0.04,0.12,1)
        _Horizon ("Horizon", Color) = (0.55,0.30,0.18,1)
        _Bottom ("Bottom", Color) = (0.01,0.01,0.03,1)
        _StarDensity ("Stars", Range(0,1)) = 0.7
        _StarBoost ("Star Boost", Range(0,3)) = 1.0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            fixed4 _Top;
            fixed4 _Horizon;
            fixed4 _Bottom;
            half _StarDensity;
            half _StarBoost;

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float h = d.y;
                fixed4 col = lerp(_Horizon, _Top, saturate(h * 1.5));
                col = lerp(col, _Bottom, saturate(-h * 2.0));

                float lon = atan2(d.z, d.x) * 57.29578;
                float lat = asin(clamp(h, -1.0, 1.0)) * 57.29578;
                float2 p = float2(lon * 1.7, lat * 1.7);
                float2 cell = floor(p);
                float2 f = frac(p);
                float rnd = hash21(cell);
                float rnd2 = hash21(cell + 17.0);
                // 每格只在随机偏移的位置点一颗很小的圆星：以前整格一起亮，会在天上出现大方块。
                float2 jitter = float2(rnd2, hash21(cell + 41.3));
                float2 off = f - (0.2 + 0.6 * jitter);
                float star = smoothstep(0.11, 0.0, length(off)) * step(0.992, rnd) * saturate(h * 2.0 - 0.02);
                star *= star;
                col.rgb += star * float3(0.82, 0.88, 1.0) * (0.5 + 0.5 * rnd2) * _StarDensity * _StarBoost;
                return col;
            }
            ENDCG
        }
    }
}
