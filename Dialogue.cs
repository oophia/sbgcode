using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;

    public float textSpeed;
    public bool Done;

    private int index;

    private Rigidbody2D rb;
    public PlayerController script1;

    public GameObject box;
    public GameObject box2;

    // test to get transition between bunny and bread
    public Dialogue2 trigger2;


    private void Start()
    {

        box.SetActive(false);
        Debug.Log("Dialogue script started");
        Debug.Log("Is script1 assigned? " + (script1 != null ? "Yes" : "No"));
    }

    public void StartDialogues()
    {
        Debug.Log("StartDialogues called, script1.Dialogue value: " + script1.Dialogue);
        if (script1.Dialogue)
        {
            textComponent.text = string.Empty;
            index = 0;
            StartCoroutine(TypeLine());
            Debug.Log("Dialogue started");
        }
        else
        {
            Debug.Log("Dialogue not started, script1.Dialogue is false");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (script1.Dialogue)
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
            gameObject.SetActive(false);
            box2.SetActive(true);

            //test to get transition between bunny and bread
            trigger2.StartDialogues();

        }
    }

    
}


