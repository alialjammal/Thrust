using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MxM;
using System;
using UnityEngine.SceneManagement;

public class VariableAssignment : MonoBehaviour
{
    public Animator animator;
    public GameObject modCharacter;

    public Transform charTransform;

    public string modName;

    public string currentChar = "C98876540876";

    // Start is called before the first frame update
    void Start()
    {
        //charAnimator = gameObject.GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (currentChar != modName)
        {
            
        }
        //charTransform = modCharacter.transform;
    */


    }


    public void loadChar()
    {
        //StartCoroutine(charWait(1));

        //currentChar = modName;
    }

    IEnumerator charWait(float seconds)
    {

        animator = gameObject.GetComponent<Animator>();

        animator.enabled = false;
        StartCoroutine(animatorWait(1f));
        
        /*
        modCharacter = GameObject.FindWithTag("CurrentCharacter");

        //modCharacter = gameObject.GetComponentInChildren<Animator>().gameObject;

        animator = modCharacter.GetComponent<Animator>();
        this.GetComponent<Animator>().runtimeAnimatorController = animator.runtimeAnimatorController;
        ;
        */

        yield return null;
    }

    private IEnumerator animatorWait(float seconds)
    {
        animator.enabled = true;
        yield return null;
    }

}