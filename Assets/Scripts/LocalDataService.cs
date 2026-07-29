using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalDataService : MonoBehaviour
{
    public static LocalDataService Instance { get; private set; }

    private const string SaveKey = "competitive_chores_mvp1";

    public AppSaveData Data { get; private set; }

    public event Action DataChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load();
    }

    public QuestData AddQuest(
        string title,
        string description,
        int xpReward,
        int coinReward,
        out string error)
    {
        error = string.Empty;

        title = title == null ? string.Empty : title.Trim();
        description = description == null ? string.Empty : description.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            error = "Görev adı boş bırakılamaz.";
            return null;
        }

        if (title.Length > 60)
        {
            error = "Görev adı en fazla 60 karakter olabilir.";
            return null;
        }

        xpReward = Mathf.Clamp(xpReward, 5, 50);
        coinReward = Mathf.Clamp(coinReward, 1, 50);

        QuestData quest = new QuestData
        {
            id = Guid.NewGuid().ToString(),
            title = title,
            description = description,
            xpReward = xpReward,
            coinReward = coinReward,
            status = QuestStatus.Available,
            createdUtcTicks = DateTime.UtcNow.Ticks
        };

        Data.quests.Add(quest);

        SaveAndNotify();

        return quest;
    }

    public bool SubmitQuest(string questId)
    {
        QuestData quest = FindQuest(questId);

        if (quest == null)
        {
            return false;
        }

        if (quest.status != QuestStatus.Available &&
            quest.status != QuestStatus.Rejected)
        {
            return false;
        }

        quest.status = QuestStatus.WaitingForApproval;

        SaveAndNotify();

        return true;
    }

    public bool ApproveQuest(string questId)
    {
        QuestData quest = FindQuest(questId);

        if (quest == null)
        {
            return false;
        }

        if (quest.status != QuestStatus.WaitingForApproval)
        {
            return false;
        }

        quest.status = QuestStatus.Approved;

        Data.totalXp += quest.xpReward;
        Data.coins += quest.coinReward;
        Data.level = 1 + Data.totalXp / 100;

        SaveAndNotify();

        return true;
    }

    public bool RejectQuest(string questId)
    {
        QuestData quest = FindQuest(questId);

        if (quest == null)
        {
            return false;
        }

        if (quest.status != QuestStatus.WaitingForApproval)
        {
            return false;
        }

        quest.status = QuestStatus.Rejected;

        SaveAndNotify();

        return true;
    }

    public int ClearCompletedQuests()
    {
        int removedCount = Data.quests.RemoveAll(
            quest => quest.status == QuestStatus.Approved);

        if (removedCount > 0)
        {
            SaveAndNotify();
        }

        return removedCount;
    }

    public void ResetAllData()
    {
        Data = CreateNewSave();

        SaveAndNotify();
    }

    private QuestData FindQuest(string questId)
    {
        return Data.quests.Find(
            quest => quest.id == questId);
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            Data = CreateNewSave();
            Save();
            return;
        }

        string json = PlayerPrefs.GetString(SaveKey);

        Data = JsonUtility.FromJson<AppSaveData>(json);

        if (Data == null)
        {
            Data = CreateNewSave();
        }

        if (Data.quests == null)
        {
            Data.quests = new List<QuestData>();
        }

        if (Data.level < 1)
        {
            Data.level = 1;
        }
    }

    private AppSaveData CreateNewSave()
    {
        return new AppSaveData
        {
            quests = new List<QuestData>(),
            totalXp = 0,
            coins = 0,
            level = 1
        };
    }

    private void SaveAndNotify()
    {
        Save();
        DataChanged?.Invoke();
    }

    private void Save()
    {
        string json = JsonUtility.ToJson(Data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }
}