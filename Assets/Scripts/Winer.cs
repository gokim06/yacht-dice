using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Winer : MonoBehaviour
{
    public Text WinerTxt;
    // Start is called before the first frame update
    void Start()
    {
        if(PlayerScore.P1TotalScore == PlayerScore.P2TotalScore)
        {
            WinerTxt.text = "公铰何";
        }else if(PlayerScore.P1TotalScore > PlayerScore.P2TotalScore)
        {
            WinerTxt.text = GameStart.P1Name + " 铰府";
        }
        else
        {
            WinerTxt.text = GameStart.P2Name + " 铰府";
        }
    }
}
