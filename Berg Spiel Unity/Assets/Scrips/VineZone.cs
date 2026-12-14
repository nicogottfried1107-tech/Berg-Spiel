using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class VineZone : MonoBehaviour
{
    [Header("Verlangsamung")]
    [Range(0.05f, 1f)]
    public float speedMultiplier = 0.4f;   // Lauftempo in den Ranken (0.4 = 40 %)
    [Range(0.05f, 1f)]
    public float jumpMultiplier = 0.7f;    // Sprungkraft in den Ranken

    [Header("Weicher Übergang")]
    public float transitionTime = 0.3f;    // Sekunden bis zur vollen Wirkung bzw. bis zur Erholung

    [Header("Fallen")]
    public bool limitFallSpeed = true;
    public float maxFallSpeed = 2f;        // Maximale Fallgeschwindigkeit in den Ranken

    [Header("Blätter-Partikel")]
    public ParticleSystem leafParticles;   // NICHT als Kind von Vines anlegen, sondern separat
    public int enterBurstCount = 12;       // Blätter beim Eintreten
    public float emissionPerSpeed = 15f;   // Partikel pro Sekunde je 1 Geschwindigkeit
    public float maxEmission = 30f;
    public float minSpeed = 0.05f;         // Darunter kommen keine Blätter
    public float feetOffset = 0.1f;        // Höhe über den Füßen, in der die Blätter entstehen

    private PlayerMovement currentPlayer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        currentPlayer = player;
        currentPlayer.SetVine(speedMultiplier, jumpMultiplier, transitionTime);

        // Burst beim Eintreten
        if (leafParticles != null)
        {
            leafParticles.transform.position = GetFeetPosition(other);
            leafParticles.Emit(enterBurstCount);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null) return;

        // Fallgeschwindigkeit begrenzen
        if (limitFallSpeed && rb.linearVelocity.y < -maxFallSpeed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
        }

        // Laufende Blätter je nach Tempo
        if (leafParticles != null)
        {
            leafParticles.transform.position = GetFeetPosition(other);

            float speed = Mathf.Abs(rb.linearVelocity.x);
            var emission = leafParticles.emission;

            emission.rateOverTime = speed > minSpeed
                ? Mathf.Min(speed * emissionPerSpeed, maxEmission)
                : 0f;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        ReleasePlayer();
    }

    private void OnDisable()
    {
        ReleasePlayer();
    }

    private Vector3 GetFeetPosition(Collider2D other)
    {
        Bounds b = other.bounds;
        return new Vector3(b.center.x, b.min.y + feetOffset, 0f);
    }

    private void ReleasePlayer()
    {
        if (leafParticles != null)
        {
            var emission = leafParticles.emission;
            emission.rateOverTime = 0f;
        }

        if (currentPlayer != null)
        {
            currentPlayer.ClearVine(transitionTime);
            currentPlayer = null;
        }
    }
}