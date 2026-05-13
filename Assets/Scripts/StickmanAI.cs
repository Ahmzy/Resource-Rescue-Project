using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class StickmanAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float jumpForce = 5f;

    public float directionChangeTime = 2f;
    public float jumpChance = 0.02f;

    private Rigidbody2D rb;
    private float timer;
    private float direction = 1f;

    private bool isGrounded;

    private float leftLimit;
    private float rightLimit;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        PickNewDirection();
        CalculateCameraBounds();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= directionChangeTime)
        {
            PickNewDirection();
            timer = 0f;
        }

        CalculateCameraBounds();

        float x = transform.position.x;

        // ---------------- CAMERA BOUNDS ----------------
        if (x <= leftLimit)
            direction = 1f;

        if (x >= rightLimit)
            direction = -1f;

        // jump logic
        if (isGrounded && Random.Range(1, 100) > jumpChance)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
    }

    void CalculateCameraBounds()
    {
        if (Camera.main == null) return;

        float camHeight = Camera.main.orthographicSize;
        float camWidth = camHeight * Camera.main.aspect;

        Vector3 camPos = Camera.main.transform.position;

        leftLimit = camPos.x - camWidth;
        rightLimit = camPos.x + camWidth;
    }

    void PickNewDirection()
    {
        direction = Random.Range(0, 2) == 0 ? -1f : 1f;
    }

    void Jump()
    {
        isGrounded = false;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0)
        {
            if (collision.contacts[0].normal.y > 0.5f)
                isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}