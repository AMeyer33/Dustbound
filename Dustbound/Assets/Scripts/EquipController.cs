using UnityEngine;
using UnityEngine.InputSystem;

public class EquipController : MonoBehaviour
{
    private HatFly hatFly;
    private LassoController lasso;
    private bool isEquipped = false;

    void Start()
    {
        hatFly = GetComponent<HatFly>();
        lasso = GetComponent<LassoController>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleItem();
        }
    }

    void ToggleItem()
    {
        if (GameManager.Instance == null)
            return;

        string selectedItem = GameManager.Instance.selectedItem;

        switch (selectedItem)
        {
            case "Hat":

                isEquipped = !isEquipped;

                if (isEquipped)
                    hatFly.EquipHat();
                else
                    hatFly.UnequipHat();
                break;
            /*case "Lasso":

                isEquipped = !isEquipped;

                if (isEquipped)
                    lasso.EquipLasso();
                else
                    lasso.UnequipLasso();
                break;
            */
        }
    }
}