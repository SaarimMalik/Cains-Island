using System.IO;
using UnityEngine;
using System.Globalization;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SaveSlot
{
    public string saveData;
    public string questData;

    public QuestData[] quests;

    // Player data:
    public string p_scene;
    public Vector3 p_position;
    public int p_hp;

    //cam data
    public List<string> c_pans;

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
        
    }

    public void Save(int slot)
    {
        UpdateSaveData(slot);

        WriteSaveData(slot);
        WriteQuestData(slot);
    }

    public void Load(int slot)
    {
        LoadSaveData(slot);
        LoadQuestData(slot);
    }

    public void ClearSlot(int slot)
    {
        ResetSaveData(slot);
        ResetQuestData(slot);
    }

    public void LoadSaveData(int slot)
    {
        string path = Application.streamingAssetsPath + "/SaveData/SLOT" + (slot + 1) + "/save-data.txt";

        string data = File.ReadAllText(path);

        string[] dataStrings = data.Split('\n');

        string[] vars = new string[dataStrings.Length];
        for (int i = 0; i < vars.Length; i++)
            vars[i] = dataStrings[i].Split(':')[0];

        string[] values = new string[dataStrings.Length];
        for (int i = 0; i < values.Length; i++)
            values[i] = dataStrings[i].Split(':')[1];

        slots[slot].saveData = data;

        for (int i = 0; i < vars.Length; i++)
        {
            switch (vars[i])
            {
                case "scene":
                    {
                        slots[slot].p_scene = values[i];

                        break;
                    }
                case "position":
                    {
                        string[] posVars = values[i].Split(";");
                        Vector3 pos = new Vector3(float.Parse(posVars[0], CultureInfo.InvariantCulture), float.Parse(posVars[1], CultureInfo.InvariantCulture), float.Parse(posVars[2], CultureInfo.InvariantCulture));

                        slots[slot].p_position = pos;

                        break;
                    }
                case "hp":
                    {
                        slots[slot].p_hp = int.Parse(values[i], CultureInfo.InvariantCulture);

                        break;
                    }
            }
        }
    }

    public void UpdateSaveData(int slot)
    {
        slots[slot].p_scene = SceneManager.GetActiveScene().name;
        slots[slot].p_position = g.player.transform.position;
        slots[slot].p_hp = g.player_stateManager.currentHealth;
    }

    public void WriteSaveData(int slot)
    {
        string path = Application.streamingAssetsPath + "/SaveData/SLOT" + (slot + 1) + "/save-data.txt";

        string data = "";

        data += "scene:" + slots[slot].p_scene + "\n";
        data += "position:" + slots[slot].p_position.x.ToString(CultureInfo.InvariantCulture) + ";"
            + slots[slot].p_position.y.ToString(CultureInfo.InvariantCulture) + ";"
            + slots[slot].p_position.z.ToString(CultureInfo.InvariantCulture) + "\n";
        data += "hp:" + slots[slot].p_hp.ToString(CultureInfo.InvariantCulture);

        File.WriteAllText(path, data);
    }

    public void ResetSaveData(int slot)
    {
        string path = Application.streamingAssetsPath + "/SaveData/SLOT" + (slot + 1) + "/save-data.txt";

        string data = "";

        data += "scene:OnBoardingScene 1\n";
        data += "position:0;0;0\n";
        data += "hp:100";

        File.WriteAllText(path, data);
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
