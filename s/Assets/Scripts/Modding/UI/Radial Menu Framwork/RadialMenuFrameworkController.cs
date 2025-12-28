using UnityEngine;

public class RadialMenuFrameworkController : MonoBehaviour
{
    public RadialMenu menu;
    public RadialMenuStyle style;

    private bool isMenuOpened = false;

    /*
    private void Update()
    {
        if (isMenuOpened)
        {
            UpdateMenuAppearance();
        }
    }

    public void OpenRadialMenu()
    {
        if (!isMenuOpened)
        {
            if (menu != null)
            {
                menu.Open();

                // Set initial scale to zero
                menu.transform.localScale = Vector3.zero;

                // Animate the scale to desired size
                LeanTween.scale(menu.gameObject, Vector3.one, style.AnimationDuration / style.AnimationSpeed)
                    .setEase(style.AnimationEaseType)
                    .setSpeed(style.AnimationSpeed);

                isMenuOpened = true;
            }
        }
    }

    public void CloseRadialMenu()
    {
        if (isMenuOpened)
        {
            if (menu != null)
            {
                menu.Close();
                isMenuOpened = false;
            }
        }
    }

    private void UpdateMenuAppearance()
    {
        if (menu != null)
        {
            menu.backgroundImage.color = style.BackgroundColor;

            foreach (RadialMenuItem item in menu.menuItems)
            {
                item.iconImage.color = style.NormalColor;
            }
        }
    }
    */
}
