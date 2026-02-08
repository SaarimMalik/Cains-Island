using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    Global g;

    public Canvas playerUICanvas;
    public EventSystem eventSystem;

    [Header("Screen Effects:")]
    public Image blackFadeImage;

    void Awake()
    {
        g = Global.Instance;
    }

    void Update()
    {
        
    }
}
