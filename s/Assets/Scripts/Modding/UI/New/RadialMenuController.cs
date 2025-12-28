using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public delegate void ModItemClickDelegate(int index);

public class RadialMenuController : MonoBehaviour
{
    public float radius = 100f; // Radius of the radial menu
    public float animationDuration = 0.5f; // Duration of the animation in seconds

    public RadialMenuStyleSettings styleSettings; // Reference to the style settings scriptable object

    private Image background;
    private List<Button> menuItems = new List<Button>();

    private bool isOpen;

    private void Start()
    {
        CreateRadialMenu();
        CloseMenu();
    }

    private void CreateRadialMenu()
    {
        // Create the background image
        GameObject backgroundObj = new GameObject("Background");
        backgroundObj.transform.SetParent(transform, false);
        RectTransform backgroundRect = backgroundObj.AddComponent<RectTransform>();
        backgroundRect.sizeDelta = new Vector2(radius * 2f, radius * 2f);
        background = backgroundObj.AddComponent<Image>();
        background.color = styleSettings.backgroundColor;
    }

    private Vector2 GetPositionOnCircle(float angle, int totalItems)
    {
        float angleStep = 360f / totalItems;
        float radian = angle * Mathf.Deg2Rad;
        float x = radius * Mathf.Cos(radian);
        float y = radius * Mathf.Sin(radian);
        return new Vector2(x, y);
    }

    public void UpdateMenu(List<ModItemClickDelegate> itemDelegates, ModItemClickDelegate allItemsDelegate = null)
    {
        ClearMenu();
        CreateMenuItems(itemDelegates, allItemsDelegate);
    }

    internal void ClearMenu()
    {
        foreach (Button menuItem in menuItems)
        {
            Destroy(menuItem.gameObject);
        }
        menuItems.Clear();
    }

    private void CreateMenuItems(List<ModItemClickDelegate> itemDelegates, ModItemClickDelegate allItemsDelegate)
    {
        int itemCount = itemDelegates.Count;

        for (int i = 0; i < itemCount; i++)
        {
            float angle = i * (360f / itemCount);
            Vector2 position = GetPositionOnCircle(angle, itemCount);

            GameObject menuItemObj = new GameObject("MenuItem_" + i.ToString());
            menuItemObj.transform.SetParent(transform, false);
            RectTransform menuItemRect = menuItemObj.AddComponent<RectTransform>();
            menuItemRect.anchoredPosition = position;
            Button menuItemButton = menuItemObj.AddComponent<Button>();
            Image menuItemImage = menuItemObj.AddComponent<Image>();
            menuItemImage.color = styleSettings.menuItemColor;
            menuItemRect.sizeDelta = styleSettings.menuItemSize;

            int index = i; // Capture the current index for the delegate invocation

            if (itemDelegates.Count > i && itemDelegates[i] != null)
            {
                menuItemButton.onClick.AddListener(() => itemDelegates[index].Invoke(index));
            }
            else if (allItemsDelegate != null)
            {
                menuItemButton.onClick.AddListener(() => allItemsDelegate.Invoke(index));
            }

            menuItems.Add(menuItemButton);
        }
    }

    public void ToggleMenu()
    {
        if (isOpen)
        {
            CloseMenu();
        }
        else
        {
            OpenMenu();
        }
    }

    private void OpenMenu()
    {
        isOpen = true;
        for (int i = 0; i < menuItems.Count; i++)
        {
            Button menuItemButton = menuItems[i];
            Image menuItemImage = menuItemButton.GetComponent<Image>();
            Color originalColor = menuItemImage.color;
            Color targetColor = originalColor;

            menuItemButton.gameObject.SetActive(true);
            LeanTween.color(menuItemImage.rectTransform, targetColor, animationDuration)
                .setEase(LeanTweenType.easeOutBack)
                .setOnComplete(() => menuItemImage.color = originalColor);
        }
    }

    private void CloseMenu()
    {
        isOpen = false;
        for (int i = 0; i < menuItems.Count; i++)
        {
            Button menuItemButton = menuItems[i];
            Image menuItemImage = menuItemButton.GetComponent<Image>();
            Color originalColor = menuItemImage.color;
            Color targetColor = Color.clear;

            LeanTween.color(menuItemImage.rectTransform, targetColor, animationDuration)
                .setEase(LeanTweenType.easeInBack)
                .setOnComplete(() =>
                {
                    menuItemImage.color = originalColor;
                    menuItemButton.gameObject.SetActive(false);
                });
        }
    }
}
