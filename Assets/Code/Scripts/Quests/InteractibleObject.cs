using DG.Tweening;
using UnityEngine;

public abstract class InteractibleObject : MonoBehaviour
{
    public Global g;

    private bool withinCollider = false;
    public bool interactible = true;

    void Awake()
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
        if (Input.GetKeyDown(KeyCode.E) && withinCollider && interactible
            && (g.player_stateManager.GetCurrentState() == g.player_stateManager.idleState || g.player_stateManager.GetCurrentState() == g.player_stateManager.townIdleState))
        {
            OnInteract();
        }
    }

    public void SetInteractible(bool value)
    {
        interactible = value;

        if (!interactible && withinCollider)
        {
            DOTween.Kill("InteractFade");
            g.ui_manager.interactPopup.DOFade(0f, 0.25f).SetId("InteractFade");
        }
        else if (interactible && withinCollider)
        {
            DOTween.Kill("InteractFade");
            g.ui_manager.interactPopup.DOFade(1f, 0.25f).SetId("InteractFade");
        }
    }

    public abstract void OnInteract();

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            withinCollider = true;

            if (interactible)
            {
                DOTween.Kill("InteractFade");
                g.ui_manager.interactPopup.DOFade(1f, 0.25f).SetId("InteractFade");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            withinCollider = false;

            DOTween.Kill("InteractFade");
            g.ui_manager.interactPopup.DOFade(0f, 0.25f).SetId("InteractFade");
        }
    }
}
