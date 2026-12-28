using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreBoardPlayerName : MonoBehaviour
{
    public Text PlayerNametxt;
    public bool isP1Name;

    // Start is called before the first frame update
    void Update()
    {
        if (isP1Name)
        {
            PlayerNametxt.text = GameStart.P1Name;
        }
        else
        {
            PlayerNametxt.text = GameStart.P2Name;
        }
    }
}
