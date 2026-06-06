using UnityEngine;
using UnityEngine.EventSystems;

public class FoodItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string foodName;
    [TextArea(3, 6)]
    [SerializeField] private string description;

    public void Configure(string newFoodName, string newDescription)
    {
        foodName = newFoodName;
        description = newDescription;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ShowInfo();
    }

    private void OnMouseDown()
    {
        ShowInfo();
    }

    private void ShowInfo()
    {
        FoodInfoPanel.Show(foodName, description);
    }
}
