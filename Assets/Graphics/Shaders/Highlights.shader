Shader "Hidden/OverlayCorrect"
{
    HLSLINCLUDE
    #pragma target 4.5

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassCommon.hlsl"

    float4 _Color;

    float4 Frag(Varyings input) : SV_Target
    {
        return _Color;
    }
    ENDHLSL

    SubShader
    {
        Pass
        {
            Name "Fullscreen"

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            ENDHLSL
        }
    }
}