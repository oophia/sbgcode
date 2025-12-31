using UnityEngine;
using UnityEngine.UI;

public class ToggleButton : MonoBehaviour
{
    public Toggle toggle; // Drag and drop your Toggle component here in the Inspector.

    // This method is called when the Button is clicked.
    public void OnClick()
    {
        // Toggle the state of the Toggle component.
        toggle.isOn = !toggle.isOn;
    }
}
