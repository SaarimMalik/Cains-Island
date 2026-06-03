using System.Collections;
using UnityEngine;

public class NPC_Witch1 : InteractibleObject
{
    //public ForcePlayerStayDialogue stuckZone;
    private void Start()
    {
        if (g.save_data.QuestProgress(QuestName.TestQuest) >= (int)Q_TestQuest.PickedFlower)
        {
            gameObject.SetActive(false);
        }
    }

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
    }

    private IEnumerator GiveQuestDialogue()
    {
        g.sound_manager.PlayMusic(Music.DialogueMusic, 1f, true, 0.4f);

        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "???",
                "Welcome meager Jäger,<wait=0.15> to this accursed island.",
                null, SFX.Edith1_1, true, 40, true
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "???",
                "A flower must be picked.<wait=0.3> A flower unlike any other in Sedörnia.<wait=0.3> Ash and crimson in its coloring.<wait=0.3> Believed to be the crystallized tears of a dead god.",
                null, SFX.Edith1_2, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "???",
                "As thanks I shall provide you with equipment fit for a Jäger.<wait=0.3> I will be waiting in the village beyond the river.",
                null, SFX.Edith1_3, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));
        
        yield return new WaitForSeconds(0.35f);
        g.ui_manager.skipDialogue = false;
        
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox(
            "POPUP",
            "Quest started!\n ",
            null, SFX.TestSFX, false, 40, true));
        
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;
        
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox(
            "", "", null, SFX.TestSFX, false, 1, false, true));
        
        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.StartedQuest);
        
        yield return new WaitForSeconds(0.5f);

        g.ui_manager.QuestPopupAppear("- Find the flower");
        SetInteractible(true);
        g.player_stateManager.inputHandler.inputDisabled = false;
        //stuckZone.dialogeDone = true;

        g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);
    }

    private IEnumerator AfterGiveQuestIdleDialogue()
    {
        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("???", "Go pick this old lady a flower,<wait=0.15> would you?<wait=0.3> In return,<wait=0.15> I shall give you something to aid in your journey.", null, SFX.TestSFX, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);
        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
