using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class frosting : MonoBehaviour
{

    [SerializeField] private float jumpLength = 10f;
    [SerializeField] private float jumpHeight = 15f;
    [SerializeField] private LayerMask Ground;
    private Collider2D coll;
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        coll = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (coll.IsTouchingLayers(Ground))
        {
            rb.velocity = new Vector2(-jumpLength, jumpHeight);
        }
    }
}
