using UnityEngine;

public class NavigationUI : MonoBehaviour
{
    [SerializeField] private GameObject parentPanel;
    [SerializeField] private GameObject childPanel;

    private void Start()
    {
        ShowParentPanel();
    }

    public void ShowParentPanel()
    {
        parentPanel.SetActive(true);
        childPanel.SetActive(false);
    }

    public void ShowChildPanel()
    {
        parentPanel.SetActive(false);
        childPanel.SetActive(true);
    }
}
