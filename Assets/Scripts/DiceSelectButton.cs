using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class DiceSelectButton : MonoBehaviour
{

    [SerializeField]
    int DiceNum;
    [SerializeField]
    bool isSelected;

    public void IPointerDownHandler()
    {

        int i = 0;

        while (i <= 4)
        {
            if (DiceNum == i)
            {
                if (isSelected && Logic.SelectedDice[i] != 7)
                {
                    Logic.UnselectedDice[i] = Logic.SelectedDice[i];
                    Logic.SelectedDice[i] = 7;
                }
                else if (Logic.UnselectedDice[i] != 7)
                {
                    Logic.SelectedDice[i] = Logic.UnselectedDice[i];
                    Logic.UnselectedDice[i] = 7;
                }

                break;

            }

            i++;
        }
    }
    

}
