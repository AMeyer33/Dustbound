using UnityEngine;

public class RockOverlap : MonoBehaviour
{
    public Transform player;
    public SpriteRenderer buttonSprite; // Drag the button on this rock here

    private SpriteRenderer rockSprite;
    private SpriteRenderer playerSprite;
    private int playerLayer;
    private int rockLayer;

    private void Start()
    {
        rockSprite = GetComponent<SpriteRenderer>();
        playerSprite = player.GetComponent<SpriteRenderer>();
        playerLayer = player.gameObject.layer;
        rockLayer = gameObject.layer;
    }

    private void Update()
    {
        bool isJumpingOverRock = Physics2D.GetIgnoreLayerCollision(playerLayer, rockLayer);

        if (player.position.y > transform.position.y && !isJumpingOverRock)
        {
            // Player is behind the rock:
            // Rock is 1 step above player, Button is 1 step above rock
            rockSprite.sortingOrder = playerSprite.sortingOrder + 1;
        }
        else
        {
            // Player is in front of or on top of the rock:
            // Rock is 2 steps below player, leaving 1 empty layer in between for the button
            rockSprite.sortingOrder = playerSprite.sortingOrder - 2;
        }

        // Always keep the button 1 step above the rock
        if (buttonSprite != null)
        {
            buttonSprite.sortingOrder = rockSprite.sortingOrder + 1;
        }
    }
}