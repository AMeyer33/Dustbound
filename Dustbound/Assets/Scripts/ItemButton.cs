using UnityEngine;

public class ItemButton : MonoBehaviour
{
    public string itemName;

    public void ChooseItem()
    {
        GameManager.Instance.SelectItem(itemName);
    }
}
