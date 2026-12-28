using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinalScore : MonoBehaviour
{
    public Text FinalScoresTxt;
    // Start is called before the first frame update
    void Start()
    {
        FinalScoresTxt.text = PlayerScore.P1TotalScore.ToString() + " : " + PlayerScore.P2TotalScore.ToString();
    }
}
