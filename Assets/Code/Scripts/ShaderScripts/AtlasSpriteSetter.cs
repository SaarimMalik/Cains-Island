using UnityEngine;

[ExecuteAlways]
public class AtlasSpriteSetter : MonoBehaviour
{
    public Texture2D atlasTexture;

    [Header("Sprite Rect In Pixels")]
    public Rect pixelRect;

    Renderer rend;
    MaterialPropertyBlock mpb;

    static readonly int SpriteRectID =
        Shader.PropertyToID("_SpriteRect");

    void Awake()
    {
        rend = GetComponent<Renderer>();

        mpb = new MaterialPropertyBlock();

        UpdateRect();
    }

    void OnValidate()
    {
        if (rend == null)
            rend = GetComponent<Renderer>();

        if (mpb == null)
            mpb = new MaterialPropertyBlock();

        UpdateRect();
    }
    void UpdateRect()
    {
        if (atlasTexture == null)
            return;

        // Small inset prevents texture bleeding
        float inset = 0.5f;

        float texWidth = atlasTexture.width;
        float texHeight = atlasTexture.height;

        // Convert pixel rect -> normalized UV rect
        float x = (pixelRect.x + inset) / texWidth;

        // IMPORTANT:
        // Unity textures use bottom-left UV origin
        // Sprite editor visually behaves top-left
        float y = 1f -
                  ((pixelRect.y + pixelRect.height - inset)
                  / texHeight);

        float width =
            (pixelRect.width - inset * 2f)
            / texWidth;

        float height =
            (pixelRect.height - inset * 2f)
            / texHeight;

        Vector4 uvRect = new Vector4(
            x,
            y,
            width,
            height
        );

        rend.GetPropertyBlock(mpb);

        mpb.SetVector(SpriteRectID, uvRect);

        rend.SetPropertyBlock(mpb);
    }
}