using UnityEngine;

public abstract class OnboardingPopup : MonoBehaviour
{
    public Global g;

    public string message;
    public Sprite button;

    public bool lookingForInput = false;

    void Start()
    {
        if (Global.initialized)
        {
            g = Global.Instance;
        }
        else
        {
            this.enabled = false;
            return;
        }
    }

    void Update()
    {
        if (lookingForInput)
            WhileShowing();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !lookingForInput)
        {
            lookingForInput = true;
            ShowPopup();
        }
    }

    public abstract void ShowPopup();

    public abstract void WhileShowing();

    public abstract void RemovePopup();
}
