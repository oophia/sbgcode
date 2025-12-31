using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private LayerMask platformLayerMask;

    private int groundedCollidersCount = 0;

    public bool isGrounded
    {
        get { return groundedCollidersCount > 0; }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (((1 << collider.gameObject.layer) & platformLayerMask) != 0)
        {
            groundedCollidersCount++;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        if (((1 << collider.gameObject.layer) & platformLayerMask) != 0)
        {
            groundedCollidersCount--;
        }
    }
}