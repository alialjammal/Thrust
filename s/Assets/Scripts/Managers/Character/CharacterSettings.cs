using MxMEditor;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Character", menuName = "CloseVoid/Character Setup")]
public class CharacterSettings : ScriptableObject
{

    public string charName;                 // The actual character name
    public GameObject modCharacter;         // The character prefab

    //[HideInInspector]
    [SerializeField]
    public string personlityType;         // The character personality for animation pack

    public voicePacks[] voicePacks;       // The animation packs of the character
    public AnimPackScriptableObject animPackSO;

}

[System.Serializable]
public class voicePacks                  // The animation packs of the character
{
    public string name;
    //public AnimationClip animationClip;
    public AudioClip voiceClip;

    // Subtitles of the voice clip
    public string Subtitles;
}
