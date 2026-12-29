using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class BackgroundAxolotlAI : MonoBehaviour
{
    [Header("Bewegungsbereich (2 Empty GameObjects)")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Spieler-Interaktion")]
    [SerializeField] private Transform player;
    [SerializeField] private float scareDistance = 3.5f; // Gelber Kreis: Stehen bleiben & zittern
    [SerializeField] private float fleeDistance = 1.8f;  // Roter Kreis: Panisch weglaufen

    [Header("Bewegung")]
    [SerializeField] private float walkSpeed = 1.8f;
    [SerializeField] private float fleeSpeed = 3.6f;
    [SerializeField] private float jumpForce = 4.5f;

    [Header("Bodenprüfung")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private float minX;
    private float maxX;
    private float targetX;

    private int moveDirection = 0; // -1 = links, 0 = stehen, 1 = rechts
    private float currentSpeed;
    private bool isGrounded;
    private bool isDucking;
    private bool isScared;
    private bool isFleeing;
    private bool hasFleeJumped;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        UpdateBounds();
        targetX = transform.position.x;
        currentSpeed = walkSpeed;
        StartCoroutine(BehaviorRoutine());
    }

    private void Update()
    {
        UpdateBounds();

        // 1. Bodenprüfung
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // 2. Spieler-Nähe auswerten (Zittern vs. Weglaufen)
        HandlePlayerReaction();

        // 3. Sicherheitsbremse an den Grenzen (Point A / Point B)
        if (transform.position.x <= minX && moveDirection < 0)
        {
            moveDirection = 0;
        }
        else if (transform.position.x >= maxX && moveDirection > 0)
        {
            moveDirection = 0;
        }

        // 4. Blickrichtung anpassen
        if (isScared && !isFleeing && player != null)
        {
            // Schaut den Spieler an, während es zittert
            spriteRenderer.flipX = player.position.x < transform.position.x;
        }
        else if (moveDirection > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveDirection < 0)
        {
            spriteRenderer.flipX = true;
        }

        // 5. Animationen sauber synchronisieren
        bool isWalking = moveDirection != 0 && isGrounded && !isDucking;
        anim.SetBool("IsWalking", isWalking);
        anim.SetBool("IsDucking", isDucking && !isScared && !isFleeing);
        anim.SetBool("IsShaking", isScared && !isFleeing);
    }

    private void FixedUpdate()
    {
        if (isDucking || (isScared && !isFleeing))
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(moveDirection * currentSpeed, rb.linearVelocity.y);
        }
    }

    private void UpdateBounds()
    {
        if (pointA != null && pointB != null)
        {
            minX = Mathf.Min(pointA.position.x, pointB.position.x);
            maxX = Mathf.Max(pointA.position.x, pointB.position.x);
        }
    }

    private void HandlePlayerReaction()
    {
        if (player == null)
        {
            isScared = false;
            isFleeing = false;
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= fleeDistance)
        {
            // Stufe 2: Spieler ist zu nah -> Weglaufen!
            isFleeing = true;
            isScared = false;
            isDucking = false;
            currentSpeed = fleeSpeed;

            // Fluchtrichtung weg vom Spieler bestimmen
            int awayDir = (transform.position.x >= player.position.x) ? 1 : -1;

            // Falls der Fluchtweg an der Grenze endet, in die andere Richtung ausweichen
            if (awayDir == 1 && transform.position.x >= maxX - 0.2f)
                awayDir = -1;
            else if (awayDir == -1 && transform.position.x <= minX + 0.2f)
                awayDir = 1;

            moveDirection = awayDir;

            // Einmaliger kleiner Schreck-Hüpfer beim Losrennen
            if (!hasFleeJumped && isGrounded)
            {
                TriggerJump();
                hasFleeJumped = true;
            }
        }
        else if (dist <= scareDistance)
        {
            // Stufe 1: Spieler ist in der Nähe -> Stehen bleiben & zittern
            isScared = true;
            isFleeing = false;
            isDucking = false;
            moveDirection = 0;
            hasFleeJumped = false;
        }
        else
        {
            // Luft ist rein -> Zurück zum normalen Verhalten
            if (isFleeing || isScared)
            {
                moveDirection = 0;
            }
            isScared = false;
            isFleeing = false;
            hasFleeJumped = false;
            currentSpeed = walkSpeed;
        }
    }

    private IEnumerator BehaviorRoutine()
    {
        while (true)
        {
            // Solange der Spieler stört oder Wegpunkte fehlen, macht die normale KI Pause
            if (pointA == null || pointB == null || isScared || isFleeing)
            {
                yield return null;
                continue;
            }

            int action = Random.Range(0, 100);

            if (action < 50)
            {
                // 50%: Zu einem zufälligen Punkt innerhalb von Point A und Point B spazieren
                targetX = Random.Range(minX + 0.2f, maxX - 0.2f);
                bool jumpedOnWay = false;

                while (Mathf.Abs(targetX - transform.position.x) > 0.25f)
                {
                    if (isScared || isFleeing) break;

                    moveDirection = (targetX > transform.position.x) ? 1 : -1;

                    // 25% Chance unterwegs einen kleinen Hüpfer zu machen
                    if (!jumpedOnWay && isGrounded && Random.value < 0.01f)
                    {
                        TriggerJump();
                        jumpedOnWay = true;
                    }

                    yield return null;
                }

                moveDirection = 0;
                yield return new WaitForSeconds(Random.Range(0.4f, 1.0f));
            }
            else if (action < 80)
            {
                // 30%: Stehen bleiben und umschauen
                moveDirection = 0;
                float wait = Random.Range(1.0f, 2.5f);
                yield return new WaitForSeconds(wait * 0.5f);

                if (!isScared && !isFleeing && Random.value < 0.5f)
                {
                    spriteRenderer.flipX = !spriteRenderer.flipX;
                }

                yield return new WaitForSeconds(wait * 0.5f);
            }
            else
            {
                // 20%: Hinsetzen / Ducken
                moveDirection = 0;
                isDucking = true;
                yield return new WaitForSeconds(Random.Range(1.2f, 2.2f));
                isDucking = false;
                yield return new WaitForSeconds(0.3f);
            }
        }
    }

    private void TriggerJump()
    {
        anim.SetTrigger("Jump");
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void OnDrawGizmosSelected()
    {
        if (pointA != null && pointB != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.2f);
            Gizmos.DrawWireSphere(pointB.position, 0.2f);
        }

        // Gelber Kreis: Ab hier zittert das Axolotl
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, scareDistance);

        // Roter Kreis: Ab hier rennt es panisch weg
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, fleeDistance);

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}