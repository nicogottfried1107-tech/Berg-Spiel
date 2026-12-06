using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FallingSpike : MonoBehaviour
{
    [Header("Fallen")]
    public float gravityScale = 3f;

    [Header("Effekt (optional)")]
    public GameObject dustEffectPrefab;

    private Rigidbody2D rb;
    private bool isFalling = false;
    private bool hasLanded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    // Wird vom Trigger aufgerufen
    public void Drop()
    {
        if (isFalling) return;

        isFalling = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravityScale;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation
                       | RigidbodyConstraints2D.FreezePositionX;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasLanded) return;

        // Spieler berührt Spike -> sofort tot (auch wenn er noch oben hängt)
        if (collision.gameObject.CompareTag("Player"))
        {
            HealthSystem health = collision.gameObject.GetComponentInParent<HealthSystem>();
            if (health != null)
            {
                health.InstantDeath();
            }
            return;
        }

        // Ab hier nur relevant, wenn der Spike schon fällt
        if (!isFalling) return;
        if (!collision.gameObject.CompareTag("Ground")) return;

        // Nur Boden unter dem Spike zählt (Normale zeigt nach oben), nicht die Decke
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                Land(contact.point);
                return;
            }
        }
    }

    private void Land(Vector2 hitPoint)
    {
        hasLanded = true;

        if (dustEffectPrefab != null)
        {
            Instantiate(dustEffectPrefab, hitPoint, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
