using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class HighlightsMaskPass : CustomPass
{
    [Header("Objects to keep visible")]
    [SerializeField] private LayerMask highlightedLayer;

    [Header("Fullscreen dark overlay material")]
    [SerializeField] private Material overlayMaterial;

    [Range(0f, 1f)]
    public float intensity = 0f;

    [ColorUsage(false, true)]
    private Color overlayColor = new Color(0f, 0f, 0f, 0.85f);

    protected override void AggregateCullingParameters(ref ScriptableCullingParameters cullingParameters, HDCamera hdCamera)
    {
        cullingParameters.cullingMask |= (uint)highlightedLayer.value;
    }

    protected override void Execute(CustomPassContext ctx)
    {
        if (overlayMaterial == null)
            return;

        Color c = overlayColor;
        c.a *= intensity;

        ctx.propertyBlock.SetColor("_Color", c);

        CoreUtils.DrawFullScreen(ctx.cmd, overlayMaterial, ctx.propertyBlock);

        CustomPassUtils.DrawRenderers(ctx, highlightedLayer);
    }

    protected override void Cleanup() { }
}