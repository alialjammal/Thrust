using ModTool;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RadialMenu : MonoBehaviour
{
    public Color backgroundColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
    public float radius = 100f;

    public RadialMenuButtonPreset buttonPreset;
    public Dictionary<Mod, ModItem> modItems;

    private List<RadialButton> buttons;
    private bool isMenuOpen = false;

    private void Start()
    {
        buttons = new List<RadialButton>();
        SetMenuVisibility(false);
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            isMenuOpen = !isMenuOpen;
            SetMenuVisibility(isMenuOpen);
        }
    }

    private void SetMenuVisibility(bool visible)
    {
        gameObject.SetActive(visible);
        if (visible)
        {
            LoadModButtons();
        }
        else
        {
            UnloadModButtons();
        }
    }

    private void LoadModButtons()
    {
        buttons.Clear();

        int modCount = modItems.Count;
        float angleIncrement = 360f / modCount;
        float currentAngle = 0f;

        foreach (KeyValuePair<Mod, ModItem> kvp in modItems)
        {
            GameObject buttonObj = new GameObject("RadialButton", typeof(RectTransform), typeof(Button), typeof(RadialButton));
            buttonObj.transform.SetParent(transform);

            RadialButton button = buttonObj.GetComponent<RadialButton>();
            button.SetData(buttonPreset);
            button.transform.localPosition = GetButtonPosition(currentAngle);
            button.OnClick += () => kvp.Value.mod.Load();

            buttons.Add(button);

            currentAngle += angleIncrement;
        }
    }

    private Vector2 GetButtonPosition(float angle)
    {
        float radian = Mathf.Deg2Rad * angle;
        return new Vector2(Mathf.Cos(radian), Mathf.Sin(radian)) * radius;
    }

    private void UnloadModButtons()
    {
        foreach (RadialButton button in buttons)
        {
            Destroy(button.gameObject);
        }
        buttons.Clear();
    }
}
