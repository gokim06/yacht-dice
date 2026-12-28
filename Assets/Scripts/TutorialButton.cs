using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialButton : MonoBehaviour
{
    public static int TutorialNum;
    // Start is called before the first frame update
    void Start()
    {
        TutorialNum = 1;
    }

    // Update is called once per frame
    public void NextTutorial()
    {
        if (TutorialNum == 9)
        {
            SceneManager.LoadScene("MainGame");
        }
        else
        {
            TutorialNum++;
        }
    }
}
