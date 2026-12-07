using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RollingBall : MonoBehaviour
{
    [Header("Schieben")]
    [Range(0.05f, 1f)]
    public float pushSpeedMultiplier = 0.35f; // Spielertempo beim Schieben (0.35 = 35 %)
    public float maxSpeed = 2f;               // Maximale Rollgeschwindigkeit der Kugel

    [Header("Kontakt-Erkennung")]
    [Range(0.1f, 1f)]
    public float horizontalNormalThreshold = 0.5f; // Ab wann gilt es als "von der Seite geschoben"

    private Rigidbody2D rb;
    private PlayerMovement pushingPlayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Maximalgeschwindigkeit begrenzen
        Vector2 v = rb.linearVelocity;
        v.x = Mathf.Clamp(v.x, -maxSpeed, maxSpeed);
        rb.linearVelocity = v;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerMovement player = collision.gameObject.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        // Wird der Spieler von der Seite berührt (und nicht von oben/unten)?
        bool sideContact = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) > horizontalNormalThreshold)
            {
                sideContact = true;
                break;
            }
        }

        if (sideContact)
        {
            pushingPlayer = player;
            player.movementMultiplier = pushSpeedMultiplier;
        }
        else
        {
            ReleasePlayer();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ReleasePlayer();
        }
    }

    private void OnDisable()
    {
        ReleasePlayer();
    }

    private void ReleasePlayer()
    {
        if (pushingPlayer != null)
        {
            pushingPlayer.movementMultiplier = 1f;
            pushingPlayer = null;
        }
    }
}
