Shader "Custom/LightBeam"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0, 0, 1)
        _Intensity ("Intensity", Float) = 2
        _EdgeSoftness ("Edge Softness", Float) = 2
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            float _Intensity;
            float _EdgeSoftness;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(WorldSpaceViewDir(v.vertex));
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float edge = pow(saturate(abs(dot(normalize(i.worldNormal), normalize(i.viewDir)))), _EdgeSoftness);
                float fade = 1.0 - smoothstep(0.6, 1.0, i.uv.y);
                fixed4 c = _Color * _Intensity;
                c.a = _Color.a * edge * fade;
                return c;
            }
            ENDCG
        }
    }
}
