using UnityEngine;

[CreateAssetMenu(fileName = "RadialMenuStyleSettings", menuName = "UI/Radial Menu Style Settings")]
public class RadialMenuStyleSettings : ScriptableObject
{
    [Header("Background")]
    public Color backgroundColor = Color.clear;

    [Header("Menu Items")]
    public Color menuItemColor = Color.white;
    public Vector2 menuItemSize = new Vector2(80f, 40f);
}
