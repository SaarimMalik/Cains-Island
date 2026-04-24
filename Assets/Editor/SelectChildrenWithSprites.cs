using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SelectChildrenWithSprites
{
    [MenuItem("Tools/Sprite Objects/Select Children With SpriteRenderer")]
    static void SelectChildrenWithSpriteRenderer()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("No GameObject selected.");
            return;
        }

        GameObject root = Selection.activeGameObject;

        List<GameObject> selectedObjects = new List<GameObject>();

        SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);

        foreach (var sr in renderers)
        {
            selectedObjects.Add(sr.gameObject);
        }

        Selection.objects = selectedObjects.ToArray();

        Debug.Log($"Selected {selectedObjects.Count} objects with SpriteRenderer.");
    }
}