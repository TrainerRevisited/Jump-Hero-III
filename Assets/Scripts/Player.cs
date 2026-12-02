using Unity.AI.Navigation.LowLevel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Rendering;
using static UnityEngine.Rendering.DebugUI;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;



public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator anim;

    public Vector2 moveinput;

    public PlayerInput playerInput;

    [Header("Movement Variables")]

    public float speed;
    
    public float jumpForce;
    public float jumpcut = .7f;

    public float normalgravy;
    public float fallgravity;
    public float jumpgravity;
    public int health = 100;
    public SpriteRenderer spriterender;
    public AudioClip JumpClip;
    public AudioClip HitClip;

    public int facingdirection = 1;
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundcheckradius;
    public LayerMask groundlayer;
    private bool isgrounded;
    private Vector2 clonedInput; //clones
    private float ogspeed;

    private float jumpMomentum;
    
    private AudioSource audioSource;
    private void Start()
    {

        rb.gravityScale = normalgravy;
        audioSource = GetComponent<AudioSource>();
        //spriterender = GetComponentInChildren<SpriteRenderer>();
        StartCoroutine(Begin());
    }


    private IEnumerator Begin()
    {
        ogspeed = speed;
        speed = 0;
        yield return new WaitForSeconds(2f);
        speed = ogspeed;
    }





        void Update()
    {
        HandleAnimation();
        flip();




    }
    private bool previousInput;

    void FixedUpdate()
    {
        bool wasGrounded = isgrounded;

        CheckGrounded();

        // Just left the ground
        if (wasGrounded && !isgrounded)
        {
            jumpMomentum = rb.linearVelocity.x;
        }

        Applyvariablegravity();
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (isgrounded)
        {
            float targetspeed = moveinput.x * speed;
            rb.linearVelocity = new Vector2(targetspeed, rb.linearVelocity.y);
        }
        else
        {
            float targetspeed = moveinput.x * speed;
            rb.linearVelocity = new Vector2(targetspeed, rb.linearVelocity.y);
            //rb.linearVelocity = new Vector2(jumpMomentum, rb.linearVelocity.y);
        }
    }




    void Applyvariablegravity()
    {
        if (rb.linearVelocity.y < -0.1f) //falling
        {
            rb.gravityScale = fallgravity;
        }
        else if (rb.linearVelocity.y > 0.1f) //mgrising
        {
            rb.gravityScale = jumpgravity;
        }
        else
        {
            rb.gravityScale = normalgravy;
        }
    }



    void CheckGrounded()
    {
        isgrounded = Physics2D.OverlapCircle(groundCheck.position, groundcheckradius, groundlayer);





    }


    void HandleAnimation()
    {
        if (Time.timeScale == 1)
        {
            anim.SetBool("IsJumping", rb.linearVelocity.y > .1f);
            anim.SetBool("IsIdle", Mathf.Abs(moveinput.x) < .1f && isgrounded);
            anim.SetBool("IsWalking", Mathf.Abs(moveinput.x) > .1f && isgrounded);
        }

    }
    void flip()
    {
        if (moveinput.x > 0.1f)
        {
            facingdirection = 1;
        }
        else if (moveinput.x < -0.1f)
        {
            facingdirection = -1;
        }

        transform.localScale = new Vector3(facingdirection, 1, 1);
    }


    public void OnMove(InputValue value)
    {
        moveinput = value.Get<Vector2>();
    }


    public void OnJump(InputValue value)
    {

        if (value.isPressed && isgrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            PlaySFX(JumpClip);
        }
        else //WATER BUCKET RELEASEEEE
        {
            if (rb.linearVelocity.y > 0) //going up?
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpcut);
            }

        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundcheckradius);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            health -= 35;
            PlaySFX(HitClip);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 1.1f);
            StartCoroutine(Blinkred());
            if (health <= 0)
            {
                DIE();
            }
        }
    }

    private IEnumerator Blinkred()
    {
        spriterender.color = Color.darkRed;
        yield return new WaitForSeconds(0.3f);
        spriterender.color = Color.white;
    }
    private void DIE()
    {
        speed = 0;
        spriterender.color = Color.black;
        
        StartCoroutine(Kill());
    }

    private IEnumerator Kill()
    {
        yield return new WaitForSeconds(0.5f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }



    private void PlaySFX(AudioClip audioClip)
    {
        audioSource.clip = audioClip;
        audioSource.Play();
    }

}
