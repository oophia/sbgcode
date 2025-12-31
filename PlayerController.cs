using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // For UI Image

public class PlayerController : MonoBehaviour
{
    
    //start variables
    public Rigidbody2D rb;
    public Animator anim;
    private Collider2D coll;
    public bool MoveDuck;
    public bool Dialogue;
    public bool Dialogue2;
    public GameObject box;
    public GameObject box2;
    //for ground check?
    [SerializeField] private LayerMask platformLayerMask;

    public int star = 0;

    //FSM
    private enum State { idle, skipping, jumping, falling, hurt }
    private State state = State.idle;

    //audio
    [SerializeField] private AudioSource jumpSoundEffect;
    [SerializeField] private AudioSource finishSoundEffect;

    //Inspector Variables
    [SerializeField] private LayerMask ground;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float hurtForce = 10f;

    ////new fields
    //public Image backgroundImage; // Assign the UI background image here
    //public List<Sprite> levelBackgrounds; // List of background sprites for each level

    public GameObject duck; // Reference to the duck GameObject
    private Duck duckScript; // Reference to the Duck script
    private AudioSource duckAudio; // Reference to the duck's AudioSource


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();

        // Get the Duck script and AudioSource from the duck GameObject
        duckScript = duck.GetComponent<Duck>();
        duckAudio = duck.GetComponent<AudioSource>();

    }

    private void Update()
    {
        //freezes player when dialogue
        if (Dialogue == true)
            return;

        if (state != State.hurt)
        {
            Movement();
        }
        AnimationState();
        anim.SetInteger("state", (int)state); //sets an animation based on Enumerator state

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if player touches star, star disappears and adds one star to the score
        if (collision.tag == "Star")
        {
            Destroy(collision.gameObject);
            star += 1;
        }
      
        //make duck go??
        if (collision.gameObject.CompareTag("go"))
        {
            MoveDuck = true;

            if (duckAudio != null && !duckAudio.isPlaying)
            {
                duckAudio.Play();
                Debug.Log("Duck sound started playing.");
            }
        }

        if (collision.gameObject.CompareTag("stop"))
        {
            MoveDuck = false;
        }


    }


    private void Movement()
    {
        float hDirection = Input.GetAxis("Horizontal");


        //get player to move left
        if (hDirection < 0)
        {
            rb.velocity = new Vector2(-speed, rb.velocity.y);
            transform.localScale = new Vector2(-1, 1);
        }
        //get player to move right
        else if (hDirection > 0)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
            transform.localScale = new Vector2(1, 1);
        }

        //jump only when touching ground
        if (Input.GetButtonDown("Jump") && coll.IsTouchingLayers(ground) && IsGrounded())
        {
            Jump();
        }
    }

    private bool IsGrounded()
    {
        return transform.Find("GroundCheck").GetComponent<GroundCheck>().isGrounded;
    }


    private void Jump()
    {
        //jump!
        jumpSoundEffect.Play();
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        state = State.jumping;
    }

    //tells when player is in certain state so animation can play
    //Got initial animation code from Alvin Roe, figured the rest out from there
    private void AnimationState()
    {
        if (state == State.jumping)
        {
            if (rb.velocity.y < .1f)
            {
                state = State.falling;
            }
        }
        else if (state == State.falling)
        {
            if (coll.IsTouchingLayers(ground))
            {
                state = State.idle;
            }
        }
        else if (state == State.hurt)
        {
            if (Mathf.Abs(rb.velocity.x) < .1f)
            {
                state = State.idle;
            }
        }

        else if (Mathf.Abs(rb.velocity.x) > 2f)
        {
            //moving
            state = State.skipping;
        }
        else
        {
            state = State.idle;
        }
    }

    //dialogue
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Player collided with: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Finish"))
        {
            finishSoundEffect.Play();
            Dialogue = true;
            Debug.Log("PlayerController Dialogue is now set to: " + Dialogue);
            box.SetActive(true);

            int currentLevel = SceneManager.GetActiveScene().buildIndex;
            if (currentLevel >= PlayerPrefs.GetInt("levelsUnlocked"))
            {
                // if breaks switch back to currenLevel + 1
                PlayerPrefs.SetInt("levelsUnlocked", currentLevel);
            }

            Debug.Log("LEVEL " + PlayerPrefs.GetInt("levelsUnlocked") + " UNLOCKED");

            ////new
            //UpdateBackground();
        }

        if (collision.gameObject.CompareTag("friend"))
        {
            Dialogue2 = true;
            box2.SetActive(true);
            Debug.Log("Dialogue2 set to true in PlayerController");

        }

    }

    //private void UpdateBackground()
    //{
    //    int highestUnlockedLevel = PlayerPrefs.GetInt("levelsUnlocked", 0);

    //    if (highestUnlockedLevel >= 0 && highestUnlockedLevel < levelBackgrounds.Count)
    //    {
    //        backgroundImage.sprite = levelBackgrounds[highestUnlockedLevel];
    //        Debug.Log($"Background updated to: {levelBackgrounds[highestUnlockedLevel].name}");
    //    }
    //    else
    //    {
    //        Debug.LogWarning("HighestUnlockedLevel is out of bounds or background list is not properly configured!");
    //    }
    //}



}


