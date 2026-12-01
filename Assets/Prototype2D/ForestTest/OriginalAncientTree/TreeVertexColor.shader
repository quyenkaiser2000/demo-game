Shader "TienLoKyDuyen/PillarPineVertexColor"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _CanopyBreeze ("Canopy breeze", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float4 _CanopyBreeze;
            CBUFFER_END

            struct MeshVertex { float3 position : POSITION; half4 color : COLOR; };
            struct FragmentInput { float4 position : SV_POSITION; half4 color : COLOR; };

            FragmentInput Vertex(MeshVertex input)
            {
                FragmentInput output;
                float3 position = input.position;
                float time = _Time.y;
                // Keep the broad gust in step with the paper in AncientTreeMotion.
                float gust = 0.72 * sin(time * 1.18) + 0.28 * sin(time * 2.23 + 0.8);
                // Pixel rows share horizontal edges. Move each row together so
                // neighboring mesh spans stay joined as the leaves bend.
                float flex = 0.30 * smoothstep(3.15, 4.7, position.y)
                    + 0.70 * smoothstep(4.8, 8.9, position.y);
                float leafRipple = sin(time * 1.65 + position.y * 1.37);
                position.x += _CanopyBreeze.x * flex * (0.21 * gust + 0.064 * leafRipple);
                position.y += _CanopyBreeze.x * flex * 0.035 * leafRipple;

                // Slow movement further away, with no horizontal camera dependence.
                float mistPhase = time * 0.24 + position.y * 0.27;
                position.xy += _CanopyBreeze.y * float2(
                    0.94 * sin(mistPhase), 0.13 * sin(time * 0.18 + position.x * 0.16));

                // Passing leaves shift light across the ground and briefly shade the shafts.
                float gaps = sin(time * 1.18 + position.x * 0.91 + position.y * 1.34);
                float sunMovement = 0.14 * gust + 0.075 * gaps;
                position.xy += float2(-0.454, 0.891) * sunMovement * (_CanopyBreeze.z + 0.42 * _CanopyBreeze.w);
                output.position = TransformObjectToHClip(position);
                output.color = input.color * _Tint;
                output.color.a *= 1 + _CanopyBreeze.z * (0.24 * gust + 0.20 * gaps);
                output.color.a *= 1 + _CanopyBreeze.w * (-0.18 * gust + 0.09 * gaps);
                return output;
            }

            half4 Fragment(FragmentInput input) : SV_Target
            {
                return input.color;
            }
            ENDHLSL
        }
    }
}
