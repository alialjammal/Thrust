using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SimpleFileBrowser;
using ModTool;

[CreateAssetMenu (fileName = "ModMenuSettings", menuName = "CloseVoid/Modding/Menu/ModMenuSetting")] 
public class ModMenuScriptableObject : ScriptableObject
{


    public string path = "none";

    /// <summary>
    /// The prefab for the mod menu item
    /// </summary>
    public ModItem modItemPrefab;

    public UISkin browserSkin;
    public GameObject screenCollider;


    // Start is called before the first frame update
    void Start()
    {
        
    }


}
