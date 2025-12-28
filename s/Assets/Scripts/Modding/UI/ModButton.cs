using ModTool;
using UnityEngine;
using UnityEngine.UI;

public class ModButton : MonoBehaviour
{
    public Color highlightColor = Color.white;
    public Mod mod;

    private Text buttonText;
    private Image buttonImage;

    private bool isHighlighted = false;
    [SerializeField]
    private string placeholderText;

    private void Awake()
    {
        // Get the Image component if it exists
        buttonImage = GetComponent<Image>();

        // Get the Text component if it exists
        buttonText = GetComponent<Text>();

        // Add click listener
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);

        // Create a new Text component if buttonText is null
        if (buttonText == null)
        {
            buttonText = gameObject.AddComponent<Text>();
        }

        // Update the button text
        UpdateButtonText();
    }



    public void SetText(string text)
    {
        if (buttonText != null)
        {
            buttonText.text = text;
        }
    }

    private void OnClick()
    {
        // Load the mod when clicked
        if (mod != null)
        {
            mod.Load();
        }
    }

    private void Update()
    {
        if (buttonImage != null)
        {
            // Change the button color when highlighted
            if (isHighlighted)
            {
                buttonImage.color = highlightColor;
            }
            else
            {
                buttonImage.color = Color.white;
            }
        }
    }

    public void Highlight(bool highlight)
    {
        isHighlighted = highlight;
    }

    public void UpdateButtonText()
    {
        if (mod != null && buttonText != null)
        {
            buttonText.text = mod.name;
        }
        else if (buttonText != null)
        {
            buttonText.text = placeholderText;
        }
    }
}
