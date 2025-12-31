using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class DialogueTall : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;

    public float textSpeed;
    public bool Done;

    private int index;

    private Rigidbody2D rb;
    public PlayerController script2;

    public GameObject box3;


    private void Start()
    {
        box3.SetActive(false);
    }

    public void StartDialogues2()
    {
        Debug.Log("StartDialogues2 called");
        Debug.Log("script2.Dialogue2 value: " + script2.Dialogue2);
        if (script2.Dialogue2)
        {
            textComponent.text = string.Empty;
            index = 0;
            StartCoroutine(TypeLine());
            //StartDialogue();
            Debug.Log("Dialogue2 started");
        }
        else
        {
            Debug.Log("Dialogue2 not started, script2.Dialogue2 is false");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (script2.Dialogue2)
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
            //since nothing else to do for now we can do this
            Done = true;

            //new
            // Re-enable player movement after dialogue ends
            script2.enabled = true;

            gameObject.SetActive(false);

    
        }
    }


}


