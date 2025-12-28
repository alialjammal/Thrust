// RadialMenuMaster.cs
using UnityEngine;

public class RadialMenuMaster : MonoBehaviour
{
    public RadialMenuController radialMenuController; // Reference to the RadialMenuController script

    private void Start()
    {
        radialMenuController.ToggleMenu();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1)) // Right mouse click to toggle the menu
        {
            radialMenuController.ToggleMenu();
        }
    }
}

