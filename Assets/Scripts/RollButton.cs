using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollButton : MonoBehaviour
{
    public static void OnClick()
    {
        if (Logic.RollCount < 3 && Logic.DoRoll == false)
        {
            Logic.DoRoll = true;
        }
    }

}
