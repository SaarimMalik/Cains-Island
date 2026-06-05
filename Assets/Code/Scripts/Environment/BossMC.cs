using System.Collections;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class BossMC : InteractibleObject
{
    private void Start()
    {

    }

    public override void OnInteract()
    {
        SetInteractible(false);

        StartCoroutine(Dialogue1());
    }

    private IEnumerator Dialogue1()
    {
        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "The barrier glows of crimson ashes.\n ", null, SFX.TestSFX, false, 20, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        g.ui_manager.skipDialogue = false;
        yield return new WaitForSeconds(0.5f);

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Maybe I should mention this to " + (g.witchName == "???" ? "that witch." : "Edith."), null, SFX.TestSFX, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        g.player_stateManager.inputHandler.inputDisabled = false;

        SetInteractible(true);
    }
}
