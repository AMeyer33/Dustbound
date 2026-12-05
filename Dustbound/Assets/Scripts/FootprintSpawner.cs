using UnityEngine;
using UnityEngine.InputSystem;

public class FootprintSpawner : MonoBehaviour
{
    [Header("Footprint Setup")]
    public GameObject footprintPrefab;
    public float stepDistance = 0.45f;
    public Vector2 footOffset = new Vector2(0f, -0.25f);

    private CowboyPlayerMovement playerMovement;
    private Vector3 lastFootPos;
    private bool alternateSide = false;

    void Start()
    {
        playerMovement = GetComponent<CowboyPlayerMovement>();
        lastFootPos = transform.position;
    }

    void Update()
    {
        if (footprintPrefab == null || Keyboard.current == null) return;

        bool isMoving =
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.dKey.isPressed ||
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.sKey.isPressed;

        bool onGround = playerMovement == null || (playerMovement.CurrentElevation == 0 && !playerMovement.IsJumping);

        if (!isMoving || !onGround)
        {
            lastFootPos = transform.position;
            return;
        }

        if (Vector3.Distance(transform.position, lastFootPos) >= stepDistance)
        {
            SpawnFootprint();
            lastFootPos = transform.position;
        }
    }

    void SpawnFootprint()
    {
        float sideOffset = alternateSide ? 0.08f : -0.08f;
        alternateSide = !alternateSide;

        Vector3 spawnPos = transform.position + new Vector3(footOffset.x + sideOffset, footOffset.y, 0f);
        Instantiate(footprintPrefab, spawnPos, Quaternion.identity);
    }
}