using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{ 
    // keeps player on the platform
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // if i want to change it to only when player comes from
        // above so doesn't stick to side:
        //if (collision.transform.position.y > transform.position.y) { }
        collision.transform.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.SetParent(null);
    }
}
