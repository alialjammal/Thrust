using UnityEngine;

[CreateAssetMenu(fileName = "RadialMenuButtonPreset", menuName = "Radial Menu/Button Preset")]
public class RadialMenuButtonPreset : ScriptableObject
{
    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;
    public Sprite icon;
    public string labelText;
    public int fontSize = 20;
}
