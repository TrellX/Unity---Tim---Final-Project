using UnityEngine;

public class ClickableObject2D : MonoBehaviour
{
    void OnMouseDown()
    {
        Debug.Log("Object clicked: " + gameObject.name);
        // Add your desired actions here, e.g., change color, trigger an animation
    }
}
