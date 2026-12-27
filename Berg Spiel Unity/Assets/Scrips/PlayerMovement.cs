using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float jumpForce = 1f;
    public float movementForce = 0.1f;
    public float bounceFactor = 10f;

    public float fallMultiplier = 3.0f;

    // Multiplikator für die Laufgeschwindigkeit (z. B. beim Schieben der Kugel)
    [HideInInspector] public float movementMultiplier = 1f;

    // NEU: Ranken mit weichem Übergang
    // Aktuelle Werte (gleiten zum Ziel) und Zielwerte (setzt VineZone)
    private float vineSpeedMultiplier = 1f;
    private float vineJumpMultiplier = 1f;
    private float vineSpeedTarget = 1f;
    private float vineJumpTarget = 1f;
    private float vineTransitionTime = 0.3f;

    // Ground Check
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;

    private Rigidbody2D rb;
    private Transform bootParent;
    private Transform aktuellePlattform;

    private bool isKnockedBack = false;

    // Animator
    private Animator anim;

    private bool hasJumped = false;

    // Spielersteuerung
    private bool controlsEnabled = true;

    // Automatischer Gondel-Einstieg
    private bool enteringGondel = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        Debug.Log("Animator gefunden: " + (anim != null));
    }

    // NEU: Wird von VineZone beim Betreten aufgerufen
    public void SetVine(float speed, float jump, float transitionTime)
    {
        vineSpeedTarget = speed;
        vineJumpTarget = jump;
        vineTransitionTime = Mathf.Max(0.01f, transitionTime);
    }

    // NEU: Wird von VineZone beim Verlassen aufgerufen
    public void ClearVine(float transitionTime)
    {
        vineSpeedTarget = 1f;
        vineJumpTarget = 1f;
        vineTransitionTime = Mathf.Max(0.01f, transitionTime);
    }

    void Update()
    {
        if (groundCheck == null)
        {
            Debug.LogWarning(
                "Ground check transform is not assigned!"
            );
            return;
        }

        // NEU: Ranken-Multiplikatoren weich zum Ziel gleiten lassen
        float step = Time.deltaTime / vineTransitionTime;
        vineSpeedMultiplier = Mathf.MoveTowards(
            vineSpeedMultiplier, vineSpeedTarget, step
        );
        vineJumpMultiplier = Mathf.MoveTowards(
            vineJumpMultiplier, vineJumpTarget, step
        );

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Bewegungsrichtung ermitteln
        float RichtungX = controlsEnabled
            ? Input.GetAxisRaw("Horizontal")
            : 0f;

        // Bewegung
        if (!controlsEnabled && !enteringGondel)
        {
            rb.linearVelocity = new Vector2(
                0f,
                rb.linearVelocity.y
            );
        }
        else if (controlsEnabled && !isKnockedBack)
        {
            rb.linearVelocity = new Vector2(
                RichtungX * movementForce * movementMultiplier * vineSpeedMultiplier,
                rb.linearVelocity.y
            );
            
        }

        // Springen (Space gedrückt halten = immer wieder springen)
        if (controlsEnabled &&
            Input.GetKey(KeyCode.Space) &&
            isGrounded &&
            !hasJumped)
        {
            jump();
        }

        // Erst nach dem Landen wieder springen erlauben.
        // Die Geschwindigkeitsprüfung verhindert, dass direkt nach dem
        // Absprung (GroundCheck berührt noch den Boden) erneut gesprungen wird.
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            hasJumped = false;
        }

        // Sprunganimation beim Landen beenden,
        // aber nicht, wenn Space gehalten wird (es wird sofort weiter gesprungen)
        bool springtWeiter =
            controlsEnabled &&
            Input.GetKey(KeyCode.Space);

        if (isGrounded && rb.linearVelocity.y <= 0 && !springtWeiter)
        {
            if (anim != null)
            {
                anim.SetBool("IsJumping", false);
            }
        }

        // Schnelleres Fallen
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up
                * Physics2D.gravity.y
                * (fallMultiplier - 1)
                * Time.deltaTime;
        }

        // Spieler drehen
        if (rb.linearVelocity.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (rb.linearVelocity.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        // Laufanimation
        if (anim != null && !enteringGondel)
        {
            bool laeuft =
                controlsEnabled &&
                Mathf.Abs(RichtungX) > 0.1f;

            anim.SetBool("IsRunning", laeuft);
        }
    }

    // Spielersteuerung deaktivieren
    public void DisableControls()
    {
        controlsEnabled = false;

        // Horizontale Bewegung stoppen
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );

        // Laufanimation stoppen
        if (anim != null)
        {
            anim.SetBool("IsRunning", false);
        }

        Debug.Log("Spielersteuerung deaktiviert!");
    }

    public void jump()
    {
        hasJumped = true;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce * vineJumpMultiplier
        );

        if (anim != null)
        {
            // Folgesprung: Sprunganimation wieder von vorne starten
            if (anim.GetBool("IsJumping"))
            {
                anim.Play(
                    anim.GetCurrentAnimatorStateInfo(0).fullPathHash,
                    0,
                    0f
                );
            }

            anim.SetBool("IsJumping", true);
        }
    }

    // Gondel-Einstiegsanimation starten
    public void StartGondelEntry()
    {
        enteringGondel = true;
        controlsEnabled = false;

        if (anim != null)
        {
            anim.SetBool("IsRunning", false);
            anim.SetBool("IsJumping", false);

            anim.Play("PlayerEnterGondel", 0, 0f);
        }

        Debug.Log("Gondel-Einstieg gestartet!");
    }

    // Gondel-Einstieg beenden
    public void StopGondelEntry()
    {
        enteringGondel = false;

        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );
    }

    public void BackBounceBush(Transform bush)
    {
        isKnockedBack = true;
        Vector2 direction;
        if(transform.position.x- bush.position.x > 0)
        {
            direction = new Vector2(1, 0);
        }
        else
        {
            direction = new Vector2(-1, 0);

        }
        //Vector2 direction =
            //(transform.position - bush.position).normalized;

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(
            direction * bounceFactor,
            ForceMode2D.Impulse
        );

        Invoke(nameof(EndKnockback), 0.2f);
    }

    private void EndKnockback()
    {
        isKnockedBack = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Boat"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Nur koppeln, wenn Spieler von oben landet
                if (contact.normal.y > 0.5f)
                {
                    aktuellePlattform = collision.transform;

                    transform.SetParent(aktuellePlattform);

                    break;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (aktuellePlattform != null &&
            collision.transform == aktuellePlattform)
        {
            transform.SetParent(null);
            aktuellePlattform = null;
        }
    }
}