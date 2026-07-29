using TMPro;
using UnityEngine;

public class ParentApprovalCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text rewardText;

    private string questId;

    public void Setup(QuestData quest)
    {
        questId = quest.id;
        titleText.text = quest.title;
        descriptionText.text = string.IsNullOrWhiteSpace(quest.description)
            ? "Açıklama yok"
            : quest.description;
        rewardText.text = quest.xpReward + " XP • " + quest.coinReward + " jeton";
    }

    public void Approve()
    {
        LocalDataService.Instance.ApproveQuest(questId);
    }

    public void Reject()
    {
        LocalDataService.Instance.RejectQuest(questId);
    }
}
