using UnityEngine;


public class Credits : MonoBehaviour
{
    public float scrollSpeed = 200.0f; // Adjust this to control the scrolling speed
    private RectTransform textRectTransform;

    private void Start()
    {
        textRectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // Move the text upwards indefinitely
        Vector2 newPos = textRectTransform.anchoredPosition;
        newPos.y += scrollSpeed * Time.deltaTime;
        textRectTransform.anchoredPosition = newPos;
    }
}


//mess for dif scrolling
//public class Credits : MonoBehaviour
//{
//    public float scrollSpeed = 200.0f; // Adjust this to control the scrolling speed

//    private RectTransform textRectTransform;
//    private RectTransform canvasRectTransform;
//    private float startPosition;
//    private float endPosition;
//    private bool isScrolling = true;

//    private void Start()
//    {
//        textRectTransform = GetComponent<RectTransform>();

//        // Get the Canvas's RectTransform
//        canvasRectTransform = GetComponentInParent<Canvas>().GetComponent<RectTransform>();

//        // Calculate the starting and ending positions
//        startPosition = textRectTransform.anchoredPosition.y;
//        endPosition = startPosition + textRectTransform.rect.height + canvasRectTransform.rect.height;
//    }

//    private void Update()
//    {
//        if (isScrolling)
//        {
//            // Move the text upwards
//            Vector2 newPos = textRectTransform.anchoredPosition;
//            newPos.y += scrollSpeed * Time.deltaTime;
//            textRectTransform.anchoredPosition = newPos;

//            // Stop scrolling when the text is fully off-screen
//            if (newPos.y >= endPosition)
//            {
//                isScrolling = false;
//            }
//        }
//    }
//}
