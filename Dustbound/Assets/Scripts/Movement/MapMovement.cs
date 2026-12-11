using UnityEngine;
using UnityEngine.InputSystem;

public class MapMovement : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] levelNodes;
    public Animator playerAnimator;

    [Header("Movement")]
    public float moveSpeed = 4f;

    private int currentLevel = 0;
    private bool isMoving = false;

    void Start()
    {
        player.position = levelNodes[currentLevel].position;
        playerAnimator.SetBool("IsMoving", false);
    }

    void Update()
    {
        if (isMoving)
        {
            MovePlayer();
            return;
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            player.localRotation = Quaternion.Euler(0f, 0f, 0f);
            MoveToLevel(currentLevel + 1);
        }

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            player.localRotation = Quaternion.Euler(0f, 180f, 0f);
            MoveToLevel(currentLevel - 1);
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SelectLevel();
        }
    }

    void MoveToLevel(int level)
    {
        if (level < 0 || level >= levelNodes.Length)
            return;

        currentLevel = level;
        isMoving = true;
        playerAnimator.SetBool("IsMoving", true);
    }

    void MovePlayer()
    {
        Vector3 targetPosition = levelNodes[currentLevel].position;

        player.position = Vector3.MoveTowards(
            player.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(player.position, targetPosition) < 0.01f)
        {
            player.position = targetPosition;
            isMoving = false;
            playerAnimator.SetBool("IsMoving", false);
        }
    }

    void SelectLevel()
    {
        Debug.Log("Selected Level " + (currentLevel + 1));
    }
}
