using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScore : MonoBehaviour, IPointerClickHandler
{
    Color SelectedColor;
    string SelectedColor_code;
    public int ScoreType;
    public Text ScoreTxt;
    bool isSelected;
    public bool isP1Score;
    public static int P1TotalScore, P2TotalScore, P1TotalSelectedNum, P2TotalSelectedNum;
    int OwnScore, SelectedNum;

    // Start is called before the first frame update
    void Start()
    {
        SelectedColor_code = "#000000";
        isSelected = false;
        OwnScore = SelectedNum = P1TotalSelectedNum = P2TotalSelectedNum = 0;
        P1TotalScore = P2TotalScore = 0;
    }

    // Update is called once per frame
    void Update()
    {    
        if(ScoreType == 13)
        {
            if(isP1Score)
            {
                ScoreTxt.text = P1TotalSelectedNum.ToString() + "/63";
            }
            else
            {
                ScoreTxt.text = P2TotalSelectedNum.ToString() + "/63";
            }
        }

        //Bonus
        if (ScoreType == 15)
        {
            if (isP1Score)
            {
                if (P1TotalSelectedNum >= 63)
                {
                    ScoreTxt.text = "35";
                    P1TotalScore += 35;
                    gameObject.GetComponent<PlayerScore>().enabled = false;
                }
                else
                {
                    ScoreTxt.text = " ";
                }
            }
            else
            {
                if (P2TotalSelectedNum >= 63)
                {
                    ScoreTxt.text = "35";
                    P2TotalScore += 35;
                    gameObject.GetComponent<PlayerScore>().enabled = false;
                }
                else
                {
                    ScoreTxt.text = " ";
                }
            }
        }
        

        if(Logic.RollCount == 3 && isSelected == false && ((isP1Score && Logic.isP1Turn) || (isP1Score == false && Logic.isP1Turn == false)))
        {            
            //One
            if (ScoreType == 1)
            {
                ScoreTxt.text = Logic.num1.ToString();
            }

            //Two
            if (ScoreType == 2)
            {
                ScoreTxt.text = (Logic.num2 * 2).ToString();
            }

            //Three
            if (ScoreType == 3)
            {
                ScoreTxt.text = (Logic.num3 * 3).ToString();
            }

            //Four
            if (ScoreType == 4)
            {
                ScoreTxt.text = (Logic.num4 * 4).ToString();
            }

            //Five
            if (ScoreType == 5)
            {
                ScoreTxt.text = (Logic.num5 * 5).ToString();
            }

            //Six
            if (ScoreType == 6)
            {
                ScoreTxt.text = (Logic.num6 * 6).ToString();
            }

            //Four of Kind
            if (ScoreType == 7 && Logic.isFoK)
            {
                ScoreTxt.text = (Logic.num1 + (Logic.num2 * 2) + (Logic.num3 * 3) + (Logic.num4 * 4) + (Logic.num5 * 5) + (Logic.num6 * 6)).ToString();
            }else if(ScoreType == 7 && Logic.isFoK == false)
            {
                ScoreTxt.text = "0";
            }

            //FullHouse
            if (ScoreType == 8 && Logic.isFH)
            {
                ScoreTxt.text = "25";
            }
            else if (ScoreType == 8 && Logic.isFH == false)
            {
                ScoreTxt.text = "0";
            }

            //LargeStraight
            if (ScoreType == 9 && Logic.isLarS)
            {
                ScoreTxt.text = "40";
            }
            else if (ScoreType == 9 && Logic.isLarS == false)
            {
                ScoreTxt.text = "0";
            }

            //LittleStraight
            if (ScoreType == 10 && Logic.isLitS)
            {
                ScoreTxt.text = "30";
            }
            else if (ScoreType == 10 && Logic.isLitS == false)
            {
                ScoreTxt.text = "0";
            }

            //Yacht
            if (ScoreType == 11 && Logic.isYat)
            {
                ScoreTxt.text = "50";
            }
            else if (ScoreType == 11 && Logic.isYat == false)
            {
                ScoreTxt.text = "0";
            }

            //TotalScore            
            if(ScoreType == 12)
            {
                if (isP1Score)
                {
                    ScoreTxt.text = P1TotalScore.ToString();
                }
                else
                {
                    ScoreTxt.text = P2TotalScore.ToString();
                }              
            }

            //Choice
            if(ScoreType == 14)
            {
                ScoreTxt.text = (Logic.num1 + (Logic.num2 * 2) + (Logic.num3 * 3) + (Logic.num4 * 4) + (Logic.num5 * 5) + (Logic.num6 * 6)).ToString();
            }

        }
        else if (ScoreType == 12)
        {
            if (isP1Score)
            {
                ScoreTxt.text = P1TotalScore.ToString();
            }
            else
            {
                ScoreTxt.text = P2TotalScore.ToString();
            }
        }
        else if(ScoreType != 13 && ScoreType != 15)
        {
            ScoreTxt.text = " ";
        }

    }

    //점수 선택
    public void OnPointerClick(PointerEventData eventData)
    {

        if(eventData.button == PointerEventData.InputButton.Left && isSelected == false && ScoreType != 12 && ScoreType != 13 &&ScoreType != 15 && Logic.RollCount == 3 && ((isP1Score && Logic.isP1Turn) || (isP1Score == false && Logic.isP1Turn == false)))
        {
            //One
            if (ScoreType == 1)
            {
                OwnScore += Logic.num1;
                SelectedNum += Logic.num1;                
            }

            //Two
            if (ScoreType == 2)
            {
                OwnScore += (Logic.num2 * 2);
                SelectedNum += (Logic.num2 * 2);
            }

            //Three
            if (ScoreType == 3)
            {
                OwnScore += (Logic.num3 * 3);
                SelectedNum += (Logic.num3 * 3);
            }

            //Four
            if (ScoreType == 4)
            {
                OwnScore = (Logic.num4 * 4);
                SelectedNum += (Logic.num4 * 4);
            }

            //Five
            if (ScoreType == 5)
            {
                OwnScore += (Logic.num5 * 5);
                SelectedNum += (Logic.num5 * 5);
            }

            //Six
            if (ScoreType == 6)
            {
                OwnScore += (Logic.num6 * 6);
                SelectedNum += (Logic.num6 * 6);
            }

            //Four of Kind
            if (ScoreType == 7 && Logic.isFoK)
            {
                OwnScore += (Logic.num1 + (Logic.num2 * 2) + (Logic.num3 * 3) + (Logic.num4 * 4) + (Logic.num5 * 5) + (Logic.num6 * 6));
            }
            else if (Logic.isFoK == false)
            {
                OwnScore += 0;
            }

            //FullHouse
            if (ScoreType == 8 && Logic.isFH)
            {
                OwnScore += 25;
            }
            else if (Logic.isFH == false)
            {
                OwnScore += 0;
            }

            //LargeStraight
            if (ScoreType == 9 && Logic.isLarS)
            {
                OwnScore += 40;
            }
            else if (Logic.isLarS == false)
            {
                OwnScore += 0;
            }

            //LittleStraight
            if (ScoreType == 10 && Logic.isLitS)
            {
                OwnScore += 30;
            }
            else if (Logic.isLitS == false)
            {
                OwnScore += 0;
            }

            //Yacht
            if (ScoreType == 11 && Logic.isYat)
            {
                OwnScore += 50;
            }
            else if (Logic.isYat == false)
            {
                OwnScore += 0;
            }

            if(ScoreType == 14)
            {
                OwnScore += (Logic.num1 + (Logic.num2 * 2) + (Logic.num3 * 3) + (Logic.num4 * 4) + (Logic.num5 * 5) + (Logic.num6 * 6));
            }

            if (isP1Score)
            {
                P1TotalScore += OwnScore;
                P1TotalSelectedNum += SelectedNum;
            }
            else
            {
                P2TotalScore += OwnScore;
                P2TotalSelectedNum += SelectedNum;
            }
            OwnScore = 0;

            isSelected = true;
            if (ColorUtility.TryParseHtmlString(SelectedColor_code, out SelectedColor))
            {
                ScoreTxt.color = SelectedColor;
            }

            if (Logic.isP1Turn && Logic.PresentTurn <= 12)
            {
                Logic.isP1Turn = false;
            }
            else if(Logic.PresentTurn < 12)
            {
                Logic.isP1Turn = true;               
                Logic.PresentTurn++;
            }
            else
            {
                SceneManager.LoadScene("GameEnd");
            }

            Logic.RollCount = 0;
            Logic.DoRoll = false;
            Logic.num1 = Logic.num2 = Logic.num3 = Logic.num4 = Logic.num5 = Logic.num6 = 0;
            Logic.isFoK = Logic.isFH = Logic.isLarS = Logic.isLitS = Logic.isYat = Logic.isPandanFinish = false;
            Logic.SelectedDice[0] = 7;
            Logic.SelectedDice[1] = 7;
            Logic.SelectedDice[2] = 7;
            Logic.SelectedDice[3] = 7;
            Logic.SelectedDice[4] = 7;
            Logic.UnselectedDice[0] = 8;
            Logic.UnselectedDice[1] = 8;
            Logic.UnselectedDice[2] = 8;
            Logic.UnselectedDice[3] = 8;
            Logic.UnselectedDice[4] = 8;
            gameObject.GetComponent<PlayerScore>().enabled = false;
        }
    }
}
