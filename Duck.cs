using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Duck : MonoBehaviour
{
	public float speed;
	public bool MoveDuck;
	//references other script
	public PlayerController script1;
	public GameObject duck;

    private AudioSource duckAudio; // Reference to the AudioSource component
    private bool isMoving = false; // Tracks if the duck is already moving


    void Update()
	{
        if (script1.MoveDuck)
        {
            // Check if the duck just started moving
            if (!isMoving)
            {
                isMoving = true;
                PlayDuckSound();
            }

            // Move the duck to the right
            transform.Translate(2 * Time.deltaTime * speed, 0, 0);
        }
        else
        {
            // Reset isMoving when the duck stops
            isMoving = false;
        }
    }

    private void PlayDuckSound()
    {
        if (duckAudio != null && !duckAudio.isPlaying)
        {
            duckAudio.Play(); // Play the sound
        }
    }
}