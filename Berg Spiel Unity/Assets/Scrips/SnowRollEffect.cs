using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class SnowRollEffect : MonoBehaviour
{
    [Header("Referenzen")]
    public ParticleSystem snowParticles;
    public LayerMask groundLayer;

    [Header("Effekt")]
    public float minSpeed = 0.15f;       // Unter dieser Geschwindigkeit kommt kein Schnee
    public float emissionPerSpeed = 20f; // Partikel pro Sekunde je 1 Geschwindigkeit
    public float maxEmission = 40f;
    public float emitTiltAngle = 35f;    // Neigung entgegen der Rollrichtung

    private Rigidbody2D rb;
    private CircleCollider2D circle;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        circle = GetComponent<CircleCollider2D>();
    }

    void LateUpdate()
    {
        if (snowParticles == null) return;

        // Effekt unten an der Kugel halten, ohne mitzurotieren
        float radius = circle.radius * Mathf.Max(
            Mathf.Abs(transform.lossyScale.x),
            Mathf.Abs(transform.lossyScale.y)
        );

        Vector2 center = transform.TransformPoint(circle.offset);
        Transform fx = snowParticles.transform;
        fx.position = center + Vector2.down * radius;

        float speed = Mathf.Abs(rb.linearVelocity.x);
        bool onGround = rb.IsTouchingLayers(groundLayer);

        // Emission setzen
        var emission = snowParticles.emission;
        if (onGround && speed > minSpeed)
        {
            emission.rateOverTime = Mathf.Min(speed * emissionPerSpeed, maxEmission);

            // Schnee fliegt entgegen der Rollrichtung nach oben
            float dir = Mathf.Sign(rb.linearVelocity.x);
            fx.rotation = Quaternion.Euler(0f, 0f, dir * emitTiltAngle);
        }
        else
        {
            emission.rateOverTime = 0f;
            fx.rotation = Quaternion.identity;
        }
    }
}