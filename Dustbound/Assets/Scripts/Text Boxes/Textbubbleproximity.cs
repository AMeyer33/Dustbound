using UnityEngine;

public class NPCSpeechBubble : MonoBehaviour
{
    [Header("Assign the World Space Canvas child here")]
    public GameObject speechBubbleCanvas;

    private void Start()
    {
        // Start with the bubble hidden
        if (speechBubbleCanvas != null)
        {
            speechBubbleCanvas.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Show the bubble when the player enters the trigger radius
        if (other.GetComponent<CowboyPlayerMovement>() != null)
        {
            speechBubbleCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Hide the bubble when the player walks away
        if (other.GetComponent<CowboyPlayerMovement>() != null)
        {
            speechBubbleCanvas.SetActive(false);
        }
    }
}