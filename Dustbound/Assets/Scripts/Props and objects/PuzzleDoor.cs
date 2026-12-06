using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleDoor : MonoBehaviour
{
    [Header("Buttons")]
    public PressureButton button1;
    public PressureButton button2;

    [Header("Door Visuals & Colliders")]
    public Sprite closedDoorSprite;
    public Sprite openDoorSprite;
    public Collider2D solidWallCollider;

    [Header("Door Timing")]
    public float closeDelay = 4f; // 4-second grace period

    [Header("Scene Transition")]
    public string nextSceneName;

    private SpriteRenderer spriteRenderer;
    private bool isOpen = false;
    private Coroutine closeCoroutine;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = closedDoorSprite;
    }

    private void Update()
    {
        bool bothPressed = button1.IsPressed && button2.IsPressed;

        if (bothPressed)
        {
            // If the door was counting down to close, cancel the countdown
            if (closeCoroutine != null)
            {
                StopCoroutine(closeCoroutine);
                closeCoroutine = null;
            }

            if (!isOpen)
            {
                OpenDoor();
            }
        }
        else if (isOpen && closeCoroutine == null)
        {
            // Start the 4-second countdown instead of closing immediately
            closeCoroutine = StartCoroutine(CloseAfterDelay());
        }
    }

    private IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSeconds(closeDelay);
        CloseDoor();
        closeCoroutine = null;
    }

    private void OpenDoor()
    {
        isOpen = true;
        spriteRenderer.sprite = openDoorSprite;
        if (solidWallCollider != null) solidWallCollider.enabled = false;
    }

    private void CloseDoor()
    {
        isOpen = false;
        spriteRenderer.sprite = closedDoorSprite;
        if (solidWallCollider != null) solidWallCollider.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpen && other.CompareTag("Player"))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}