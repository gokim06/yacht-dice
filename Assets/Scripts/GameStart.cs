using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    public InputField P1NameInput, P2NameInput;
    public static string P1Name, P2Name;
    public GameObject StartButton, P1NameInputWindow, P2NameInputWindow;
    public Text P1NameGuide, P2NameGuide;

    public void GoP1NameWindow()
    {
        P1NameInputWindow.SetActive(true);
        StartButton.SetActive(false);
    }
    public void InputP1Name()
    {
        P1Name = P1NameInput.text;
        if(P1Name.Length <= 0)
        {
            P1NameGuide.text = "한글자 이상 입력해주세요";
        }else
        {
            P1NameInputWindow.SetActive(false);
            P2NameInputWindow.SetActive(true);
            P1NameGuide.text = "플레이어1의 이름을 입력해주세요";
        }
    }
    public void InputP2Name()
    {
        P2Name = P2NameInput.text;
        if (P2Name.Length <= 0)
        {
            P2NameGuide.text = "한글자 이상 입력해주세요";
        }
        else if (P2Name == P1Name)
        {
            P2NameGuide.text = "중복된 이름입니다 다시 입력하세요";
        }
        else
        {
            P2NameInputWindow.SetActive(false);
            SceneManager.LoadScene("Tutorial");
            P2NameGuide.text = "플레이어2의 이름을 입력해주세요";
        }
    }
}
