using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

[CustomEditor(typeof(DropDown))]
public class DropdownEditor : Editor
{

    // List of Motion Personality Tags
    public List<string> animList;

    //find the mod character object and get the personality type
    public GameObject modCharacter;

    //find the baseSettings script
    public BaseSettings baseSettings;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        DropDown script = (DropDown)target;

        //GUIContent arrayLabel = new GUIContent("MyArray");
        //script.arrayIdx = EditorGUILayout.Popup(arrayLabel, script.arrayIdx, script.MyArray);


        //find modCharacter from ModCharacter object tag in the scene
        modCharacter = GameObject.FindGameObjectWithTag("ModCharacter");

        //find the baseSettings script from modcharacter object
        baseSettings = modCharacter.GetComponent<BaseSettings>();


        script.GetTags(ref animList);

        GUIContent arrayList = new GUIContent("Personality Type");
        script.listIdx = EditorGUILayout.Popup(arrayList, script.listIdx, animList .ToArray());

        baseSettings.cS.personlityType = animList[script.listIdx];

    }
}