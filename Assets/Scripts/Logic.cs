using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using UnityEngine;


public class Logic : MonoBehaviour
{
    //변수 선언
    public static int RollCount, PresentTurn, num1, num2, num3, num4, num5, num6;
    public static bool DoRoll, isP1Turn, isPandanFinish, isGameEnd, isFoK, isFH, isLarS, isLitS, isYat;
    public static int[] SelectedDice = { 7, 7, 7, 7, 7 };
    public static int[] UnselectedDice = {8,8,8,8,8};
    int i;




    // Start is called before the first frame update
    void Start()
    {
        //초기값 설정
        RollCount = 0;
        DoRoll = false;
        isP1Turn = true;
        num1 = num2 = num3 = num4 = num5 = num6 = 0;
        isFoK = isFH = isLarS = isLitS = isYat = false;
        PresentTurn = 1;
        isPandanFinish = isGameEnd = false;
    }

    


    // Update is called once per frame
    void Update()
    {
        if (RollCount == 3)
        {
            int i = 0;

            while (i <= 4)
            {
                if (UnselectedDice[i] != 7)
                {
                    int n = 0;

                    while (n <= 4)
                    {
                        if (SelectedDice[n] == 7)
                        {
                            SelectedDice[n] = UnselectedDice[i];
                            UnselectedDice[i] = 7;
                            Array.Sort(SelectedDice);
                            break;
                        }
                        n++;
                    }
                }
                i++;
            }
        }

        if (RollCount >= 3 && isPandanFinish == false)
        {
            isPandanFinish = true;
            //1,2,3,4,5,6의 개수 판단
            i = 0;
            while (i < 5)
            {
                if (SelectedDice[i] == 1)
                {
                    num1++;
                }
                else if (SelectedDice[i] == 2)
                {
                    num2++;
                }
                else if (SelectedDice[i] == 3)
                {
                    num3++;
                }
                else if (SelectedDice[i] == 4)
                {
                    num4++;
                }
                else if (SelectedDice[i] == 5)
                {
                    num5++;
                }
                else if (SelectedDice[i] == 6)
                {
                    num6++;
                }
                i++;
            }


            //Four of Kind 판단
            if (num1 >= 4 || num2 >= 4 || num3 >= 4 || num4 >= 4 || num5 >= 4 || num6 >= 4)
            {
                isFoK = true;
            }

            //Full House 판단
            if ((SelectedDice[0] == SelectedDice[1] && SelectedDice[1] == SelectedDice[2] && SelectedDice[2] != SelectedDice[3] && SelectedDice[3] == SelectedDice[4]) || (SelectedDice[2] == SelectedDice[3] && SelectedDice[3] == SelectedDice[4] && SelectedDice[1] != SelectedDice[2] && SelectedDice[1] == SelectedDice[0]))
            {
                isFH = true;
            }

            //Large, Little Straight 판단
            if (num3 >= 1 && num4 >= 1)
            {
                if (num2 >= 1 && num5 >= 1)
                {
                    if (num1 >= 1 || num6 >= 1)
                    {
                        isLarS = true;
                        isLitS = true;
                    }
                    else
                    {
                        isLitS = true;
                    }
                }
                else if ((num1 >= 1 && num2 >= 1) || (num5 >= 1 && num6 >= 1))
                {
                    isLitS = true;
                }
            }

            //Yatch 판단
            if (num1 == 5 || num2 == 5 || num3 == 5 || num4 == 5 || num5 == 5 || num6 == 5)
            {
                isYat = true;
            }

            isPandanFinish = true;
        }

        if(DoRoll == true)        
        {
            if(UnselectedDice[1] == 7 && UnselectedDice[2] == 7 && UnselectedDice[3] == 7 && UnselectedDice[4] == 7 && UnselectedDice[0] == 7)
            {
                DoRoll = false;
            }
            else
            {
                int i = 0;

                while (i <= 4)
                {
                    if (UnselectedDice[i] != 7)
                    {
                        UnselectedDice[i] = UnityEngine.Random.Range(1, 7);
                    }
                    i++;

                }

                DoRoll = false;
                RollCount++;
            }           
        }
       
    }


    public void SelectDice()
    {
        if(RollCount == 0)
        {
            UnselectedDice[0] = 8;
            UnselectedDice[1] = 8;
            UnselectedDice[2] = 8;
            UnselectedDice[3] = 8;
            UnselectedDice[4] = 8;
        }

        if(RollCount != 0 && RollCount != 3)
        {
            int i = 0;

            while (i <= 4)
            {
                if (ButtonCondition.DiceNum == i)
                {
                    if (ButtonCondition.isSelected && SelectedDice[i] != 7)
                    {
                        int n = 0;

                        while (n <= 4)
                        {
                            if (UnselectedDice[n] == 7)
                            {
                                UnselectedDice[n] = SelectedDice[i];
                                SelectedDice[i] = 7;
                                Array.Sort(SelectedDice);
                                break;
                            }
                            n++;
                        }
                        
                    }
                    else if (ButtonCondition.isSelected == false && UnselectedDice[i] != 7)
                    {
                        int n = 0;

                        while (n <= 4)
                        {
                            if (SelectedDice[n] == 7)
                            {
                                SelectedDice[n] = UnselectedDice[i];
                                UnselectedDice[i] = 7;
                                Array.Sort(SelectedDice);
                                break;
                            }
                            n++;
                        }
                    }

                    break;

                }

                i++;
            }
        }
        
    }

    
}
