using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MxM;

[CreateAssetMenu(fileName = "AnimationPack", menuName = "CloseVoid/AnimationPack")]
public class AnimPackScriptableObject : ScriptableObject
{

    // List of animation info such as MxM anim data, personality type
    [SerializeField]
    public AnimationPack[] animationPacks;

    public AnimPackScriptableObject(AnimationPack[] animationPacks)
    {
        this.animationPacks = animationPacks;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }


    [System.Serializable]
    public class AnimationPack
    {
        public string name;
        public string personalityType;
        public MxMAnimData animData;


        public AnimationPack(string name, string personalityType, MxMAnimData animData)
        {
            this.name = name;
            this.personalityType = personalityType;
            this.animData = animData;

        }
    }
}
