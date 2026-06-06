using UnityEngine;
using UnityEngine.UI;

public class FoodInfoPanel : MonoBehaviour
{
    private static FoodInfoPanel instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Button closeButton;

    public void Configure(GameObject panelObject, Text title, Text description, Button close)
    {
        panel = panelObject;
        titleText = title;
        descriptionText = description;
        closeButton = close;
    }

    private void Awake()
    {
        instance = this;

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }

        Hide();
    }

    public static void Show(string title, string description)
    {
        if (instance == null)
        {
            Debug.LogWarning("FoodInfoPanel belum ada di scene.");
            return;
        }

        instance.ShowPanel(title, description);
    }

    private void ShowPanel(string title, string description)
    {
        if (titleText != null)
        {
            titleText.text = title;
        }

        if (descriptionText != null)
        {
            descriptionText.text = description;
        }

        if (panel != null)
        {
            panel.SetActive(true);
        }
    }

    public void Hide()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }
}
