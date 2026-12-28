using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerTurnTxt : MonoBehaviour
{
    public Text PresentPlayerTxt;

    // Update is called once per frame
    void Update()
    {
        if (Logic.isP1Turn)
        {
            PresentPlayerTxt.text = GameStart.P1Name + "의 턴";
        }
        else
        {
            PresentPlayerTxt.text = GameStart.P2Name + "의 턴";
        }
        
    }
}
