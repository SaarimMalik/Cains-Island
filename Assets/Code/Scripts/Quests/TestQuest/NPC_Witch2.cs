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
                "EDITH",
                "I knew you would find your way.<wait=0.3> Do you have my payment-<wait=0.15> the flower?<wait=0.3> Oh,<wait=0.15> where are my manners?<wait=0.3> Welcome to Ingrid's Town.",
                null, SFX.TestSFX, true, 40, true
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "I do have your...<wait=0.15> payment.<wait=0.3> Now where is my brother?",
                null, SFX.TestSFX, true, 40
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Eskil reached the walls and stayed with refugees for days.<wait=0.3> But the cook in the poor district says he has not seen him in weeks.",
                null, SFX.TestSFX, true, 40
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "People have been going missing of late...<wait=0.15> and I am afraid he is one of them.",
                null, SFX.TestSFX, false, 40
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "...",
                null, SFX.TestSFX, true, 40
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "In return for the flower,<wait=0.15> I shall give you this:",
                null, SFX.TestSFX, true, 40
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true)
        );

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "POPUP",
                "You received the Magnetic Bullet!\n\n ",
                null, SFX.TestSFX, false, 40, true
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true)
        );

        g.player_stateManager.hookDisabled = false;

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "It's a silver bullet I enchanted.<wait=0.3> I thought it likely you lost equipment in the fall.",
                null, SFX.TestSFX, false, 40, true
            )
        );

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "This will help you navigate the tainted forest and reach the Old City gates.<wait=0.3> That is where I suspect your brother and the others were taken.",
                null, SFX.TestSFX, false, 40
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
            "Quest completed!\n\n ",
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

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "What happened to this island?", null, SFX.TestSFX, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "First,<wait=0.15> I shall tell you this:", null, SFX.TestSFX, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I am old enough to remember the reign of the king’s great-grandfather.<wait=0.3> I have seen the most wonderful things,<wait=0.15> accomplished deeds great enough to be known throughout the whole of Sedörnia.", null, SFX.TestSFX, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Yet how many springs do you think I have left to see?<wait=0.3> Four?<wait=0.3> Five,<wait=0.15> mayhap?<wait=0.3> No magic can stop my insides from withering.", null, SFX.TestSFX, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "So I ask you,<wait=0.3> Alvar:", null, SFX.TestSFX, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "How could I,<wait=0.15> in good conscience,<wait=0.15> as a scholar of science and magic,<wait=0.15> die without even attempting to solve the greatest mystery of our time?", null, SFX.TestSFX, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "But to answer the question you asked...<wait=0.15> I don’t know.<wait=0.3> Though I shall find out.", null, SFX.TestSFX, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);

        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
