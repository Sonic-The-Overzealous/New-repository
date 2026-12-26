using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : ArenaActor
{
    [Header("Movement & Grounding")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool allowVerticalMovement = true;
    public bool isGrounded = false;

    [Header("Respawn & Checkpoints")]
    [SerializeField] private float respawnHeight = -10f;
    private Vector2 savePoint;

    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator anim;

    public float HorizontalInput { get; private set; }
    public float VerticalInput { get; private set; }
    public bool IsMoving { get; private set; }
    public string Facing { get; protected set; } = "right";
    public Rigidbody2D Rb => rb;
    public SpriteRenderer Sprite => spriteRenderer;
    public Animator Anim => anim;

    public float MoveSpeed
    {
        get => speed;
        set => speed = value;
    }

    protected virtual void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (anim == null) anim = GetComponent<Animator>();

        savePoint = transform.position;
    }

    protected virtual void Update()
    {
        HorizontalInput = Input.GetAxis("Horizontal");
        VerticalInput = allowVerticalMovement ? Input.GetAxis("Vertical") : 0f;

        bool movingH = Mathf.Abs(HorizontalInput) > 0.01f;
        bool movingV = allowVerticalMovement && Mathf.Abs(VerticalInput) > 0.01f;
        IsMoving = movingH || movingV;

        if (HorizontalInput > 0.01f)
        {
            Facing = "right";
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }
        else if (HorizontalInput < -0.01f)
        {
            Facing = "left";
            if (spriteRenderer != null) spriteRenderer.flipX = false;
        }
        else if (allowVerticalMovement)
        {
            if (VerticalInput > 0.01f) Facing = "up";
            else if (VerticalInput < -0.01f) Facing = "down";
        }

        if (rb != null)
        {
            float vy = allowVerticalMovement ? VerticalInput * speed : rb.velocity.y;
            rb.velocity = new Vector2(HorizontalInput * speed, vy);
        }


        if (transform.position.y < respawnHeight)
        {
            transform.position = savePoint;
        }
    }

    public virtual void TakeDamage(int amount)
    {
        // Override in character scripts (like FriskController) for i-frames or HP handling
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("checkpoint"))
        {
            savePoint = collision.transform.position;
            Animator cpAnim = collision.GetComponent<Animator>();
            if (cpAnim != null)
            {
                cpAnim.SetBool("Active", true);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.transform.GetComponent<PlatformEffector2D>() != null)
        {
            if (Input.GetKey(KeyCode.S))
            {
                Collider2D platformCol = collision.transform.GetComponent<Collider2D>();
                if (platformCol != null)
                {
                    platformCol.isTrigger = true;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlatformEffector2D>() != null)
        {
            other.isTrigger = false;
        }
    }
}
