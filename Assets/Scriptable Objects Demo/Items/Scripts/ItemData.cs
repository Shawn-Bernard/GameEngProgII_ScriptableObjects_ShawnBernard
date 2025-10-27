using UnityEngine;

[CreateAssetMenu(fileName = "Item Data",menuName = "Scriptable Objects/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;

    [TextArea] public string itemDescription;

    public Sprite itemSprite;

    public int effectValue;
}
