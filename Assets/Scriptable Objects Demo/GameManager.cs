using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Ref. ItemDisplay")]
    [SerializeField] ItemDisplay itemDisplay;


    [Header("Item Data")]
    [SerializeField] private ItemData itemData;

    

    void Update()
    {
        itemDisplay.DisplayItem(itemData.itemName, itemData.itemSprite,itemData.itemDescription,itemData.effectValue);
    }
}