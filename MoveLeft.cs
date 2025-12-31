using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed;
    public bool MoveRight;

    // Update is called once per frame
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
}
