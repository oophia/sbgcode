using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLife : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public PlayerController script1;
    public GameObject Player;

    [SerializeField] private AudioSource deathSoundEffect;

    private bool isAlive = true;  // Flag to track player's life status

    // Start is called before the first frame update
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isAlive && collision.gameObject.CompareTag("enemy"))
        {
            if (script1.Dialogue == false)
            {
                Die();
                Player.GetComponent<BoxCollider>().enabled = false;
                isAlive = false;  // Player is now dead
            }
        }
    }

    private void Die()
    {
        deathSoundEffect.Play();
        rb.bodyType = RigidbodyType2D.Static;
        anim.SetTrigger("death");
        // Optionally call a function to restart the level after a delay
        Invoke("RestartLevel", 2.0f);
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
