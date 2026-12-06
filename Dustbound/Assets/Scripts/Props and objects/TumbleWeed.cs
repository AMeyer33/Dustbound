using UnityEngine;

public class Tumbleweed : MonoBehaviour
{
    [Header("Rolling Motion")]
    public float rollSpeed = 2.4f;
    public float spinSpeed = 160f;
    public float hopHeight = 0.08f;
    public float hopFrequency = 6f;
    public float maxLifetime = 14f;

    private Vector2 moveDirection = Vector2.right;
    private float timer = 0f;
    private float baseY;

    public void Initialize(Vector2 direction, float speed)
    {
        moveDirection = direction.normalized;
        rollSpeed = speed;
        baseY = transform.position.y;
    }

    void Start()
    {
        baseY = transform.position.y;
    }

    void Update()
    {
        timer += Time.deltaTime;

        // Move horizontally and add a subtle ground bounce
        float nextX = transform.position.x + moveDirection.x * rollSpeed * Time.deltaTime;
        float hopOffset = Mathf.Abs(Mathf.Sin(timer * hopFrequency)) * hopHeight;
        transform.position = new Vector3(nextX, baseY + hopOffset, transform.position.z);

        // Rotate in the direction of travel
        float spinDir = (moveDirection.x >= 0f) ? -1f : 1f;
        transform.Rotate(0f, 0f, spinDir * spinSpeed * Time.deltaTime);

        if (timer >= maxLifetime)
        {
            Destroy(gameObject);
        }
    }
}
