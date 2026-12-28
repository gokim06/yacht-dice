using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PresentTurnText : MonoBehaviour
{
    public Text PresentTurnTxt;
    string PresentTurn;

    void Update()
    {
        PresentTurn = Logic.PresentTurn.ToString();
        PresentTurnTxt.text = PresentTurn + "/12";
    }
}
