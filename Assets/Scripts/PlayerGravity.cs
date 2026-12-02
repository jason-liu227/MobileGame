using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerGravity : MonoBehaviour
{
    public float gravityStrength = 2f;
    public float flipForce = 5f;

    [SerializeField] private Transform spriteVisual;

    private const float FlipDuration = 0.18f;
    private const float SquashDuration = 0.2f;

    private Rigidbody2D rb;
    private bool gravityUp = false;
    private bool awaitingLanding;
    private Vector3 restPosition;
    private Vector3 restScale;
    private float flipStartAngle;
    private float visualAngle;
    private float flipTime = FlipDuration;
    private float squashTime = SquashDuration;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (spriteVisual != null)
        {
            restPosition = spriteVisual.localPosition;
            restScale = spriteVisual.localScale;
        }
    }

    void Start()
    {
        rb.gravityScale = gravityStrength;
    }

    public void FlipGravity()
    {
        gravityUp = !gravityUp;
        awaitingLanding = true;
        flipStartAngle = visualAngle;
        flipTime = 0f;
        squashTime = SquashDuration;

        // Reverse gravity
        rb.gravityScale = gravityUp
            ? -gravityStrength
            : gravityStrength;

        // Push the player vertically
        rb.linearVelocity = new Vector2(
            0f,
            gravityUp ? flipForce : -flipForce
        );

        Debug.Log("Gravity flipped! Up = " + gravityUp);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!awaitingLanding)
            return;

        float expectedNormalY = gravityUp ? -1f : 1f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y * expectedNormalY < 0.75f)
                continue;

            awaitingLanding = false;
            flipTime = FlipDuration;
            squashTime = 0f;
            break;
        }
    }

    private void LateUpdate()
    {
        if (spriteVisual == null)
            return;

        visualAngle = Mathf.SmoothStep(flipStartAngle, gravityUp ? 180f : 0f, flipTime / FlipDuration);
        float squash = 1f - Mathf.SmoothStep(0f, 1f, squashTime / SquashDuration);
        Quaternion rotation = Quaternion.Euler(0f, 0f, visualAngle);

        // The sprite's bottom pivot stays planted on the contact surface as it squashes.
        spriteVisual.SetLocalPositionAndRotation(rotation * restPosition, rotation);
        spriteVisual.localScale = Vector3.Scale(restScale, new Vector3(1f + 0.2f * squash, 1f - 0.3f * squash, 1f));

        flipTime = Mathf.Min(flipTime + Time.deltaTime, FlipDuration);
        squashTime = Mathf.Min(squashTime + Time.deltaTime, SquashDuration);
    }
}
