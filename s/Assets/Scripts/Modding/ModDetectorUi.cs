using UnityEngine;
using UnityEngine.UI;

public class ModDetectorUi : MonoBehaviour
{
    public ModImporter modDetector;

    public Text modDirText;
    public Text modListText;

    void Update()
    {
        // Create a list of mods with checkboxes
        string mod_list = "";
        foreach (string file in modDetector.mod_files)
        {
            mod_list += "<input type=\"checkbox\"> " + file + "\n";
        }
        modListText.text = mod_list;
    }



    public GameObject prefab;

    void SetParent()
    {
        GameObject loadedPrefab = Instantiate(prefab);
        loadedPrefab.transform.SetParent(this.transform);
    }
}


