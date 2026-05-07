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

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Look at you!<wait=0.3> You made it.<wait=0.3> You are not only a Jäger in name,<wait=0.15> it would appear.<wait=0.3> Do you have my flower?<wait=0.3> Oh,<wait=0.15> and where are my manners?<wait=0.3> Welcome to Ingrid's Town!", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "No thanks to you.<wait=0.3> What were those things?<wait=0.3> Draugen?<wait=0.3> I have never fought anything like them.<wait=0.3> What happened to this island?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I don't know what they are.<wait=0.15> Only that there are thousands of them,<wait=0.15> and that the townspeople have referred to them as Warriors of Cain since long before I arrived.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Warriors of...<wait=0.15> Cain.<wait=0.3> So I assume that this Cain caused whatever happened to the island.<wait=0.3> Who is he?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Yes,<wait=0.15> that is my current hypothesis.<wait=0.3> And the question is not who,<wait=0.15> but what.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "The townspeople certainly seem to fear him...<wait=0.15>even more than mothers fear Näcken.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "So he is a väsen?<wait=0.3> A really powerful one?<wait=0.3> Something left over from the War of Creation?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Perhaps,<wait=0.15> Jäger...<wait=0.3> Perhaps.<wait=0.3> But let us not dwell on such dark things.<wait=0.3> I believe you picked me a flower?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I did.<wait=0.3> Now tell me where my brother is.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I shall tell you what I know.<wait=0.3> But first,<wait=0.15> as promised,<wait=0.15> here is something that should aid you.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "You received the Magnetic Bullet!\n\n ", null, false, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        g.player_stateManager.hookDisabled = false;

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "This is a silver bullet that I have enchanted for you.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I know that your ilk has all manner of equipment like this,<wait=0.15> and I thought you might have lost yours after falling from the wall.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "It ought to make navigating the dense forest a lot easier.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Well,<wait=0.15> thank you,<wait=0.15> but why would I need this?<wait=0.3> You said that he lives here in town?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "And he did.<wait=0.3> Eskil was his name,<wait=0.15> right?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Yes,<wait=0.15> Eskil.<wait=0.3> <i>Was</i> his name?<wait=0.3> You said he was here.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I said that I had seen him.<wait=0.3> I also mentioned that our little town has had some difficult times as of late.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Over a dozen people have gone missing,<wait=0.15> and I am sorry to inform you that your brother is one of them.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I thought you said the town was safe!?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "It is—<wait=0.15>or has been.<wait=0.3> All the people who have gone missing were technically outside the city walls.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Though everything between the rivers had always been safe before.<wait=0.3> The walls were only good for cover against the wind.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Well,<wait=0.15> I don’t think it was the wind that took my brother.<wait=0.3> Where were they last seen?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Near the old tree right outside the walls.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "...", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "Quest completed!\n\n ", null, false, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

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

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I wish you luck,<wait=0.15> Jä—...<wait=0.3> Alvar.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);

        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
