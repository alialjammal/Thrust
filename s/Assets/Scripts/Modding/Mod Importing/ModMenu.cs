using ModTool;
using SimpleFileBrowser;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Example mod manager. This menu displays all mods and lets you enable/disable them.
/// </summary>
public class ModMenu : MonoBehaviour
{
    /// <summary>
    /// The content panel where the menu items will be parented
    /// </summary>
    public Transform menuContentPanel;

    /// <summary>
    /// Button that will start loading enabled mods
    /// </summary>
    public Button loadButton;

    /// <summary>
    /// Dictionary linking mod menu items with mods
    /// </summary>
    internal Dictionary<Mod, ModItem> modItems;

    /// <summary>
    /// Are the enabled mods loaded?
    /// </summary>
    private bool isLoaded;

    ModMenuScriptableObject menuSettings;


    public GameObject charController;
    public GameObject modCharacter;
    public VariableAssignment vAss;


    public GameObject screenCollision;


    void Start()
    {
        //menuSettings.path = @"D:\Virtual Roomate\Mods";
        if (menuSettings.path == "none")
        {
            StartCoroutine(ShowLoadDialogCoroutine());
        }


#if UNITY_EDITOR
        //path = EditorUtility.OpenFolderPanel("Select Directory", "", "");
#else
    //YOUROWNCLASS.DisplayDialog("Great!", "You got the pattern right!", "Next Level!");
#endif


        modItems = new Dictionary<Mod, ModItem>();

        //Subscribe to ModManager events for keeping track of found mods
        ModManager.ModFound += OnModFound;
        ModManager.ModRemoved += OnModRemoved;

        //Subscribe to ModManager events to keep track of loaded mods
        ModManager.ModLoaded += OnModLoaded;
        ModManager.ModUnloaded += OnModUnloaded;
        
        //Refresh and look mods in mod search directories
        ModManager.Refresh();

        //Start refreshing ModManager to look for changes every 2 seconds
        StartCoroutine(AutoRefresh(2));

        Application.runInBackground = true;        
    }
   
    private void OnModFound(Mod mod)
    {
        ModItem modItem = Instantiate(menuSettings.modItemPrefab, menuContentPanel);
        modItem.Initialize(mod);
        modItem.SetToggleInteractable(!isLoaded);
        modItems.Add(mod, modItem);
    }


    IEnumerator ShowLoadDialogCoroutine()
    {
        //screenCollision = Instantiate(screenCollider, new Vector3(0, 0, 0), Quaternion.identity);
        FileBrowser.Skin = menuSettings.browserSkin;
        // Show a load file dialog and wait for a response from user
        // Load file/folder: both, Allow multiple selection: true
        // Initial path: default (Documents), Initial filename: empty
        // Title: "Load File", Submit button text: "Load"
        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.Folders, true, Application.dataPath, null, "Select Mods Folder", "Select");

        // Dialog is closed
        // Print whether the user has selected some files/folders or cancelled the operation (FileBrowser.Success)
        Debug.Log(FileBrowser.Success);

        if (FileBrowser.Success)
        {
            Destroy(menuSettings.screenCollider.gameObject);
            // Print paths of the selected files (FileBrowser.Result) (null, if FileBrowser.Success is false)
            Debug.Log(FileBrowser.Result);
            menuSettings.path = FileBrowser.Result[0];
        }
        
    }


    private void OnModRemoved(Mod mod)
    {
        ModItem modItem;

        if(modItems.TryGetValue(mod, out modItem))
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

    /// <summary>
    /// Toggle load or unload all enabled mods.
    /// </summary>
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
        while(true)
        {
            ModManager.Refresh();
            yield return new WaitForSeconds(seconds);
        }
    }

    private void Load()
    {
        //load mods
        foreach (Mod mod in modItems.Keys)
        {
            if(mod.isEnabled)
                mod.Load();
        }

        SetTogglesInteractable(false);

        loadButton.GetComponentInChildren<Text>().text = "U N L O A D";

        isLoaded = true;
    }

    private void Unload()
    {   
        //unload all mods - this will unload their scenes and destroy any associated objects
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


        
        //load first scene (if present) when a mod is loaded
        ModScene scene = mod.scenes.FirstOrDefault();
        //Scene charScene = (Scene)scene.scene;
        if (scene != null) { 
            scene.Load();
            }
        ModLoadingSequence(mod);
    }

    private void OnModUnloaded(Mod mod)
    {
        GameObject.Destroy(GameObject.FindWithTag("CurrentCharacter"));
        Debug.Log("Unloaded Mod: " + mod.name);
    }


    private void ModLoadingSequence(Mod mod)
    {
        charController = GameObject.FindWithTag("CharacterController");
        vAss = charController.GetComponent<VariableAssignment>();
        //vAss.animator = charController.GetComponent<Animator>();


        modCharacter = GameObject.FindWithTag("ModCharacter");


        vAss.modCharacter = modCharacter;

        vAss.loadChar();

        if (GameObject.FindWithTag("CurrentCharacter"))
        {
            GameObject.Destroy(GameObject.FindWithTag("CurrentCharacter"));
        }







        //ObjectManager.Instantiate(modCharacter, mod.modInfo.name);
    }


}