using System.Collections;
using UnityEngine;

public class NPC_Witch1 : InteractibleObject
{
    public override void OnInteract()
    {
        SetInteractible(false);

        if (g.save_data.QuestProgress(QuestName.TestQuest) == (int)Q_TestQuest.NotStartedQuest)
        {
            StartCoroutine(GiveQuestDialogue());
        }
        else if (g.save_data.QuestProgress(QuestName.TestQuest) == (int)Q_TestQuest.StartedQuest)
        {
            StartCoroutine(AfterGiveQuestIdleDialogue());
        }
        else if (g.save_data.QuestProgress(QuestName.TestQuest) == (int)Q_TestQuest.PickedFlower)
        {
            StartCoroutine(QuestCompleteDialogue());
        }
        else if (g.save_data.IsQuestCompleted(QuestName.TestQuest))
        {
            StartCoroutine(AfterQuestIdleDialogue());
        }
        else
        {
            SetInteractible(true);
        }
    }

    private IEnumerator GiveQuestDialogue()
    {
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "The flower I desire blooms exclusively by these desolate plains.<wait=0.4> But alas,<wait=0.2> the path forward is dangerous.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "Answer me my desire,<wait=0.2> and I may answer you yours.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "Flower quest started!\n\n ", null, false, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.StartedQuest);

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);
    }

    private IEnumerator AfterGiveQuestIdleDialogue()
    {
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "Answer me my desire,<wait=0.2> and I may answer you yours.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);
    }

    private IEnumerator QuestCompleteDialogue()
    {
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "Oh?<wait=0.4> Well,<wait=0.2> this is a wonderful sample,<wait=0.2> suitable for even the most complex recipes my mind harbors!", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "You have my thanks,<wait=0.2> Jäger.<wait=0.4> Take this.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "Flower quest completed:<wait=0.4> You received the Magnetic Bullet!\n\n ", null, false, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.CompletedQuest);
        g.save_data.CompleteQuest(QuestName.TestQuest);

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);
    }

    private IEnumerator AfterQuestIdleDialogue()
    {
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "You have my thanks.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);
    }
}
