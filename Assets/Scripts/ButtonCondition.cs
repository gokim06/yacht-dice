using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonCondition : MonoBehaviour
{
    public static int DiceNum;
    public static bool isSelected;

    public void Selected()
    {
        isSelected = true;
    }

    public void Unselected()
    {
        isSelected = false;
    }

    public void Dicenum0()
    {
        DiceNum = 0;
    }
    public void Dicenum1()
    {
        DiceNum = 1;
    }
    public void Dicenum2()
    {
        DiceNum = 2;
    }
    public void Dicenum3()
    {
        DiceNum = 3;
    }
    public void Dicenum4()
    {
        DiceNum = 4;
    }
}
