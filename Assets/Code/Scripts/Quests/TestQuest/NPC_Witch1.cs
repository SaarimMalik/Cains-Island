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
        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "WITCH",
                "You must be seeking your death,<wait=0.15> Jäger.<wait=0.3> But I know few ends more painful than what awaits you here.",
                null, true, 40, true
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "WITCH",
                "I can think of a few spells that might be considered a mercy.<wait=0.3> Would that not suit a Jäger?<wait=0.3> Butchered by a witch where you sent so many?",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "It would certainly be...<wait=0.15> ironic.<wait=0.3> Unfortunately,<wait=0.15> I don't plan on dying.<wait=0.3> Not yet.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "And I assumed my attire wouldn't go unnoticed here.<wait=0.3> Is it the colour?",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "WITCH",
                "No.<wait=0.3> It's the smell.<wait=0.3> You stink of gunpowder.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "I see.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // Pause and reaction change
        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("ALVAR", "...", null, false, 40)
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "That insignia-<wait=0.15> you're a Child of Ragnar?!<wait=0.3> How...<wait=0.15> Wait-<wait=0.15> you must be Edith Ragnarsdotter!",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "In the flesh,<wait=0.15> young Jäger.<wait=0.3> Not even a great house is safe from the Crown and its Jäger hunting dogs.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Now you know my name-<wait=0.15> so what might yours be?<wait=0.3> And what did you do to disgrace yourself enough to be sent here?",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "My name is Alvar.<wait=0.3> I came here willingly.<wait=0.3> It was my choice...<wait=0.15> I am looking for someone.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "How fascinating.<wait=0.3> Love is the death of duty,<wait=0.15> even for Jägers.<wait=0.3> Looking for someone?<wait=0.3> A brother,<wait=0.15> perhaps?",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "How did you know?<wait=0.3> So you have seen him?!<wait=0.3> Where is he?",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Who could have known your order had such strong emotions?<wait=0.3> Your ilk sends murderers,<wait=0.15> traitors,<wait=0.15> and filthy Askblods here.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Thus,<wait=0.15> your brother deserves scant sympathy.<wait=0.3> Unless you suggest they are innocent?<wait=0.3> That the Crown is mistaken?!",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "Don't mock me,<wait=0.15> witch.<wait=0.3> Whatever my order and I have done,<wait=0.15> I will answer for it all.<wait=0.3> Now where is my brother?",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "I will tell you,<wait=0.15> Jäger,<wait=0.15> but that knowledge has a price.<wait=0.3> Those are the rules of this accursed island.",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "A flower shall be my payment.<wait=0.3> One unlike any other in Sedörnia-<wait=0.15> ash and crimson,<wait=0.15> like crystallised tears of a dead god.",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "One grows in an old temple from the Age of Prosperity.<wait=0.3> I will be waiting in the village.",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "Wait-<wait=0.15> what village!?",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("ALVAR", "...", null, false, 20)
        );

        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "Lucifer take you,<wait=0.15> Ragnarsdotter.",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));
        
        yield return new WaitForSeconds(0.35f);
        g.ui_manager.skipDialogue = false;
        
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox(
            "POPUP",
            "Quest started!\n\n ",
            null, false, 40, true));
        
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;
        
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox(
            "", "", null, false, 1, false, true));
        
        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.StartedQuest);
        
        yield return new WaitForSeconds(0.5f);

        g.ui_manager.QuestPopupAppear("- Find the flower");
        SetInteractible(true);
        g.player_stateManager.inputHandler.inputDisabled = false;
        //stuckZone.dialogeDone = true;
    }

    private IEnumerator AfterGiveQuestIdleDialogue()
    {
        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Go pick this old lady a flower,<wait=0.15> would you?<wait=0.3> In return,<wait=0.15> I shall give you something to aid in the search for your brother.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.5f);

        SetInteractible(true);
        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
