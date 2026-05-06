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

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "You must be seeking your death,<wait=0.15> Jäger.<wait=0.3> But I can assure you,<wait=0.15> I know few ends more indignant and painful than what awaits you on this island.", null, true, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "I can,<wait=0.15> in fact,<wait=0.15> think of a few spells that could be considered a mercy.<wait=0.3> Would that not be a fitting end for a Jäger?", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "Butchered by a witch,<wait=0.15> on the island where you sent so many?", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "It would certainly be ironic.<wait=0.3> Unfortunately,<wait=0.15> I don’t plan on dying.<wait=0.3> Not yet.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "What a shame.<wait=0.3> Judging by the size of you,<wait=0.15> it would have been a feast,<wait=0.15> Jäger.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I assumed my attire wouldn’t go unnoticed here.<wait=0.3> Is it the colour?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("WITCH", "No.<wait=0.3> It’s the smell—<wait=0.15>you stink of gunpowder.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I see,<wait=0.15> what was that about a feast...", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "...", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "That insignia—<wait=0.15>you’re a Child of Ragnar?!<wait=0.3> How...<wait=0.3> Wait—<wait=0.15>you have to be Edith Ragnarsdotter!", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "In the flesh,<wait=0.15> young Jäger.<wait=0.3> Not even a member of one of the great magical houses is safe from the wrath of the Crown and its hunting dogs.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Now that you know my name,<wait=0.15> what might yours be?", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "And if you have come here not to die,<wait=0.15> what could have spurred you to make such a foolish decision?", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "My name is Alvar.<wait=0.3> And I came here willingly.<wait=0.3> It was my choice.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I am looking for...<wait=0.15>something.<wait=0.3> Information.<wait=0.3> Which I assume you have plenty of.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Well,<wait=0.15> at least we share that madness.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Listen to me,<wait=0.15> Alvar.<wait=0.3> You must never go inside the walls of the old city.<wait=0.3> Even for a skilled Jäger,<wait=0.15> it spells certain death.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "This island is like nothing you have ever seen before.<wait=0.3> It is as if it is alive and in a state of decomposition at the same time.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "The cause,<wait=0.15> it seems,<wait=0.15> is beyond human comprehension.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Well,<wait=0.15> I wasn’t expecting a tropical paradise.<wait=0.3> Are you going to help me find what I'm looking for or not?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "\"What\"...<wait=0.3> or \"who\"?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "...", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "No wonder you looked familiar.<wait=0.3> Listen,<wait=0.15> Jäger.<wait=0.3> This island does not care about what banners you have carried before.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "It has its own laws.<wait=0.3> I want something in return.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "So you have seen him?!<wait=0.3> My brother?!<wait=0.3> Is he alive?!", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Get a hold of yourself,<wait=0.15> Jäger.<wait=0.3> It almost sounds like you care for him.<wait=0.3> Surely he deserves whatever fate befell him if he was sent here.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "After all,<wait=0.15> your ilk only sends criminals,<wait=0.15> traitors,<wait=0.15> and filthy Askblods to this island.<wait=0.3> Unless you are saying that the Jägers made a mistake?", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Whatever transgressions my order and I have committed,<wait=0.15> I will happily answer for them all when the time comes.<wait=0.3> But this is not about us Jägers—<wait=0.15>it is about my brother.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "So, for the love of Eve,<wait=0.15> tell me if he is still alive!<wait=0.3> Besides,<wait=0.15> you said that the island does not care about banners.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I said that the island does not care,<wait=0.15> but not that I share that sentiment.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "As for your brother...<wait=0.15> he looked fine the last time I saw him in town,<wait=0.15> though that was weeks ago now.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "A lot of people have gone missing of late.<wait=0.3> I never knew his name,<wait=0.15> but I would assume he is one of them.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "So I suppose the answer to your question is:<wait=0.3> I don’t know if he is alive.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I see...<wait=0.3> There is a town?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Ingrid’s Town,<wait=0.15> it is called.<wait=0.3> More survivors than you would have thought.<wait=0.3> And I assure you that they will care about your banner too,<wait=0.15> Jäger.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Though if you help me with that favour I mentioned,<wait=0.15> I might put in a good word for you.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "It might stop them from slitting your throat while you sleep...", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Sure,<wait=0.15> I could help you.<wait=0.3> But only if you also assist me in finding my brother.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I don’t see why not.<wait=0.3> He seemed like a decent lad.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Good.<wait=0.3> What do you want of me,<wait=0.15> Ragnarsdotter?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Well, you see,<wait=0.15> Ingrid’s Town is going through some hard times at the moment.<wait=0.3> There has been a food shortage for a while now,<wait=0.15> and you know—<wait=0.15>desperate times and all of that.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "I shan’t bore you with the details,<wait=0.15> but I need you to pick me some flowers.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "Flowers...?<wait=0.3> Do you take me for a fool?<wait=0.3> Some flowers are going to feed an entire village?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "They are obviously for a spell,<wait=0.15> not food.<wait=0.3> Just listen—<wait=0.15>and try not to think too hard.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "There is a crimson-coloured flower that grows on this island.<wait=0.3> It is unlike any other flower you might have seen in Sedörnia.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "The villagers believe them to be the crystallised tears of a dead god.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Whatever the case,<wait=0.15> one grows in the old temple from the Age of Prosperity.<wait=0.3> I want you to bring it to me.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("ALVAR", "I suppose you don’t leave me much of a choice...<wait=0.3> What awaits me in those ruins?", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "You are a Jäger,<wait=0.15> are you not?<wait=0.3> I am sure you will manage—<wait=0.15>eventually.", null, true, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "Meet me in the village when the flower is in your possession.<wait=0.3> Just follow the path to the other side of the river and you will see it.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("EDITH", "There,<wait=0.15> I will give you something to aid in the search for your brother.", null, false, 40));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, false, 1, false, true));

        yield return new WaitForSeconds(0.35f);

        g.ui_manager.skipDialogue = false;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "Quest started!\n\n ", null, false, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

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
