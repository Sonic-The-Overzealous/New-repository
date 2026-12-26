using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float speed = 5f;
    [SerializeField] float jumpForce = 7f;
    public bool isGrounded = false;
    Rigidbody2D rb;
    SpriteRenderer sprite;
    Animator anim;
    Vector2 savePoint;
    [SerializeField] float RespawnHeight;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        savePoint = transform.position;// Al comienzo del juego, almacenamos la posición actual del personaje como nuestro punto de reaparición.
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        if (horizontalInput > 0)
        {
            sprite.flipX = false;
        }
        if (horizontalInput < 0)
        {
            sprite.flipX = true;
        }
        if (horizontalInput != 0)
        {
            anim.SetBool("Run", true);
        }
        else
        {
            anim.SetBool("Run", false);
        }
        rb.velocity = new Vector2(horizontalInput * speed, rb.velocity.y);

        Collider2D col = GetComponent<Collider2D>();
        isGrounded = Physics2D.OverlapCircle(transform.position - transform.up * ((col.bounds.extents.y / transform.localScale.y - col.offset.y) * transform.localScale.y), 0.01f, groundLayer);
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
        anim.SetFloat("Y", rb.velocity.y);
        if (isGrounded)
            anim.SetFloat("Y", 0);
        if (Input.GetKeyDown(KeyCode.S) && isGrounded || Input.GetKeyDown(KeyCode.DownArrow) && isGrounded)
        {
            anim.SetBool("Crouch", true);
        }
        else
        {
            anim.SetBool("Crouch", false);
        }
        if (transform.position.y < RespawnHeight) // Si la elevación actual del personaje es inferior a RepsawnHeight...
        {
            transform.position = savePoint; // ... cambiamos la posición del personaje a la almacenada en la variable del punto de reaparición.
        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.tag == "checkpoint") // Si la etiqueta del objeto que tocamos es 'checkpoint'...
            {
                savePoint = collision.transform.position; // ...el punto de reaparición cambia al centro del objeto tocado.
                collision.GetComponent<Animator>().SetBool("Active", true);

            }
        }
    }
        private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.transform.GetComponent<PlatformEffector2D>())// Comprobar si el objeto sobre el que estamos parados tiene un componente Platform Effector 2D
        {
            if (Input.GetKey(KeyCode.S)) // If tre S key is pressed
                collision.transform.GetComponent<Collider2D>().isTrigger = true;// Habilitando isTrigger para el objeto en el que estamos parados

        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlatformEffector2D>())// Si salimos de la zona de activación del collider con el componente Platform Effector 2D
        {
            other.isTrigger = false;// Deshabilitar la propiedad isTrigger
        }
    }
}
