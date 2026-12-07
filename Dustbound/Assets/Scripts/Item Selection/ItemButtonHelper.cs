using UnityEngine;

public class ItemButtonHelper : MonoBehaviour
{
    public void SelectItem(string itemName)
    {
        GameManager.Instance.ChooseItemAndLoadLevel(itemName);
    }
}