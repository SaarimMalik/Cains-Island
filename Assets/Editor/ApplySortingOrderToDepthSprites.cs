using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class ApplySortingOrderToDepthSprites
{
    [MenuItem("Tools/Sprite Objects/Apply Sorting Order to Depth-Affected Sprites")]
    static void ApplyZOffset()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("No GameObject selected.");
            return;
        }

        GameObject root = Selection.activeGameObject;

        SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);

        List<GameObject> selectedObjects = new List<GameObject>();

        foreach (var sr in renderers)
        {
            Transform t = sr.transform;

            int order = sr.sortingOrder;

            float baseOffset = -order * 0.02f;

            float randomOffset = Random.Range(-0.01f, 0.01f);

            Vector3 pos = t.localPosition;
            pos.z = baseOffset + randomOffset;
            t.localPosition = pos;

            selectedObjects.Add(sr.gameObject);
        }

        Selection.objects = selectedObjects.ToArray();

        Debug.Log($"Applied Z offset to {renderers.Length} SpriteRenderers.");
    }
}