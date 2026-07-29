using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChildQuestCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_Text submitButtonText;

    private string questId;

    public void Setup(QuestData quest)
    {
        questId = quest.id;

        titleText.text = quest.title;
        descriptionText.text = string.IsNullOrWhiteSpace(quest.description)
            ? "Açıklama yok"
            : quest.description;
        rewardText.text = quest.xpReward + " XP • " + quest.coinReward + " jeton";

        switch (quest.status)
        {
            case QuestStatus.Available:
                statusText.text = "Yapılabilir";
                submitButton.interactable = true;
                submitButtonText.text = "Tamamladım";
                break;

            case QuestStatus.WaitingForApproval:
                statusText.text = "Ebeveyn onayı bekleniyor";
                submitButton.interactable = false;
                submitButtonText.text = "Bekliyor";
                break;

            case QuestStatus.Approved:
                statusText.text = "Onaylandı";
                submitButton.interactable = false;
                submitButtonText.text = "Tamamlandı";
                break;

            case QuestStatus.Rejected:
                statusText.text = "Reddedildi, tekrar gönderilebilir";
                submitButton.interactable = true;
                submitButtonText.text = "Tekrar Gönder";
                break;
        }
    }

    public void Submit()
    {
        LocalDataService.Instance.SubmitQuest(questId);
    }
}
