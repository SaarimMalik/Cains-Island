using UnityEngine;

public class ClearPopupInBoss : MonoBehaviour
{
    // DELETE THIS

    Global g;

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

        g.ui_manager.QuestPopupDisappear();
    }
}
