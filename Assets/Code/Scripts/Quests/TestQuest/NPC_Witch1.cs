using System.Collections;
using UnityEngine;

public class NPC_Witch1 : InteractibleObject
{
    public ForcePlayerStayDialogue stuckZone;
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
                "EDITH",
                "You must be seeking your death, <wait=0.15>Jäger.<wait=0.3> "
                + "But I assure you, <wait=0.15>I know few ends more indignant and painful than what awaits you on this island.<wait=0.3>",
                null, true, 40, true
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "I can, <wait=0.15>in fact, <wait=0.15>think of a few spells that could be considered a mercy.<wait=0.3> "
                + "Would that not be a fitting end for a Jäger?<wait=0.3> "
                + "Butchered by a witch, <wait=0.15>on the island where you sent so many?<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "It would certainly be...<wait=0.15>ironic.<wait=0.3> "
                + "Unfortunately, <wait=0.15>I don’t plan on dying.<wait=0.3> "
                + "Not yet.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "I assumed my attire wouldn’t go unnoticed here.<wait=0.3> "
                + "Is it the colour?<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "No.<wait=0.3> "
                + "It’s the smell—<wait=0.15>you stink of gunpowder.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "I see.<wait=0.3> "
                + "That insignia—<wait=0.15>you’re a Child of Ragnar?!<wait=0.3> "
                + "How...<wait=0.3> "
                + "Wait—<wait=0.15>you have to be Edith Ragnarsdotter!<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "In the flesh, <wait=0.15>young Jäger.<wait=0.3> "
                + "Not even a member of a great magical house is safe from the wrath of the Crown and its Jäger hunting dogs.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Now you know my name—<wait=0.15>what might yours be?<wait=0.3> "
                + "And what did you do to disgrace yourself enough to be sent here by your own kind?<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "My name is Alvar.<wait=0.3> "
                + "And I came here willingly.<wait=0.3> "
                + "It was my choice...<wait=0.3> "
                + "I am looking for someone.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "How fascinating.<wait=0.3> "
                + "Love is the death of duty, even for Jägers, it appears...<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Looking for someone?<wait=0.3> "
                + "A brother, perhaps?<wait=0.3> ",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Those are the rules of this accursed island.<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "How did you know?<wait=0.3> "
                + "So you have seen him?!<wait=0.3> "
                + "Where is he?<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Who could have known that a member of your order could possess such strong emotions?<wait=0.3> "
                + "Brother or not, your ilk only sends murderers, traitors, and filthy Askblods to this island.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Thus, your brother deserves scant sympathy.<wait=0.3> "
                + "Unless you are suggesting that people sent here are actually innocent?<wait=0.3> "
                + "That the Crown is mistaken?!<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "Don’t mock me, <wait=0.15>witch.<wait=0.3> "
                + "Whatever transgressions my order and I have committed, <wait=0.15>I will answer for them all when the time comes.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "ALVAR",
                "Now where is my brother?<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "I will tell you, <wait=0.15>Jäger, <wait=0.15>but that knowledge has a price.<wait=0.3> "
                + "Those are the rules of this accursed island.<wait=0.3>",
                null, true, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "A flower shall be my payment.<wait=0.3> "
                + "A flower unlike any other in Sedörnia.<wait=0.3> "
                + "Ash and crimson in its colouring.<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox(
                "EDITH",
                "Believed to be the crystallised tears of a dead god.<wait=0.3> "
                + "One grows in an old temple from the Age of Prosperity.<wait=0.3> "
                + "I will be waiting in the village.<wait=0.3>",
                null, false, 40
            )
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("", "", null, false, 1, false, true)
        );
        yield return new WaitForSeconds(0.35f);
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("POPUP", "Quest started!\n\n ", null, false, 40, true)
        );
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(
            g.ui_manager.DialogueBox("", "", null, false, 1, false, true)
        );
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
