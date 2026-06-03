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
        g.sound_manager.PlayMusic(Music.DialogueMusic, 1f, true, 0.4f);

        g.ui_manager.QuestPopupDisappear();

        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                g.witchName,
                "Thank you.<wait=0.3> Take this:<wait=0.15> I have enchanted it.<wait=0.3> It should make your journey a bit easier.",
                null, SFX.Edith2_1, true, 40, true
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

        g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);

        g.ui_manager.QuestPopupAppear("- Exit the town and climb the tree");
    }

    private IEnumerator AfterQuestIdleDialogue()
    {
        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.InitChoices("How did you know I was a Jäger?", "What happened to this island?", "That insignia...");

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        if (g.ui_manager.selectedChoice == 0)
        {
            g.sound_manager.PlayMusic(Music.DialogueMusic, 1f, true, 0.4f);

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
                    g.witchName, "It's the smell.<wait=0.3> You stink of gunpowder.", null, SFX.Edith3_1_1, true, 40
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

            g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);
        }
        else if (g.ui_manager.selectedChoice == 1)
        {
            g.sound_manager.PlayMusic(Music.DialogueMusic, 1f, true, 0.4f);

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
                    g.witchName, "I...<wait=0.15> dont know enough.<wait=0.3> But something has sprouted.<wait=0.3> Old magic,<wait=0.15> from the Age of Prosperity.", null, SFX.Edith3_2_1, true, 40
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

            g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);
        }
        else if (g.ui_manager.selectedChoice == 2)
        {
            g.sound_manager.PlayMusic(Music.DialogueMusic, 1f, true, 0.4f);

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

            g.witchName = "EDITH";

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "In the flesh,<wait=0.15> young Jäger.<wait=0.3> Not even a member of a great magical house is safe from the wrath of the Crown and its Jäger hunting dogs.", null, SFX.Edith3_3_1, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "Now you know my name—<wait=0.15> what might yours be?<wait=0.3> And what did you do to disgrace yourself enough to be sent here by your own kind?", null, SFX.Edith3_3_2, false, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "I am Alvar and I came here seeking something.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "You seek something<cps=10>...<cps=40><wait=0.3> Ah,<wait=0.15> you must be seeking your death.", null, SFX.Edith3_3_3, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "To be butchered on the island where you sent so many?", null, SFX.Edith3_3_4, false, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "...I seek to rescue my brother.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "A brother?<wait=0.3> Who could have known that a member of your order could possess such strong emotions?", null, SFX.Edith3_3_5, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "Brother or not,<wait=0.15> your ilk only sends murderers,<wait=0.15> traitors,<wait=0.15> and filthy Askblods to this island.<wait=0.3> Thus,<wait=0.15> your brother deserves scant sympathy.", null, SFX.Edith3_3_6, false, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "Unless you are suggesting that people sent here are actually innocent?<wait=0.3> That the Crown is mistaken?!", null, SFX.Edith3_3_7, false, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "Do not mock me,<wait=0.15> witch.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);
        }
        else if (g.ui_manager.selectedChoice == -1)
        {
            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    "ALVAR", "Nevermind.", null, SFX.TestSFX, true, 40, true
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;

            g.ui_manager.dialogueRoutine = StartCoroutine(
                g.ui_manager.DialogueBox(
                    g.witchName, "Scram.", null, SFX.TestSFX, true, 40
                    )
                );

            while (!g.ui_manager.skipDialogue)
                yield return null;

            g.ui_manager.skipDialogue = false;
        }

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);

        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
