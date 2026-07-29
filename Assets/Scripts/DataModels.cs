using System;
using System.Collections.Generic;

public enum QuestStatus
{
    Available,
    WaitingForApproval,
    Approved,
    Rejected
}

[Serializable]
public class QuestData
{
    public string id;
    public string title;
    public string description;
    public int xpReward;
    public int coinReward;
    public QuestStatus status;
    public long createdUtcTicks;
}

[Serializable]
public class AppSaveData
{
    public List<QuestData> quests = new List<QuestData>();
    public int totalXp;
    public int coins;
    public int level = 1;
}
