using System.Collections;
using UnityEngine;

public class NPC_Witch1 : InteractibleObject
{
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

        // WITCH: "You must be seeking your death..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "You must be seeking your death,<wait=0.15> Jäger.<wait=0.3> But I assure you,<wait=0.15> I know few ends more indignant and painful than what awaits you on this island.", null, true, 40, true));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // WITCH: "I can, in fact, think of a few spells..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "I can,<wait=0.15> in fact,<wait=0.15> think of a few spells that could be considered a mercy.<wait=0.3> Would not that be a fitting end for a Jäger?<wait=0.3>", null, false, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // WITCH: "Butchered by a witch..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "Butchered by a witch,<wait=0.15> on the island where you sent so many?<wait=0.3>", null, false, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "It would certainly be... ironic."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "It would certainly be...<wait=0.15> ironic.<wait=0.3> Unfortunately,<wait=0.15> I don't plan on dying.<wait=0.3> Not yet.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // WITCH: "What a shame..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "What a shame.<wait=0.3> Judging by the size of you,<wait=0.15> it would have been a feast,<wait=0.15> Jäger.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "I assumed my attire..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I assumed my attire wouldn't go unnoticed here.<wait=0.3> Is it the colour?<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // WITCH: "No. It's the smell..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "No.<wait=0.3> It's the smell — you stink of gunpowder.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "I see. What's that about a feast..." [pause + reaction change]
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I see.<wait=0.3> What's that about a feast...<wait=0.6> That insignia — you're a Child of Ragnar?!<wait=0.3> How...<wait=0.3> Wait — you have to be Edith Ragnarsdotter!<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "In the flesh..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "In the flesh,<wait=0.15> young Jäger.<wait=0.3> Not even a member of one of the great magical houses is safe from the wrath of the Crown and its hunting dogs.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "Perhaps, but My Lady..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Perhaps,<wait=0.15> but My Lady,<wait=0.15> you said that the King was a spoiled bloodthirsty kid that...<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "I know very well what I said..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I know very well what I said.<wait=0.3> And I stand by every word.<wait=0.3> Now you know my name,<wait=0.15> what might yours be?<wait=0.3> And what did you do?<wait=0.3> To disgrace yourself enough to be sent here by your own kind?<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "My name is Alvar..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "My name is Alvar.<wait=0.3> And I came here willingly.<wait=0.3> It was my choice.<wait=0.3> I am looking for...<wait=0.15> something.<wait=0.3> Information.<wait=0.3> Which I assume you have plenty of.<wait=0.3> Are you going to help me?<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "Something... or someone?" [pause]
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "\"Something\"...<wait=0.3> or \"someone\"?<wait=0.6> No wonder you looked familiar.<wait=0.3> Listen,<wait=0.15> Jäger,<wait=0.15> this island does not care about what banners you have carried before.<wait=0.3> It has its own laws.<wait=0.3> I want something in return.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "So you have seen him?!"
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "So you have seen him?!<wait=0.3> My brother?!<wait=0.3> Is he alive?!<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "Get a hold of yourself..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Get a hold of yourself,<wait=0.15> Jäger.<wait=0.3> It almost sounds like you care for him.<wait=0.3> Surely he deserves whatever fate befell him if he was sent here,<wait=0.15> right?<wait=0.3> After all,<wait=0.15> your ilk only sends criminals,<wait=0.15> traitors,<wait=0.15> and filthy Askblods to this island.<wait=0.3> Unless you are saying that the Jägers made a mistake?!<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "Whatever transgressions..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Whatever transgressions my order and I have committed,<wait=0.15> I will answer for them all when the time comes.<wait=0.3> Besides,<wait=0.15> you said that the island does not care about banners.<wait=0.3> Now where is my brother?<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "I said that the island didn't care..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I said that the island didn't care.<wait=0.3> I never said I did not,<wait=0.15> nor the other townsfolk.", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "I said that the island didn't care..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "As for your brother...<wait=0.3> he looked fine the last time I saw him.<wait=0.3> He was with the other refugees in Ingrid's town,<wait=0.15> the closest thing we have to a sanctuary on this island.<wait=0.3> Though of late,<wait=0.15> quite a few people have gone missing.<wait=0.3>", null, false, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "A Sanctuary... Will you take me there?"
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "A Sanctuary...<wait=0.3> Will you take me there,<wait=0.15> Ragnarsdotter?<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "The town isn't difficult to find..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "The town isn't difficult to find.<wait=0.3> Though as stated,<wait=0.15> I will need something in return to guarantee your safe passage.<wait=0.3> You see,<wait=0.15> there has been a food shortage in town for a while now...<wait=0.3> Well,<wait=0.15> I shan't bore you with the details.<wait=0.3> I need you to pick me a flower.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // ALVAR: "Empathy seems to be a scarce commodity..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Empathy seems to be a scarce commodity on this island.<wait=0.3> A flower.<wait=0.3> Oh,<wait=0.15> for some sort of enchantment I assume.<wait=0.3> Where might one find this flower?<wait=0.3> And what does it look like?<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // EDITH: "It is unlike any other flower..."
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "It is unlike any other flower you might have seen in Sedörnia.<wait=0.3> Ash and crimson in its colouring.<wait=0.3> The villagers believe them to be the crystallised tears of a dead god.<wait=0.3> Whatever the case,<wait=0.15> one grows in the old temple from the Age of Prosperity.<wait=0.3> Follow the trail.<wait=0.3>", null, true, 40));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        // Close dialogue box
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));
        yield return new WaitForSeconds(0.35f);
        g.ui_manager.skipDialogue = false;

        // Quest popup
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "Quest started!\n\n ", null, false, 40, true));
        while (!g.ui_manager.skipDialogue) yield return null;
        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));
        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.StartedQuest);
        yield return new WaitForSeconds(0.5f);

        g.ui_manager.QuestPopupAppear("- Find the flower");
        SetInteractible(true);
        g.player_stateManager.inputHandler.inputDisabled = false;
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
