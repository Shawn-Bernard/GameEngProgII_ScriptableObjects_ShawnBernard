using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDisplay : MonoBehaviour
{
    public TextMeshProUGUI itemNameText;
    public Image itemIcon;
    public TextMeshProUGUI itemDescriptionText;


    public void DisplayItem(string name, Sprite icon, string description,int value)
    {
        itemNameText.text = name;
        itemIcon.sprite = icon;
        itemDescriptionText.text = description += value;
    }
}
