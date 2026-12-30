Shader "Hidden/SchoolEscape/CinematicPost"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Vignette ("Vignette", Range(0, 1)) = 0.42
        _VignetteSoft ("Vignette Softness", Range(0.2, 3)) = 1.35
        _Grain ("Film Grain", Range(0, 0.2)) = 0.018
        _Saturation ("Saturation", Range(0, 2)) = 1.08
        _Contrast ("Contrast", Range(0.5, 1.8)) = 1.06
        _Tint ("Color Tint", Color) = (1, 0.985, 0.96, 1)
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            float _Vignette;
            float _VignetteSoft;
            float _Grain;
            float _Saturation;
            float _Contrast;
            fixed4 _Tint;

            float hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float2 cd = uv - 0.5;
                // 轻微色散，只在画面边缘出现
                float2 ca = cd * dot(cd, cd) * 0.012;
                fixed3 col;
                col.r = tex2D(_MainTex, uv + ca).r;
                col.g = tex2D(_MainTex, uv).g;
                col.b = tex2D(_MainTex, uv - ca).b;

                // 对比度与饱和度调色
                col = (col - 0.5) * _Contrast + 0.5;
                float luma = dot(col, float3(0.2126, 0.7152, 0.0722));
                col = lerp(float3(luma, luma, luma), col, _Saturation);
                col *= _Tint.rgb;

                // 暗角
                float d = length(cd * float2(1.0, 0.86));
                float vig = 1.0 - smoothstep(0.82 - 0.5 * _VignetteSoft, 0.82, d);
                col *= lerp(1.0, vig, _Vignette);

                // 胶片颗粒（中间调更明显，暗部稍弱）
                float n = hash12(uv * _MainTex_TexelSize.zw + frac(_Time.y) * 713.0) - 0.5;
                col += n * _Grain * (0.55 + 0.45 * (1.0 - luma));

                return fixed4(saturate(col), 1.0);
            }
            ENDCG
        }
    }
    FallBack Off
}
