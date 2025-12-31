using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Npc : MonoBehaviour
{
    //dialogue trigger script but Dialogue 3 lol
    public Dialogue trigger;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);

        if (collision.gameObject.CompareTag("Player") == true)
        {
            Debug.Log("Player collided with NPC");
            trigger.StartDialogues();
        }
    }
}
