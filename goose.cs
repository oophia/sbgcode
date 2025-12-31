using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class goose : MonoBehaviour
{
	public float speed;
	public bool MoveRight;
	private Animator anim;

	public Transform playerTransform;
	public bool isChasing;
	public float chaseDistance;

	public bool flip;
	public GameObject player;
	private Transform playerPos;
	private Vector2 currentPos;


	void Update()
	{
		if (isChasing)
        {
			if (transform.position.x > playerTransform.position.x)
            {
				transform.position += Vector3.left * speed * Time.deltaTime;
            }
			if (transform.position.x < playerTransform.position.x)
            {
				transform.position += Vector3.right * speed * Time.deltaTime;
            }
        }
        else
        {
			//checks to see if player is in distance
			if(Vector2.Distance(transform.position, playerTransform.position) < chaseDistance)
            {
				isChasing = true;
            }

			//normal moving code
			if (MoveRight)
			{
				//when moving right is true, go right
				transform.Translate(2 * Time.deltaTime * speed, 0, 0);
				transform.localScale = new Vector2(1, 1);
			}
			else
			{
				//when false, bird goes left
				transform.Translate(-2 * Time.deltaTime * speed, 0, 0);
				transform.localScale = new Vector2(-1, 1);
			}
		}

		Vector3 scale = transform.localScale;
		if (player.transform.position.x > transform.position.x)
		{
			scale.x = Mathf.Abs(scale.x) * -1 * (flip ? -1 : 1);
		}
		else
		{
			scale.x = Mathf.Abs(scale.x) * (flip ? -1 : 1);
		}

		transform.localScale = scale;
	}

	private void OnTriggerEnter2D(Collider2D trig)
	{
		//when bumping into turn object, turn!
		if (trig.gameObject.CompareTag("turn"))
		{
			if (MoveRight)
			{
				MoveRight = false;
			}
			else
			{
				MoveRight = true;
			}
		}
	}
}
