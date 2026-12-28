using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreTypesBoard : MonoBehaviour
{
    [SerializeField]
    GameObject ScoreTypeBoard;
    public void ActiveBoard()
    {
        ScoreTypeBoard.SetActive(true);
    }

    public void DisableBoard()
    {
        ScoreTypeBoard.SetActive(false);
    }
}
