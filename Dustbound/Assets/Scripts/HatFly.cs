/*using UnityEngine;
using UnityEngine.InputSystem;

public class HatFly : MonoBehaviour
{
    public float flightSpeed = 6f;

    private Rigidbody2D rb;
    private bool isFlying = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Press E to toggle flight
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            isFlying = !isFlying;

            if (isFlying)
            {
                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
            }
            else
            {
                rb.gravityScale = 1f;
            }
        }
    }

    void FixedUpdate()
    {
        if (isFlying)
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed ||
                    Keyboard.current.leftArrowKey.isPressed)
                    horizontal = -1f;

                if (Keyboard.current.dKey.isPressed ||
                    Keyboard.current.rightArrowKey.isPressed)
                    horizontal = 1f;

                if (Keyboard.current.wKey.isPressed ||
                    Keyboard.current.upArrowKey.isPressed)
                    vertical = 1f;

                if (Keyboard.current.sKey.isPressed ||
                    Keyboard.current.downArrowKey.isPressed)
                    vertical = -1f;
            }

            Vector2 movement = new Vector2(horizontal, vertical).normalized;

            rb.linearVelocity = movement * flightSpeed;
        }
    }
}
*/
using UnityEngine;
using UnityEngine.InputSystem;

public class HatFly : MonoBehaviour
{
    public float flightSpeed = 6f;

    private Rigidbody rb;
    private bool isFlying = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Press E to toggle flight
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            isFlying = !isFlying;

            if (isFlying)
            {
                rb.useGravity = false;
                rb.linearVelocity = Vector3.zero;
            }
            else
            {
                rb.useGravity = true;
            }
        }
    }

    void FixedUpdate()
    {
        if (isFlying)
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed ||
                    Keyboard.current.leftArrowKey.isPressed)
                    horizontal = -1f;

                if (Keyboard.current.dKey.isPressed ||
                    Keyboard.current.rightArrowKey.isPressed)
                    horizontal = 1f;

                if (Keyboard.current.wKey.isPressed ||
                    Keyboard.current.upArrowKey.isPressed)
                    vertical = 1f;

                if (Keyboard.current.sKey.isPressed ||
                    Keyboard.current.downArrowKey.isPressed)
                    vertical = -1f;
            }

            Vector3 movement = new Vector3(horizontal, vertical, 0f).normalized;

            rb.linearVelocity = movement * flightSpeed;
        }
    }
}