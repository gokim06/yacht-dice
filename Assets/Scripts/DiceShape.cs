using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

public class DiceShape : MonoBehaviour
{
    public Sprite[] DiceShapes = new Sprite[7];
    [SerializeField]
    public int DiceNum;
    public bool isSelected;

    SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Logic.RollCount == 0 && isSelected == false)
        {
            spriteRenderer.sprite = DiceShapes[6];
        }
        else
        {
            int i = 0;
            while (i < 5)
            {
                if (DiceNum == i)
                {
                    DecisionDiceShape(i, isSelected);
                }
                i++;
            }
        }       

    }

    void DecisionDiceShape(int input, bool isSelected)
    {
        int i = 1;

        if(isSelected == true) {
            while (i < 8)
            {
                if (Logic.SelectedDice[input] == i)
                {
                    spriteRenderer.sprite = DiceShapes[i - 1];
                }

                i++;
            }
        }
        else
        {
            while (i < 8)
            {
                if (Logic.UnselectedDice[input] == i)
                {
                    spriteRenderer.sprite = DiceShapes[i - 1];
                }

                i++;
            }
        }

    }
}
