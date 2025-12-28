using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static AnimPackScriptableObject;


public class BaseSettings : MonoBehaviour
{
    // get character settings and display fields in the inspector
    public CharacterSettings cS;                 // The character settings

    Animator animator;                      // The animator component of this character

    Animator contAnim;                      // the Animator component of the Character Controller
    public GameObject charController;       // The Character Controller

    public float animatorDeactivation = 0.1f;   // The time it takes for the animator to deactivate [Unity Animator reset]
    public float animatorActivation = 0.1f;     // The time it takes for the animator to activate

    internal voicePacks[] animationPacks;       // The animation packs of the 

    [HideInInspector]
    public AnimPackScriptableObject animPackSO;
    AnimPackScriptableObject.AnimationPack packTMP;

    [HideInInspector]
    public int listIdx = 0;
    //[HideInInspector]
    //public List<string> animTags = tags;


    // Start is called before the first frame update
    void Start()
    {
        if (gameObject.CompareTag("ModCharacter"))
        {
            gameObject.tag = "CurrentCharacter";
            StartCoroutine(ChangeScene(0.1f));
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator ChangeScene(float seconds)
    {
        // Find and Initialize the variables of the character controller
        CharControllerSetup();

        //Get the main Scene
        Scene mainScene = SceneManager.GetSceneAt(0);

        //Move to the main scene
        SceneManager.MoveGameObjectToScene(gameObject, mainScene);

        //Set the Character Controller as the parent
        gameObject.transform.SetParent(charController.transform, false);


        yield return null;


        /*
        while (true)
        {
            //code
            modName = modCharacter.gameObject.GetComponent<BaseSettings>().charName;
            yield return new WaitForSeconds(seconds);
        }
        */
    }


    void CharControllerSetup()
    {
        charController = GameObject.FindWithTag("CharacterController");

        contAnim = charController.GetComponent<Animator>();
        animator = gameObject.GetComponent<Animator>();

        contAnim.avatar = animator.avatar;
        contAnim.Rebind();


        contAnim.enabled = false;

        Invoke(nameof(animatorDisable), animatorDeactivation);
        Invoke(nameof(animatorEnable), animatorActivation);
    }


    void animatorDisable()
    {
        contAnim.enabled = false;
        contAnim.Rebind();
    }

    void animatorEnable()
    {
        contAnim.enabled = true;
    }

    public void GetTags(ref List<string> animTags)
    {

        //retrieve the tags from the naming module an dconvert them to list
        //List<string> tags = new List<string>(personalityTypes.TagNames);

        animTags.Clear();


        // create a new list as long as the animation packs array and copy the name vlaues to it
        List<string> tags = new List<string>(animPackSO.animationPacks.Length);

        tags.Clear();


        //create a for loop to copy the values from animation pack to the tags list
        for (int i = 0; i < animPackSO.animationPacks.Length; i++)
        {
            packTMP = (AnimationPack)animPackSO.animationPacks.GetValue(i);
            Debug.Log(packTMP.personalityType);
            tags.Add(packTMP.personalityType);
        }




        animTags = tags;
    }

}
