using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChildPanelUI : MonoBehaviour
{
    [Header("Oyuncu bilgileri")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text coinText;

    [Header("Görev listesi")]
    [SerializeField] private Transform questContent;
    [SerializeField] private ChildQuestCardUI questCardPrefab;
    [SerializeField] private TMP_Text emptyQuestText;

    [Header("Temizleme sistemi")]
    [SerializeField] private Button clearCompletedButton;
    [SerializeField] private TMP_Text clearMessageText;

    private void Start()
    {
        if (LocalDataService.Instance == null)
        {
            Debug.LogError(
                "LocalDataService bulunamadı. Systems nesnesini kontrol et.");

            return;
        }

        LocalDataService.Instance.DataChanged += Refresh;

        Refresh();
    }

    private void OnEnable()
    {
        if (LocalDataService.Instance != null)
        {
            Refresh();
        }
    }

    private void OnDestroy()
    {
        if (LocalDataService.Instance != null)
        {
            LocalDataService.Instance.DataChanged -= Refresh;
        }
    }

    public void ClearCompletedQuests()
    {
        if (LocalDataService.Instance == null)
        {
            return;
        }

        int removedCount =
            LocalDataService.Instance.ClearCompletedQuests();

        if (removedCount == 0)
        {
            ShowClearMessage(
                "Temizlenecek tamamlanmış görev yok.");
        }
        else
        {
            ShowClearMessage(
                removedCount + " tamamlanmış görev temizlendi.");
        }
    }

    private void Refresh()
    {
        if (LocalDataService.Instance == null)
        {
            return;
        }

        AppSaveData data = LocalDataService.Instance.Data;

        if (data == null)
        {
            return;
        }

        levelText.text = "Seviye " + data.level;
        xpText.text = "XP: " + data.totalXp;
        coinText.text = "Jeton: " + data.coins;

        ClearCards();

        int visibleQuestCount = 0;
        bool hasCompletedQuest = false;

        foreach (QuestData quest in data.quests)
        {
            if (quest == null)
            {
                continue;
            }

            visibleQuestCount++;

            if (quest.status == QuestStatus.Approved)
            {
                hasCompletedQuest = true;
            }

            ChildQuestCardUI card = Instantiate(
                questCardPrefab,
                questContent);

            card.Setup(quest);
        }

        if (emptyQuestText != null)
        {
            emptyQuestText.gameObject.SetActive(
                visibleQuestCount == 0);
        }

        if (clearCompletedButton != null)
        {
            clearCompletedButton.interactable =
                hasCompletedQuest;
        }
    }

    private void ClearCards()
    {
        if (questContent == null)
        {
            return;
        }

        for (int i = questContent.childCount - 1; i >= 0; i--)
        {
            Destroy(
                questContent.GetChild(i).gameObject);
        }
    }

    private void ShowClearMessage(string message)
    {
        Debug.Log(message);

        if (clearMessageText != null)
        {
            clearMessageText.text = message;
        }
    }
}