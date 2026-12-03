using UnityEngine;

public class RoofBoxSorting : MonoBehaviour
{
    public Transform buildingTransform;
    public Transform playerTransform; // Drag MainCharacter here
    public float groundTriggerBuffer = 0.3f; // How far above the building's bottom edge the box lands

    private SpriteRenderer boxSprite;
    private SpriteRenderer buildingSprite;
    private SpriteRenderer playerSprite;
    private Collider2D[] boxColliders;
    private Collider2D[] buildingColliders;
    private Collider2D[] playerColliders;
    private bool isOnGround = false;

    private void Start()
    {
        boxSprite = GetComponent<SpriteRenderer>();
        buildingSprite = buildingTransform.GetComponent<SpriteRenderer>();
        if (playerTransform != null)
        {
            playerSprite = playerTransform.GetComponent<SpriteRenderer>();
        }

        boxColliders = GetComponents<Collider2D>();
        buildingColliders = buildingTransform.GetComponents<Collider2D>();
        playerColliders = (playerTransform != null) ? playerTransform.GetComponents<Collider2D>() : new Collider2D[0];

        SetIgnoreCollisions(true);
    }

    private void Update()
    {
        if (!isOnGround)
        {
            boxSprite.sortingOrder = buildingSprite.sortingOrder + 1;

            // Check if the box has been pulled completely outside the building's sprite bounds
            Vector3 boxPos = new Vector3(transform.position.x, transform.position.y, buildingSprite.bounds.center.z);
            if (!buildingSprite.bounds.Contains(boxPos))
            {
                LandOnGround();
                Debug.Log("Box landed on ground!");
            }
        }
        else if (playerSprite != null)
        {
            if (playerTransform.position.y > transform.position.y)
            {
                boxSprite.sortingOrder = playerSprite.sortingOrder + 1;
            }
            else
            {
                boxSprite.sortingOrder = playerSprite.sortingOrder - 1;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Safety fallback: if the box touches the button trigger early, force it onto the ground immediately
        if (!isOnGround && other.GetComponent<ButtonTrigger>() != null)
        {
            LandOnGround();
        }
    }

    private void LandOnGround()
    {
        isOnGround = true;
        SetIgnoreCollisions(false);
    }

    private void SetIgnoreCollisions(bool ignore)
    {
        foreach (Collider2D boxCol in boxColliders)
        {
            foreach (Collider2D bCol in buildingColliders)
            {
                Physics2D.IgnoreCollision(boxCol, bCol, ignore);
            }

            foreach (Collider2D pCol in playerColliders)
            {
                Physics2D.IgnoreCollision(boxCol, pCol, ignore);
            }
        }
    }
}