Shader "Skybox/Doom"
{
    Properties
    {
        _MainTex ("Sky", 2D) = "grey" {}
        _Tint ("Tint Color", Color) = (0.5, 0.5, 0.5, 0.5)
        [Gamma] _Exposure ("Exposure", Range(0, 8)) = 1.0
        _Rotation ("Rotation", Range(0, 360)) = 0
        _HorizontalRepeat ("Horizontal Repeat", Range(1, 8)) = 4
        _HorizonV ("Horizon V", Range(0, 1)) = 0.21875
        _HorizonPitch ("Horizon Pitch (rad)", Range(-0.785, 0.785)) = 0
        _VerticalArc ("Vertical Arc (rad)", Range(0.2, 1.8)) = 0.785398
        _PitchScale ("Pitch Scale", Range(0.5, 2)) = 1
        _BelowHorizonColor ("Below Horizon Color", Color) = (0.08, 0.08, 0.09, 1)
        _ProjectionMode ("Projection (0=Doom, 1=Sphere)", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
        }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            half4 _Tint;
            half _Exposure;
            float _Rotation;
            float _HorizontalRepeat;
            float _HorizonV;
            float _HorizonPitch;
            float _VerticalArc;
            float _PitchScale;
            half4 _BelowHorizonColor;
            float _ProjectionMode;

            float3 RotateAroundYInDegrees(float3 vertex, float degrees)
            {
                float alpha = degrees * UNITY_PI / 180.0;
                float sina, cosa;
                sincos(alpha, sina, cosa);
                float2x2 m = float2x2(cosa, -sina, sina, cosa);
                return float3(mul(m, vertex.xz), vertex.y).xzy;
            }

            struct appdata_t
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 texcoord : TEXCOORD0;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                float3 rotated = RotateAroundYInDegrees(v.vertex.xyz, _Rotation);
                o.vertex = UnityObjectToClipPos(rotated);
                o.texcoord = rotated;
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 dir = normalize(i.texcoord);
                float u = atan2(dir.x, dir.z) * (0.5 / UNITY_PI) * _HorizontalRepeat;

                half3 lit = _Tint.rgb * 2.0 * _Exposure;

                if (_ProjectionMode <= 0.5)
                {
                    float pitch = atan2(dir.y, length(dir.xz)) + _HorizonPitch;
                    if (pitch < 0)
                        return half4(_BelowHorizonColor.rgb * lit, 1);

                    float arc = max(_VerticalArc * max(_PitchScale, 0.001), 0.01);
                    float v = saturate(_HorizonV + saturate(pitch / arc) * (1.0 - _HorizonV));
                    half4 col = tex2D(_MainTex, float2(frac(u), v));
                    return half4(col.rgb * lit, 1);
                }

                float vSphere = saturate(dir.y);
                half4 colSphere = tex2D(_MainTex, float2(frac(u), vSphere));
                return half4(colSphere.rgb * lit, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
