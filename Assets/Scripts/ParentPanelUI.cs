using TMPro;
using UnityEngine;

public class ParentPanelUI : MonoBehaviour
{
    [Header("Görev oluşturma")]
    [SerializeField] private TMP_InputField titleInput;
    [SerializeField] private TMP_InputField descriptionInput;
    [SerializeField] private TMP_InputField xpInput;
    [SerializeField] private TMP_InputField coinInput;
    [SerializeField] private TMP_Text messageText;

    [Header("Onay bekleyen görevler")]
    [SerializeField] private Transform approvalContent;
    [SerializeField] private ParentApprovalCardUI approvalCardPrefab;
    [SerializeField] private TMP_Text emptyApprovalText;

    private void Start()
    {
        LocalDataService.Instance.DataChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (LocalDataService.Instance != null)
        {
            LocalDataService.Instance.DataChanged -= Refresh;
        }
    }

    public void AddQuest()
    {
        int xpReward;
        int coinReward;

        if (!int.TryParse(xpInput.text, out xpReward))
        {
            ShowMessage("XP alanına bir sayı yaz.");
            return;
        }

        if (!int.TryParse(coinInput.text, out coinReward))
        {
            ShowMessage("Jeton alanına bir sayı yaz.");
            return;
        }

        string error;
        QuestData createdQuest = LocalDataService.Instance.AddQuest(
            titleInput.text,
            descriptionInput.text,
            xpReward,
            coinReward,
            out error);

        if (createdQuest == null)
        {
            ShowMessage(error);
            return;
        }

        ShowMessage(
            "Görev eklendi: " +
            createdQuest.xpReward +
            " XP, " +
            createdQuest.coinReward +
            " jeton.");

        titleInput.text = string.Empty;
        descriptionInput.text = string.Empty;
        xpInput.text = "10";
        coinInput.text = "5";
    }

    public void ResetAllData()
    {
        LocalDataService.Instance.ResetAllData();
        ShowMessage("Tüm yerel prototip verileri silindi.");
    }

    private void Refresh()
    {
        ClearCards();

        int waitingCount = 0;

        foreach (QuestData quest in LocalDataService.Instance.Data.quests)
        {
            if (quest.status != QuestStatus.WaitingForApproval)
            {
                continue;
            }

            waitingCount++;

            ParentApprovalCardUI card = Instantiate(
                approvalCardPrefab,
                approvalContent);

            card.Setup(quest);
        }

        emptyApprovalText.gameObject.SetActive(waitingCount == 0);
    }

    private void ClearCards()
    {
        for (int i = approvalContent.childCount - 1; i >= 0; i--)
        {
            Destroy(approvalContent.GetChild(i).gameObject);
        }
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
        {
            messageText.text = message;
        }
    }
}
