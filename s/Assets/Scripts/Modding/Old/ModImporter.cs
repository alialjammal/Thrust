using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using System.Linq;
using ModTool;
using System.IO;
using UnityEditor;

public class ModImporter : MonoBehaviour
{
    public ModDetectorUi modDetectorUi;
    public VariableAssignment varAssignment;

    public string modDirText;
    public string modListText;
    public string[] mod_files;

    [SerializeField]
    private string path;

    public Transform menuContentPanel;
    public ModItem modItemPrefab;
    public Button loadButton;

    internal Dictionary<Mod, ModItem> modItems;
    private bool isLoaded;
    
    RadialMenuController radialMenuController;

    //public delegate void LoadButton(int value);

    void Start()
    {
        if (path == "none")
        {
            path = EditorUtility.OpenFolderPanel("Select Directory", "", "");
        }

        radialMenuController = gameObject.GetComponent<RadialMenuController>();

        modItems = new Dictionary<Mod, ModItem>();

        ModManager.ModFound += OnModFound;
        ModManager.ModRemoved += OnModRemoved;
        ModManager.ModLoaded += OnModLoaded;
        ModManager.ModUnloaded += OnModUnloaded;

        ModManager.Refresh();
        ModManager.AddSearchDirectory(path);

        StartCoroutine(AutoRefresh(2));

        Application.runInBackground = true;
    }

    private void OnModFound(Mod mod)
    {
        ModItem modItem = Instantiate(modItemPrefab, menuContentPanel);
        modItem.Initialize(mod);
        modItem.SetToggleInteractable(!isLoaded);
        //radialMenuController.CreateMenuItems(() => LoadButton()); // Trigger LoadButton when the mod item is clicked
        modItems.Add(mod, modItem);
    }

    private void OnModRemoved(Mod mod)
    {
        ModItem modItem;
        if (modItems.TryGetValue(mod, out modItem))
        {
            modItems.Remove(mod);
            Destroy(modItem.gameObject);
        }
    }

    private void SetTogglesInteractable(bool interactable)
    {
        foreach (ModItem item in modItems.Values)
        {
            item.SetToggleInteractable(interactable);
        }
    }

    public void LoadButton()
    {
        if (isLoaded)
        {
            Unload();
        }
        else
        {
            Load();
        }
    }

    IEnumerator AutoRefresh(float seconds)
    {
        while (true)
        {
            ModManager.Refresh();
            yield return new WaitForSeconds(seconds);
        }
    }

    private void Load()
    {
        foreach (Mod mod in modItems.Keys)
        {
            if (mod.isEnabled)
                mod.Load();
        }

        SetTogglesInteractable(false);

        loadButton.GetComponentInChildren<Text>().text = "U N L O A D";

        isLoaded = true;
    }

    private void Unload()
    {
        foreach (Mod mod in modItems.Keys)
        {
            mod.Unload();
        }

        SetTogglesInteractable(true);

        loadButton.GetComponentInChildren<Text>().text = "L O A D";

        isLoaded = false;
    }

    private void OnModLoaded(Mod mod)
    {
        Debug.Log("Loaded Mod: " + mod.name);
        ModLoadingActions(mod);
    }

    private void OnModUnloaded(Mod mod)
    {
        Debug.Log("Unloaded Mod: " + mod.name);
    }

    static void ModLoadingActions(Mod mod)
    {
        ModScene scene = mod.scenes.FirstOrDefault();

        if (scene != null)
            scene.Load();
    }
}
