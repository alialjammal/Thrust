using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MasterUIManager : MonoBehaviour
{
    public bool ClipBoardOut = false;
    public GameObject modUI;
    // Start is called before the first frame update
    void Start()
    {
        modUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha9) && ClipBoardOut == false)
        {
            modUI.SetActive(true);
            ClipBoardOut = true;
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Alpha9) && ClipBoardOut == true)
            {
                modUI.SetActive(false);
                ClipBoardOut = false;
            }
        }
    }
}
