using System.IO;
using UnityEngine;
using System.Globalization;

public class SaveSlot
{
    public string questData;

    public QuestData[] quests;
}

public class QuestData
{
    public QuestName questName;

    public int eventsExperienced;
    public bool completed = false;
}

public enum QuestName
{
    TestQuest,
    ENUM_MAX_VALUE
}

// Individual quest enums:
public enum Q_TestQuest
{
    NotStartedQuest,
    StartedQuest,
    PickedFlower,
    CompletedQuest
}

public class SaveData : MonoBehaviour
{
    Global g;

    public SaveSlot slot1 = new SaveSlot();
    public SaveSlot slot2 = new SaveSlot();
    public SaveSlot slot3 = new SaveSlot();
    private SaveSlot[] slots;

    public int activeSlot = 0;

    void Awake()
    {
        g = Global.Instance;

        slots = new SaveSlot[3];
        slots[0] = slot1;
        slots[1] = slot2;
        slots[2] = slot3;

        LoadQuestData(activeSlot);
    }

    private void OnApplicationQuit()
    {
        //WriteQuestData(activeSlot);
        ResetQuestData(activeSlot);
    }

    public void LoadQuestData(int slot)
    {
        string path = Application.streamingAssetsPath + "/SaveData/SLOT" + (slot + 1) + "/quest-data.txt";

        string data = File.ReadAllText(path);

        string[] questStrings = data.Split('\n');

        slots[slot].questData = data;
        slots[slot].quests = new QuestData[questStrings.Length];

        for (int i = 0; i < questStrings.Length; i++)
        {
            slots[slot].quests[i] = new QuestData();
            string[] questInfo = questStrings[i].Split(':');

            slots[slot].quests[i].questName = g.GetEnumFromString<QuestName>(questInfo[0]);
            slots[slot].quests[i].eventsExperienced = int.Parse(questInfo[1], CultureInfo.InvariantCulture);
            slots[slot].quests[i].completed = questInfo[2] == "true";
        }
    }

    public void WriteQuestData(int slot)
    {
        string path = Application.streamingAssetsPath + "/SaveData/SLOT" + (slot + 1) + "/quest-data.txt";

        string data = "";

        for (int i = 0; i < (int)QuestName.ENUM_MAX_VALUE; i++)
        {
            if (i > 0)
                data += "\n";

            data += slots[slot].quests[i].questName.ToString() + ":";
            data += slots[slot].quests[i].eventsExperienced.ToString(CultureInfo.InvariantCulture) + ":";
            if (slots[slot].quests[i].completed)
                data += "true";
            else
                data += "false";
        }

        File.WriteAllText(path, data);
    }

    public void ResetQuestData(int slot)
    {
        string path = Application.streamingAssetsPath + "/SaveData/SLOT" + (slot + 1) + "/quest-data.txt";

        string data = "";

        for (int i = 0; i < (int)QuestName.ENUM_MAX_VALUE; i++)
        {
            if (i > 0)
                data += "\n";

            data += g.GetEnumFromIndex<QuestName>(i).ToString() + ":";
            data += 0 + ":";
            data += "false";
        }

        File.WriteAllText(path, data);

        LoadQuestData(slot);
    }

    public void AdvanceQuest(QuestName quest)
    {
        slots[activeSlot].quests[(int)quest].eventsExperienced++;
    }

    public void SetQuestEventsExperiencedValue(QuestName quest, int value)
    {
        slots[activeSlot].quests[(int)quest].eventsExperienced = value;
    }

    public void CompleteQuest(QuestName quest)
    {
        slots[activeSlot].quests[(int)quest].completed = true;
    }

    public int QuestProgress(QuestName quest)
    {
        return slots[activeSlot].quests[(int)quest].eventsExperienced;
    }

    public bool IsQuestCompleted(QuestName quest)
    {
        return slots[activeSlot].quests[(int)quest].completed;
    }

    public void ResetQuest(QuestName quest)
    {
        slots[activeSlot].quests[(int)quest].eventsExperienced = 0;
        slots[activeSlot].quests[(int)quest].completed = false;
    }
}
