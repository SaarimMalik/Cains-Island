#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ConvertSpriteToQuad
{
    private const string RootFolder = "Assets/GeneratedSpriteQuads";
    private const string MeshFolder = RootFolder + "/Meshes";
    private const string MaterialFolder = RootFolder + "/Materials";

    [MenuItem("Tools/Sprite Objects/Convert Sprites To Quads")]
    private static void ConvertSelected()
    {
        var renderers = Selection.GetFiltered<SpriteRenderer>(SelectionMode.Editable | SelectionMode.Deep);

        if (renderers == null || renderers.Length == 0)
        {
            Debug.LogWarning("No SpriteRenderers selected.");
            return;
        }

        EnsureFolderHierarchy();

        int converted = 0;

        Undo.SetCurrentGroupName("Convert SpriteRenderers To Quads");
        int undoGroup = Undo.GetCurrentGroup();

        foreach (var sr in renderers)
        {
            if (sr == null || sr.sprite == null)
                continue;

            ConvertOne(sr);
            converted++;
        }

        Undo.CollapseUndoOperations(undoGroup);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Converted {converted} SpriteRenderer(s) to quad mesh object(s).");
    }

    private static void ConvertOne(SpriteRenderer sr)
    {
        var go = sr.gameObject;
        var sprite = sr.sprite;

        // Cache SpriteRenderer settings BEFORE removing it
        Color color = sr.color;
        int sortingLayerID = sr.sortingLayerID;
        int sortingOrder = sr.sortingOrder;

        Undo.RegisterFullObjectHierarchyUndo(go, "Convert SpriteRenderer To Quad");

        // Remove SpriteRenderer first
        Undo.DestroyObjectImmediate(sr);

        // Now add mesh components
        var mf = Undo.AddComponent<MeshFilter>(go);
        var mr = Undo.AddComponent<MeshRenderer>(go);

        mf.sharedMesh = GetOrCreateQuadMesh(sprite);
        mr.sharedMaterial = GetOrCreateLitMaterial(sprite.texture);

        // Restore sorting settings
        mr.sortingLayerID = sortingLayerID;
        mr.sortingOrder = sortingOrder;

        // Lighting / shadows
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        mr.receiveShadows = true;

        // Apply sprite tint
        var mpb = new MaterialPropertyBlock();
        mpb.SetColor("_BaseColor", color);
        mr.SetPropertyBlock(mpb);
    }

    private static void CopyRendererSettings(SpriteRenderer src, MeshRenderer dst)
    {
        dst.sortingLayerID = src.sortingLayerID;
        dst.sortingOrder = src.sortingOrder;

        dst.shadowCastingMode = ShadowCastingMode.On;
        dst.receiveShadows = true;

        dst.lightProbeUsage = LightProbeUsage.BlendProbes;
        dst.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
        dst.allowOcclusionWhenDynamic = true;
    }

    private static void ApplySpriteColor(SpriteRenderer src, MeshRenderer dst)
    {
        var mpb = new MaterialPropertyBlock();
        dst.GetPropertyBlock(mpb);

        // HDRP/Lit uses _BaseColor for tinting.
        mpb.SetColor("_BaseColor", src.color);

        dst.SetPropertyBlock(mpb);
    }

    private static Mesh GetOrCreateQuadMesh(Sprite sprite)
    {
        string key = MakeSpriteMeshKey(sprite);
        string path = $"{MeshFolder}/{sprite.name}_{key}.asset";

        var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
            return existing;

        Mesh mesh = new Mesh();
        mesh.name = sprite.name + "_Mesh";

        // Use Unity's built-in sprite geometry directly
        Vector2[] spriteVertices = sprite.vertices;
        Vector2[] spriteUVs = sprite.uv;
        ushort[] spriteTriangles = sprite.triangles;

        Vector3[] vertices = new Vector3[spriteVertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = new Vector3(
                spriteVertices[i].x,
                spriteVertices[i].y,
                0f
            );
        }

        int[] triangles = new int[spriteTriangles.Length];

        for (int i = 0; i < triangles.Length; i++)
        {
            triangles[i] = spriteTriangles[i];
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = spriteUVs;

        // Required for HDRP lighting
        Vector3[] normals = new Vector3[vertices.Length];
        Vector4[] tangents = new Vector4[vertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            normals[i] = Vector3.back;
            tangents[i] = new Vector4(1, 0, 0, 1);
        }

        mesh.normals = normals;
        mesh.tangents = tangents;

        mesh.RecalculateBounds();

        AssetDatabase.CreateAsset(mesh, path);

        return mesh;
    }

    private static Vector2[] GetQuadUVs(Sprite sprite, bool flipX, bool flipY)
    {
        Vector2[] uv = sprite.uv;

        // Fallback for odd cases.
        if (uv == null || uv.Length < 4)
        {
            Rect r = sprite.textureRect;
            Texture2D tex = sprite.texture;

            float u0 = r.xMin / tex.width;
            float v0 = r.yMin / tex.height;
            float u1 = r.xMax / tex.width;
            float v1 = r.yMax / tex.height;

            uv = new[]
            {
                new Vector2(u0, v0), // bl
                new Vector2(u0, v1), // tl
                new Vector2(u1, v1), // tr
                new Vector2(u1, v0)  // br
            };
        }

        Vector2 bl = uv[0];
        Vector2 tl = uv[1];
        Vector2 tr = uv[2];
        Vector2 br = uv[3];

        if (flipX)
        {
            (bl, br) = (br, bl);
            (tl, tr) = (tr, tl);
        }

        if (flipY)
        {
            (bl, tl) = (tl, bl);
            (br, tr) = (tr, br);
        }

        return new[] { bl, tl, tr, br };
    }

    private static Material GetOrCreateLitMaterial(Texture texture)
    {
        string key = MakeTextureKey(texture);
        string path = $"{MaterialFolder}/{texture.name}_{key}.mat";

        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
            return existing;

        Shader shader = Shader.Find("HDRP/Lit");

        if (shader == null)
        {
            Debug.LogError("HDRP/Lit shader not found.");
            return null;
        }

        Material mat = new Material(shader);
        mat.name = texture.name + "_HDRP_Sprite";

        // Main texture
        mat.SetTexture("_BaseColorMap", texture);

        // IMPORTANT:
        // Transparent surface mode
        mat.SetFloat("_SurfaceType", 1); // 0 Opaque, 1 Transparent

        // Alpha blending
        mat.SetFloat("_BlendMode", 0);

        // Preserve sprite transparency
        mat.SetFloat("_AlphaCutoffEnable", 0);

        // Double sided for 2D sprites
        mat.SetFloat("_DoubleSidedEnable", 1);

        // Enable transparency depth
        mat.SetFloat("_TransparentZWrite", 1);

        // Disable backface culling
        mat.SetFloat("_CullMode", 0);

        // HDRP keywords
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.EnableKeyword("_ENABLE_FOG_ON_TRANSPARENT");

        // Correct render queue
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        // Neutral tint
        mat.SetColor("_BaseColor", Color.white);

        AssetDatabase.CreateAsset(mat, path);

        return mat;
    }

    private static void EnsureFolderHierarchy()
    {
        EnsureFolder("Assets", "GeneratedSpriteQuads");
        EnsureFolder(RootFolder, "Meshes");
        EnsureFolder(RootFolder, "Materials");
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = $"{parent}/{child}";
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static string MakeSpriteMeshKey(Sprite sprite)
    {
        string uvString = "";
        var uv = sprite.uv;
        if (uv != null)
        {
            for (int i = 0; i < uv.Length; i++)
                uvString += $"{uv[i].x:F6},{uv[i].y:F6};";
        }

        string src = $"{sprite.name}|{sprite.texture.name}|{sprite.rect.x:F3},{sprite.rect.y:F3},{sprite.rect.width:F3},{sprite.rect.height:F3}|{sprite.pixelsPerUnit:F3}|{uvString}";
        return Hash128.Compute(src).ToString().Substring(0, 8);
    }

    private static string MakeTextureKey(Texture texture)
    {
        string src = $"{texture.name}|{AssetDatabase.GetAssetPath(texture)}|{texture.width}x{texture.height}";
        return Hash128.Compute(src).ToString().Substring(0, 8);
    }
}
#endif