using ModTool;

using ModTool.Shared;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.ShaderData;

public class ModDetector : MonoBehaviour
{
    public ModDetectorUi modDetectorUi;
    public VariableAssignment vAss;

    public string modDirText;
    public string modListText;
    public string[] mod_files;

    [SerializeField]
    private string path;

    public Transform menuContentPanel;
    public ModItem modItemPrefab;

    internal Dictionary<Mod, ModItem> modItems;
    private bool isLoaded;

    RadialMenuController radialMenuController;
    private string currentCharacterTag;
    private string modCharacterTag;

    private void Awake()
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
    #region ModManagerDelegates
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

    private void OnModLoaded(Mod mod)
    {
        Debug.Log("Loaded Mod: " + mod.name);

        // Retrieve the character prefab from the loaded mod
        GameObject characterPrefab = (GameObject)GetCharacterPrefabFromMod(mod).GetAsset("ModCharacter");
        if (characterPrefab != null)
        {
            // Instantiate the character prefab
            LoadCharacterPrefab(characterPrefab);
        }
        else
        {
            Debug.LogError("Character prefab not found in the mod!");
        }
    }

    private void OnModUnloaded(Mod mod)
    {
        // Destroy the current character instance when the mod is unloaded
        Destroy(GameObject.FindWithTag("CurrentCharacter"));
        Debug.Log("Unloaded Mod: " + mod.name);
    }
    #endregion

    IEnumerator AutoRefresh(float seconds)
    {
        while (true)
        {
            ModManager.Refresh();
            yield return new WaitForSeconds(seconds);
        }
    }

    private Mod GetCharacterPrefabFromMod(Mod mod)
    {
        var modCharacters = mod;
        if (modCharacters != null)
        {
            return modCharacters;
        }
        return null; // Character prefab not found in the mod
    }

    private void LoadCharacterPrefab(GameObject characterPrefab)
    {
        GameObject characterInstance = Instantiate(characterPrefab, transform.position, Quaternion.identity);
        characterInstance.tag = currentCharacterTag;

        // Parent the character instance to the CharacterController
        characterInstance.transform.SetParent(transform);

        // Set any necessary references or variables
        vAss.modCharacter = characterInstance;
        vAss.loadChar();
    }

    // Other methods and variables...
}
