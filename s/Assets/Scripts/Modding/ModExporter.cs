using UnityEngine;
using UnityEditor;


public class ModExporter : MonoBehaviour
{
    // Path to the prefab 
    public string prefabPath;
}
/*
    // Function to detect and export prefab 
    public void ExportPrefab()
    {
        // Get the prefab from the asset folder 
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        // Check if the prefab is valid 
        if (prefab != null)
        {
            // Get prefab components 
//            var components = GetComponentsInPrefabs<Component>(new List<Component>());

            // Export the prefab as a mod 
//            ModTool.ExportMod(components, prefab);
        }
    }
}

/*
 * using UnityEngine;
using UnityEditor;

[CreateAssetMenu(menuName = "Modding/Export Setup/MyScriptableObject")] 
public class MyScriptableObject : ScriptableObject 
{ 
    // Path to the prefab 
    public string prefabPath; 

    // Function to detect and export prefab 
    public void ExportPrefab() 
    { 
        // Get the prefab from the asset folder 
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath); 

        // Check if the prefab is valid 
        if (prefab != null) 
        { 
            // Get prefab components 
            List<Component> components = prefab.GetComponents<Component>().ToList(); 

            // Export the prefab as a mod 
            ModTool.ExportMod(components, prefab); 
        } 
    } 

    // Detect path from dragging and dropping prefab
    private void OnValidate() 
    { 
        // Detect path from dragging and dropping prefab 
        prefabPath = AssetDatabase.GetAssetPath(this); 
    } 
} 
*/