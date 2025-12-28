using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MxM;
using static AnimPackScriptableObject;

public class DropDown : MonoBehaviour
{

    // add MxM tag naming module
    //public MxMEditor.TagNamingModule personalityTypes;



    //public MxMEditor.TagSelection personalityTypes;

    public AnimPackScriptableObject animPackAsset;
    AnimPackScriptableObject.AnimationPack packTMP;


    //public List<string> tags = new List<string>(personalityTypes.;


    [HideInInspector]
    public int arrayIdx = 0;
    [HideInInspector]
    public string[] MyArray = new string[] { "Linsay", "Betty", "Wilma", "Eden" };

    [HideInInspector]
    public int listIdx = 0;
    //[HideInInspector]
    //public List<string> animTags = tags;

    public void GetTags(ref List <string> animTags)
    {

        //retrieve the tags from the naming module an dconvert them to list
        //List<string> tags = new List<string>(personalityTypes.TagNames);

        animTags.Clear();


        // create a new list as long as the animation packs array and copy the name vlaues to it
        List<string> tags = new List<string>(animPackAsset.animationPacks.Length);

        tags.Clear();


        //create a for loop to copy the values from animation pack to the tags list
        for (int i = 0; i < animPackAsset.animationPacks.Length; i++)
        {
            packTMP = (AnimationPack)animPackAsset.animationPacks.GetValue(i);
            Debug.Log(packTMP.personalityType);
            tags.Add(packTMP.personalityType);
        }



        animTags = tags;
        
    }
    //
    //new List<string>(new string[] { "Omar", "Henry", "Leslie", "Chris" })

}