using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    public Sprite hatSprite;
    public Sprite lassoSprite;
    public Sprite beltbuckleSprite;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        switch (GameManager.Instance.selectedItem)
        {
            case "Hat":
                spriteRenderer.sprite = hatSprite;
                break;

            case "Lasso":
                spriteRenderer.sprite = lassoSprite;
                break;

            case "Belt buckle":
                spriteRenderer.sprite = beltbuckleSprite;
                break;
        }
    }
}
