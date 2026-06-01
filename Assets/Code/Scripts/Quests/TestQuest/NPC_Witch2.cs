using System.Collections;
using UnityEngine;

public class NPC_Witch2 : InteractibleObject
{
    private void Start()
    {
        if (g.save_data.QuestProgress(QuestName.TestQuest) < (int)Q_TestQuest.PickedFlower)
        {
            gameObject.SetActive(false);
        }
    }

    public override void OnInteract()
    {
        SetInteractible(false);

        if (g.save_data.QuestProgress(QuestName.TestQuest) == (int)Q_TestQuest.PickedFlower)
        {
            StartCoroutine(QuestCompleteDialogue());
        }
        else if (g.save_data.IsQuestCompleted(QuestName.TestQuest))
        {
            StartCoroutine(AfterQuestIdleDialogue());
        }
    }

    private IEnumerator QuestCompleteDialogue()
    {
        g.ui_manager.QuestPopupDisappear();

        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "???",
                "Thank you.<wait=0.3> Take this:<wait=0.15> I have enchanted it.<wait=0.3> It should make your journey a bit easier.",
                null, SFX.TestSFX, true, 40, true
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true)
        );

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "POPUP",
                "You received the Enchanted Bullet!\n ",
                null, SFX.TestSFX, false, 40, true
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true)
        );

        yield return new WaitForSeconds(0.35f);
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox(
            "POPUP",
            "Quest completed!\n ",
            null, SFX.TestSFX, false, 40, true));

        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox(
            "", "", null, SFX.TestSFX, false, 1, false, true));

        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.CompletedQuest);
        g.save_data.CompleteQuest(QuestName.TestQuest);

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);

        g.player_stateManager.inputHandler.inputDisabled = false;
        g.player_stateManager.hookDisabled = false;
    }

    private IEnumerator AfterQuestIdleDialogue()
    {
        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.InitChoices("How did you know I was a Jäger?", "What happened to this island?", "That insignia...");

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        if (g.ui_manager.selectedChoice == 0)
        {
            g.ui_manager.selectedChoice = -1;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "How did you know I was a Jäger?", null, SFX.TestSFX, true, 40, true
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "???", "It's the smell.<wait=0.3> You stink of gunpowder.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "<cps=10>...<cps=40>The welcome I expected.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;
        }
        else if (g.ui_manager.selectedChoice == 1)
        {
            g.ui_manager.selectedChoice = -1;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "What happened to this island?", null, SFX.TestSFX, true, 40, true
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "???", "I...<wait=0.15> dont know enough.<wait=0.3> But something has sprouted.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "???", "Old magic,<wait=0.15> from the Age of Prosperity.", null, SFX.TestSFX, false, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "I see.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;
        }
        else if (g.ui_manager.selectedChoice == 2)
        {
            g.ui_manager.selectedChoice = -1;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "That insignia...", null, SFX.TestSFX, true, 40, true
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "You're Edith Ragnarsdotter!", null, SFX.TestSFX, false, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;
        }
        else if (g.ui_manager.selectedChoice == -1)
        {

        }

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);

        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
