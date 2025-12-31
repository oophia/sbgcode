using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftBird : MonoBehaviour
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
			transform.localScale = new Vector2(-1, 1);
		}
		else
		{
			//when false, bird goes left
			transform.Translate(-2 * Time.deltaTime * speed, 0, 0);
			transform.localScale = new Vector2(1, 1);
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
}
