using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cone: MonoBehaviour
{

	public float downspeed;
	public float upspeed;
	public bool MoveRight;


	void Update()
	{
		if (MoveRight)
		{
			//when moving right is true, go right
			transform.Translate(0, 2 * Time.deltaTime * downspeed, 0);
		}
		else
		{
			//when false, bird goes left
			transform.Translate(0, -2 * Time.deltaTime * upspeed, 0);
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
