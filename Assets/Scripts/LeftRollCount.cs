using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LeftRollCount : MonoBehaviour
{
    [SerializeField]
    Text LeftRollCountTxt;

    // Update is called once per frame
    void Update()
    {
        LeftRollCountTxt.text = (3 - Logic.RollCount).ToString() + " Left";
    }
}
