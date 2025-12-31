using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Npc2 : MonoBehaviour
{
    public DialogueTall trigger2;

    // Update is called once per frame
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Player") == true)
        {
            Debug.Log("Player collided with NPC");

            PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                // Disable player movement
                playerController.enabled = false;

                if (playerController != null)
                {
                    playerController.Dialogue2 = true;
                    playerController.box2.SetActive(true);
                    Debug.Log("Dialogue2 set to true in PlayerController");

                    // Now start the dialogue
                    trigger2.StartDialogues2();
                }

                // Disable the trigger to prevent retriggering
                GetComponent<Collider2D>().enabled = false;
            }

            ////YOOOO?!?!?! CHANGING THIS CODE WORKED
            //// Access the PlayerController script and set Dialogue2 to true
            //PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            //if (playerController != null)
            //{
            //    playerController.Dialogue2 = true;
            //    playerController.box2.SetActive(true);
            //    Debug.Log("Dialogue2 set to true in PlayerController");

            //    // Now start the dialogue
            //    trigger2.StartDialogues2();
            //}

            //GETTING RID OF THIS CODE WORKED WOOT WOOT
            //trigger2.StartDialogues2();
        }
      
    }
}
