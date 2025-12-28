using UnityEngine;
using UnityEngine.UI;

public class RadialButton : MonoBehaviour
{
    public Image buttonImage;
    public Image iconImage;
    public Text labelText;

    public RadialMenuButtonPreset preset;

    public System.Action OnClick;

    public void SetData(RadialMenuButtonPreset buttonPreset)
    {
        preset = buttonPreset;

        // Set button icon
        if (iconImage != null)
            iconImage.sprite = preset?.icon;

        // Set button label text
        if (labelText != null)
        {
            labelText.text = preset?.labelText;
            labelText.fontSize = preset?.fontSize ?? 20;
        }

        UpdateColor(preset?.normalColor ?? Color.white);
    }

    public void OnButtonClicked()
    {
        OnClick?.Invoke();
    }

    public void OnPointerEnter()
    {
        UpdateColor(preset?.highlightColor ?? Color.white);
    }

    public void OnPointerExit()
    {
        UpdateColor(preset?.normalColor ?? Color.white);
    }

    private void UpdateColor(Color color)
    {
        if (buttonImage != null)
            buttonImage.color = color;
    }
}
