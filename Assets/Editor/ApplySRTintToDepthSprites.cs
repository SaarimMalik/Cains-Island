using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class ApplySRTintToDepthSprites
{
    [MenuItem("Tools/Sprite Objects/Apply SpriteRenderer Tint to Depth-Affected Objects")]
    static void ApplyTint()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("No GameObject selected.");
            return;
        }

        GameObject root = Selection.activeGameObject;

        SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);

        Dictionary<Color, Material> materialCache = new Dictionary<Color, Material>();

        int count = 0;

        foreach (var sr in renderers)
        {
            Color tint = sr.color;

            if (tint == Color.white)
                continue;

            if (!materialCache.TryGetValue(tint, out Material mat))
            {
                Material baseMat = sr.sharedMaterial;

                if (baseMat == null)
                {
                    Debug.LogWarning($"No material on {sr.gameObject.name}");
                    continue;
                }

                mat = new Material(baseMat);
                mat.name = baseMat.name + "_Tint_" + ColorUtility.ToHtmlStringRGBA(tint);

                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", tint);
                else if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", tint);

                materialCache[tint] = mat;
            }

            sr.sharedMaterial = mat;

            count++;
        }

        Debug.Log($"Processed {count} SpriteRenderers. Created {materialCache.Count} materials.");
    }
}