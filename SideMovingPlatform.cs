using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SideMovingPlatform : MonoBehaviour
{

	public float speed;
	public bool MoveRight;
	private Animator anim;


	void Update()
	{
		if (MoveRight)
		{
			//when moving right is true, go right
			transform.Translate(2 * Time.deltaTime * speed, 0, 0);
		}
		else
		{
			//when false, bird goes left
			transform.Translate(-2 * Time.deltaTime * speed, 0, 0);
		}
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

	//script keep player on
	private void OnCollisionEnter2D(Collision2D collision)
	{
		collision.transform.SetParent(transform);
	}

	private void OnCollisionExit2D(Collision2D collision)
	{
		collision.transform.SetParent(null);
	}
}