using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed;
    public float jump;

    public bool isonFloor = true;

    private float move;
    private bool isMoving;

    public Rigidbody2D rb;
    public Animator anim;
    public SpriteRenderer sprite;
    private AudioSource jumpSound;

    void Start()
    {
       jumpSound = GameObject.Find("JumpSound").GetComponent<AudioSource>();
    }

    void Update()
    {
        // Movimento horizontal
        move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        // Pulo
        if (Input.GetButtonDown("Jump") && isonFloor)
        {
            rb.AddForce(new Vector2(0, jump));
            isonFloor = false;
            jumpSound.Play();
        }

        // Verifica se está andando
        if (move > 0)
        {
            isMoving = true;
            sprite.flipX = false;
        }
        else if (move < 0)
        {
            isMoving = true;
            sprite.flipX = true;
        }
        else
        {
            isMoving = false;
        }

        // Atualiza o Animator
        anim.SetBool("isMoving", isMoving);
        anim.SetBool("isonFloor", isonFloor);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isonFloor = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isonFloor = false;
        }
    }
}