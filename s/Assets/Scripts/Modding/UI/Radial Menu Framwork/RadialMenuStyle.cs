using UnityEngine;

[CreateAssetMenu(fileName = "RadialMenuStyle", menuName = "Custom/Radial Menu Style")]
public class RadialMenuStyle : ScriptableObject
{
    [Header("Colors")]
    [SerializeField] private Color32 normalColor = new Color32(192, 192, 192, 255);
    [SerializeField] private Color32 highlightColor = new Color32(255, 255, 255, 255);
    [SerializeField] private Color32 backgroundColor = new Color32(40, 40, 40, 255);

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.3f;
    [SerializeField] private float animationSpeed = 1f;

    public Color32 NormalColor { get { return normalColor; } }
    public Color32 HighlightColor { get { return highlightColor; } }
    public Color32 BackgroundColor { get { return backgroundColor; } }
    public float AnimationDuration { get { return animationDuration; } }
    public float AnimationSpeed { get { return animationSpeed; } }
}
