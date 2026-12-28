using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopRollButton : MonoBehaviour
{
    public static void StopRoll()
    {
        if(Logic.RollCount != 0 && Logic.RollCount != 3)
        {
            Logic.RollCount = 3;
        }
    }
}
