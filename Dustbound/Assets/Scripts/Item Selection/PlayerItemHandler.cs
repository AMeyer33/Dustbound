/*using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemHandler : MonoBehaviour
{
    [Header("Sliced Sprite Sheet Frames")]
    public Sprite[] hatSprites;
    public Sprite[] lassoSprites;
    public Sprite[] beltBuckleSprites;

    [Header("Item Scripts")]
    public MonoBehaviour hatScript;
    public MonoBehaviour lassoScript;
    public LineRenderer lassoLineRenderer;
    public MonoBehaviour beltBuckleScript;

    private SpriteRenderer spriteRenderer;
    private string equippedItem;
    private Sprite[] activeSheetSprites;
    private bool isPowerEquipped = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Lock all item scripts and visuals when the level loads
        if (hatScript != null) hatScript.enabled = false;
        if (lassoScript != null) lassoScript.enabled = false;
        if (lassoLineRenderer != null) lassoLineRenderer.enabled = false;
        if (beltBuckleScript != null) beltBuckleScript.enabled = false;

        if (GameManager.Instance != null)
        {
            equippedItem = GameManager.Instance.selectedItem;
        }
        else
        {
            equippedItem = "None";
        }

        SelectActiveSprites();
    }

    void SelectActiveSprites()
    {
        switch (equippedItem)
        {
            case "Hat":
                activeSheetSprites = hatSprites;
                break;
            case "Lasso":
                activeSheetSprites = lassoSprites;
                break;
            case "Belt Buckle":
                activeSheetSprites = beltBuckleSprites;
                break;
            default:
                activeSheetSprites = null;
                break;
        }
    }

    void LateUpdate()
    {
        if (activeSheetSprites == null || activeSheetSprites.Length == 0 || spriteRenderer.sprite == null)
            return;

        string currentName = spriteRenderer.sprite.name;
        int digitStart = currentName.Length;
        while (digitStart > 0 && char.IsDigit(currentName[digitStart - 1]))
        {
            digitStart--;
        }

        if (digitStart < currentName.Length && int.TryParse(currentName.Substring(digitStart), out int frameIndex))
        {
            if (frameIndex >= 0 && frameIndex < activeSheetSprites.Length)
            {
                spriteRenderer.sprite = activeSheetSprites[frameIndex];
            }
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleChosenItemScript();
        }
    }

    void ToggleChosenItemScript()
    {
        isPowerEquipped = !isPowerEquipped;

        switch (equippedItem)
        {
            case "Hat":
                if (hatScript != null) hatScript.enabled = isPowerEquipped;
                break;
            case "Lasso":
                if (lassoScript != null) lassoScript.enabled = isPowerEquipped;
                if (lassoLineRenderer != null) lassoLineRenderer.enabled = isPowerEquipped;
                break;
            case "Belt Buckle":
                if (beltBuckleScript != null) beltBuckleScript.enabled = isPowerEquipped;
                break;
        }
    }
}
*/
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemHandler : MonoBehaviour
{
    [Header("Sliced Sprite Sheet Frames")]
    public Sprite[] hatSprites;
    public Sprite[] lassoSprites;
    public Sprite[] beltBuckleSprites;

    [Header("Item Scripts")]
    public MonoBehaviour hatScript;
    public MonoBehaviour lassoScript;
    public LineRenderer lassoLineRenderer;
    public MonoBehaviour beltBuckleScript;

    private SpriteRenderer spriteRenderer;
    private string equippedItem;
    private Sprite[] activeSheetSprites;
    private bool isPowerEquipped;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (hatScript != null) hatScript.enabled = false;
        if (lassoScript != null) lassoScript.enabled = false;
        if (lassoLineRenderer != null) lassoLineRenderer.enabled = false;
        if (beltBuckleScript != null) beltBuckleScript.enabled = false;

        equippedItem = GameManager.Instance != null
            ? GameManager.Instance.selectedItem.Trim()
            : "None";

        SelectActiveSprites();
    }

    void SelectActiveSprites()
    {
        switch (equippedItem)
        {
            case "Hat":
                activeSheetSprites = hatSprites;
                break;
            case "Lasso":
                activeSheetSprites = lassoSprites;
                break;
            case "Belt Buckle":
                activeSheetSprites = beltBuckleSprites;
                break;
            default:
                activeSheetSprites = null;
                break;
        }
    }

    void LateUpdate()
    {
        if (activeSheetSprites == null || activeSheetSprites.Length == 0 || spriteRenderer.sprite == null)
            return;

        string currentName = spriteRenderer.sprite.name;
        int digitStart = currentName.Length;
        while (digitStart > 0 && char.IsDigit(currentName[digitStart - 1]))
        {
            digitStart--;
        }

        if (digitStart < currentName.Length && int.TryParse(currentName.Substring(digitStart), out int frameIndex))
        {
            if (frameIndex >= 0 && frameIndex < activeSheetSprites.Length)
            {
                spriteRenderer.sprite = activeSheetSprites[frameIndex];
            }
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleChosenItemScript();
        }
    }

    void ToggleChosenItemScript()
    {
        isPowerEquipped = !isPowerEquipped;

        switch (equippedItem)
        {
            case "Hat":
                if (hatScript != null) hatScript.enabled = isPowerEquipped;
                break;
            case "Lasso":
                if (lassoScript != null) lassoScript.enabled = isPowerEquipped;
                if (lassoLineRenderer != null) lassoLineRenderer.enabled = isPowerEquipped;
                break;
            case "Belt Buckle":
                if (beltBuckleScript != null) beltBuckleScript.enabled = isPowerEquipped;
                break;
        }

        Debug.Log($"Item={equippedItem} | Equipped={isPowerEquipped}");
    }
}
