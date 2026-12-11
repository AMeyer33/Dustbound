using UnityEngine;

public class PressureButton : MonoBehaviour
{
    public bool IsPressed { get; private set; }
    private int objectsOnButton = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Make sure your Player has the "Player" tag and your Box has the "Box" tag
        if (other.CompareTag("Player") || other.CompareTag("Box"))
        {
            objectsOnButton++;
            IsPressed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Box"))
        {
            objectsOnButton--;
            if (objectsOnButton <= 0)
            {
                objectsOnButton = 0;
                IsPressed = false;
            }
        }
    }
}