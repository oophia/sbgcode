using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// if need to pause player and no work go to 18:15 in video


//open dialogue box and displays right text
public class DialogueManager : MonoBehaviour
{
    public Image actorImage;
    //instead of public Text messageText
    public TextMeshProUGUI textComponent;
    public RectTransform backgroundBox;
    public float textSpeed;

    //store message and actors
    Message[] currentMessages;
    Actor[] currentActors;
    int activeMessage = 0;
    public static bool isActive = false;

    public void OpenDialogue(Message[] messages, Actor[] actors)
    {
        currentMessages = messages;
        currentActors = actors;
        activeMessage = 0;
        isActive = true;
        DisplayMessage();
    }

    //actually shows the message
    void DisplayMessage()
    {
        Message messageToDisplay = currentMessages[activeMessage];
        textComponent.text = messageToDisplay.message;
    }

    //
    public void NextMessage()
    {
        activeMessage++;
        //if more lines
        if (activeMessage < currentMessages.Length)
        {
            DisplayMessage();
        }
        else
        {
            isActive = false;
        }
    }

 

    // Start is called before the first frame update
    void Start()
    {
   
    }

    
}
