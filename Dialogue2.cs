using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue2 : MonoBehaviour
{
	public TextMeshProUGUI textComponent;
	public string[] lines;
	public float textSpeed;
	public bool Done;

	private int index;

	public LevelLoader first;

	public Dialogue script1;
	//references other script

	public GameObject box2;


	void Start()
    {
		box2.SetActive(false);

	}

    public void StartDialogues()
    {
        Debug.Log("Checking if Dialogue1 is done: " + script1.Done);
        if (script1.Done)
        {
            textComponent.text = string.Empty;
            StartDialogue();
        }
    }

    void Update()
	{
		if (script1.Done)
		{

			if (Input.GetMouseButtonDown(0))
			{
				if (textComponent.text == lines[index])
				{
					NextLine();
				}
				else
				//code to be able to skip the slow dialogue loading
				{
					StopAllCoroutines();
					textComponent.text = lines[index];
				}

			}

		}
	}
	void StartDialogue()
	{
		index = 0;
		StartCoroutine(TypeLine());
	}

	IEnumerator TypeLine()
	{
		//type each character 1 by 1
		foreach (char c in lines[index].ToCharArray())
		{
			textComponent.text += c;
			yield return new WaitForSeconds(textSpeed);
		}
	}

	void NextLine()
	{
		if (index < lines.Length - 1)
		{
			index++;
			textComponent.text = string.Empty;
			StartCoroutine(TypeLine());
		}
		else
		{
			first.LoadNextLevel();
			//since nothing else to do for now we can do this
			gameObject.SetActive(false);
		
			Done = true;


		}
	}
}
