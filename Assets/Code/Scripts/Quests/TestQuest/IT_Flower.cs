using System.Collections;
using UnityEngine;

public class IT_Flower : InteractibleObject
{
    [SerializeField] private GameObject witchNpc;
    [SerializeField] private BoxCollider blocker;
    [SerializeField] private MagicCircle magicCircle;

    private void Start()
    {
        if (g.save_data.QuestProgress(QuestName.TestQuest) >= (int)Q_TestQuest.PickedFlower)
        {
            gameObject.SetActive(false);
        }

        magicCircle.SpawnCircle(false);
    }

    public override void OnInteract()
    {
        SetInteractible(false);

        if (g.save_data.QuestProgress(QuestName.TestQuest) < (int)Q_TestQuest.PickedFlower)
        {
            StartCoroutine(PickUp());
        }
    }

    private IEnumerator PickUp()
    {
        g.ui_manager.QuestPopupDisappear();

        GetComponent<MeshRenderer>().enabled = false;

        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("POPUP", "You got the Flower!\n ", null, SFX.TestSFX, false, 40, true));

        while (!g.ui_manager.skipDialogue)
            yield return null;

        g.ui_manager.skipDialogue = false;
        g.ui_manager.dialogueRoutine = StartCoroutine(g.ui_manager.DialogueBox("", "", null, SFX.TestSFX, false, 1, false, true));

        g.save_data.SetQuestEventsExperiencedValue(QuestName.TestQuest, (int)Q_TestQuest.PickedFlower);

        witchNpc.SetActive(false);

        g.ui_manager.QuestPopupAppear("- Enter the town and find Edith");

        g.player_stateManager.inputHandler.inputDisabled = false;

        magicCircle.DespawnCircle(true);
        blocker.enabled = false;
    }
}
