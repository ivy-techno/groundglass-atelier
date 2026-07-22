Shader "Groundglass Atelier/Optical Composite"
{
    Properties
    {
        _ReferenceTex ("Pinned reference", 2D) = "white" {}
        _GlobalOpacity ("Global opacity", Range(0, 1)) = 1
        _LucidaOpacity ("Lucida opacity", Range(0, 1)) = 0.28
        _ClaudeOpacity ("Claude opacity", Range(0, 1)) = 0
        _ContourStrength ("Contour strength", Range(0, 1)) = 0
        _ValueSteps ("Value steps", Range(3, 7)) = 5
        _Saturation ("Saturation", Range(0, 1)) = 0.45
        _ToneCompression ("Tone compression", Range(0, 1)) = 0.25
        _Temperature ("Temperature", Range(-1, 1)) = 0
        _MirrorX ("Mirror X", Float) = 0
        _UvScaleOffset ("UV scale and offset", Vector) = (1, 1, 0, 0)
        _QuarterTurns ("Clockwise quarter turns", Float) = 0
        _PlacementEnabled ("Placement enabled", Float) = 0
        _PlacementCentreSize ("Placement centre and size", Vector) = (0.5, 0.5, 1, 1)
        _PlacementRotation ("Placement sine and cosine", Vector) = (0, 1, 0, 0)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "GroundglassOpticalComposite"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _ReferenceTex;
            float4 _ReferenceTex_ST;
            float4 _ReferenceTex_TexelSize;
            float _GlobalOpacity;
            float _LucidaOpacity;
            float _ClaudeOpacity;
            float _ContourStrength;
            float _ValueSteps;
            float _Saturation;
            float _ToneCompression;
            float _Temperature;
            float _MirrorX;
            float4 _UvScaleOffset;
            float _QuarterTurns;
            float _PlacementEnabled;
            float4 _PlacementCentreSize;
            float4 _PlacementRotation;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 groundUv : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_OUTPUT(Varyings, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = UnityObjectToClipPos(input.positionOS);
                output.groundUv = input.uv;
                float2 mappedUv = input.uv * _UvScaleOffset.xy + _UvScaleOffset.zw;
                if (_QuarterTurns > 0.5 && _QuarterTurns < 1.5)
                    mappedUv = float2(mappedUv.y, 1.0 - mappedUv.x);
                else if (_QuarterTurns > 1.5 && _QuarterTurns < 2.5)
                    mappedUv = 1.0 - mappedUv;
                else if (_QuarterTurns > 2.5)
                    mappedUv = float2(1.0 - mappedUv.y, mappedUv.x);
                output.uv = TRANSFORM_TEX(mappedUv, _ReferenceTex);
                return output;
            }

            float Luminance(float3 colour)
            {
                return dot(colour, float3(0.2126, 0.7152, 0.0722));
            }

            float3 ClaudeGlass(float3 colour)
            {
                float luminance = Luminance(colour);
                float compressionScale = lerp(1.0, 0.55, saturate(_ToneCompression));
                float compressed = saturate(0.5 + (luminance - 0.5) * compressionScale);
                float steps = max(2.0, floor(_ValueSteps + 0.5) - 1.0);
                float simplified = floor(compressed * steps + 0.5) / steps;
                float3 moderated = lerp(simplified.xxx, colour * (simplified / max(luminance, 0.001)), _Saturation);
                float3 temperature = _Temperature >= 0
                    ? float3(1.0, 0.97, 0.90)
                    : float3(0.90, 0.96, 1.0);
                return lerp(moderated, moderated * temperature, abs(_Temperature) * 0.28);
            }

            float Contour(float2 uv)
            {
                float2 texel = _ReferenceTex_TexelSize.xy;
                float left = Luminance(tex2D(_ReferenceTex, uv - float2(texel.x, 0)).rgb);
                float right = Luminance(tex2D(_ReferenceTex, uv + float2(texel.x, 0)).rgb);
                float down = Luminance(tex2D(_ReferenceTex, uv - float2(0, texel.y)).rgb);
                float up = Luminance(tex2D(_ReferenceTex, uv + float2(0, texel.y)).rgb);
                return saturate(length(float2(right - left, up - down)) * 4.0);
            }

            fixed4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.uv;
                if (_PlacementEnabled > 0.5)
                {
                    float2 centred = input.groundUv - _PlacementCentreSize.xy;
                    float sine = _PlacementRotation.x;
                    float cosine = _PlacementRotation.y;
                    float2 unrotated = float2(
                        centred.x * cosine + centred.y * sine,
                        -centred.x * sine + centred.y * cosine);
                    float2 localUv = unrotated / max(_PlacementCentreSize.zw, float2(0.0001, 0.0001)) + 0.5;
                    if (any(localUv < 0.0) || any(localUv > 1.0)) discard;

                    uv = localUv * _UvScaleOffset.xy + _UvScaleOffset.zw;
                    if (_QuarterTurns > 0.5 && _QuarterTurns < 1.5)
                        uv = float2(uv.y, 1.0 - uv.x);
                    else if (_QuarterTurns > 1.5 && _QuarterTurns < 2.5)
                        uv = 1.0 - uv;
                    else if (_QuarterTurns > 2.5)
                        uv = float2(1.0 - uv.y, uv.x);
                    uv = TRANSFORM_TEX(uv, _ReferenceTex);
                }
                if (_MirrorX > 0.5) uv.x = 1.0 - uv.x;

                float4 reference = tex2D(_ReferenceTex, uv);
                float3 claude = ClaudeGlass(reference.rgb);
                float edge = Contour(uv) * _ContourStrength;
                float3 lucida = lerp(reference.rgb, float3(0.13, 0.12, 0.10), edge);
                float lucidaAlpha = saturate(_LucidaOpacity + edge * 0.2);
                float claudeAlpha = saturate(_ClaudeOpacity);
                float rasterAlpha = claudeAlpha + lucidaAlpha * (1.0 - claudeAlpha);
                float3 premultiplied = claude * claudeAlpha +
                    lucida * lucidaAlpha * (1.0 - claudeAlpha);
                float3 colour = rasterAlpha > 0.0001
                    ? premultiplied / rasterAlpha
                    : float3(0, 0, 0);
                float alpha = reference.a * rasterAlpha * saturate(_GlobalOpacity);
                return fixed4(colour, alpha);
            }
            ENDCG
        }
    }
    FallBack Off
}
