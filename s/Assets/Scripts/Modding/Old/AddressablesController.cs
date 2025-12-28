using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
//using UnityEditor.AddressableAssets;
//using UnityEditor.AddressableAssets.Build;
//using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

public class AddressablesController : MonoBehaviour
{
    /*
    [SerializeField]
    AddressablesControllerScriptableObject adConSO;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void ExportWindows()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows);
        EditorUserBuildSettings.selectedStandaloneTarget = BuildTarget.StandaloneWindows64;
        BuildAddressable();
    }

    void ExportMac()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX);
        EditorUserBuildSettings.selectedStandaloneTarget = BuildTarget.StandaloneOSX;
        BuildAddressable();
    }

    void ExportLinux()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64);
        EditorUserBuildSettings.selectedStandaloneTarget = BuildTarget.StandaloneOSX;
        BuildAddressable();
    }

    void ExportAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        EditorUserBuildSettings.selectedStandaloneTarget = BuildTarget.Android;
        BuildAddressable();
    }



    private void BuildAddressable(object obj = null)
    {
        if (Directory.Exists(Application.persistentDataPath + "/Export/" + FormatPath(adConSO.characterName) + "/" + EditorUserBuildSettings.selectedStandaloneTarget))
            DeleteFolder(Application.persistentDataPath + "/Export/" + FormatPath(adConSO.characterName) + "/" + EditorUserBuildSettings.selectedStandaloneTarget);
        var group = AddressableAssetSettingsDefaultObject.Settings.FindGroup("Default Local Group");
        var guid = AssetDatabase.AssetPathToGUID(adConSO.gUID);
        if (group == null || guid == null)
            return;

        foreach (AddressableAssetEntry entry in group.entries.ToList())
            group.RemoveAssetEntry(entry);

        var e = AddressableAssetSettingsDefaultObject.Settings.CreateOrMoveEntry(guid, group, false, false);
        var entriesAdded = new List<AddressableAssetEntry> { e };
        e.SetLabel("Character", true, true, false);

        group.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entriesAdded, false, true);
        AddressableAssetSettingsDefaultObject.Settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryMoved, entriesAdded, true, false);

        AddressableAssetSettingsDefaultObject.Settings.profileSettings.SetValue(
            AddressableAssetSettingsDefaultObject.Settings.activeProfileId,
            "Local.LoadPath",
            "{LOCAL_MOD_PATH}"
        );

        AddressableAssetSettingsDefaultObject.Settings.profileSettings.SetValue(
            AddressableAssetSettingsDefaultObject.Settings.activeProfileId,
            "Local.BuildPath",
            Application.persistentDataPath + "/Export/" + FormatPath(adConSO.characterName) + "/" + EditorUserBuildSettings.selectedStandaloneTarget
        );

        AddressableAssetSettings.CleanPlayerContent(AddressableAssetSettingsDefaultObject.Settings.ActivePlayerDataBuilder);
        AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
    }



    private void DeleteFolder(string path)
    {
        if (!Directory.Exists(path))
            return;
        FileUtil.DeleteFileOrDirectory(path);
    }

    private void CreateFolder(string path)
    {
        Directory.CreateDirectory(path);
    }

    private string FormatPath(string path)
    {
        return path.Replace(" ", "").Replace(@"\", "/");
    }
    */
}
