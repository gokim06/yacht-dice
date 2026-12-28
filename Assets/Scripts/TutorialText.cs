using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialText : MonoBehaviour
{
    [SerializeField]
    Text TutorialTxt;
    string[] TutorialTexts = new string[9];
    // Start is called before the first frame update
    void Start()
    {
        TutorialTexts[0] = "각자의 차례가 시작되면 주사위 굴리기 버튼을 눌러 주사위를 굴리게 됩니다. ";
        TutorialTexts[1] = "주사위는 최대 3번까지 굴릴 수 있으며\n굴릴 때마다 어떤 주사위를 빼고 돌릴지, 어떤 주사위를 포함해서 던질 지 결정할 수 있습니다.";
        TutorialTexts[2] = "주사위 돌리기 기회를 모두 사용하거나 그만돌리기를 누를 경우 점수 선택을 하게 됩니다.";
        TutorialTexts[3] = "점수판에서는 아직 선택되지 않은 칸의 경우 해당 칸들 선택할 경우 얻을 점수를 회색으로 표기하고\n선택된 칸인 경우에는 진한 검은색으로 표기됩니다.";
        TutorialTexts[4] = "점수 선택 차례에서 각각의 칸은 '한번씩'만 선택될 수 있으며\n각 차례마다 '반드시' 선택되지 않은 하나의 칸을 선택해야합니다.";
        TutorialTexts[5] = "각 칸에서의 점수 책정 방식은 ?버튼을 눌러 확인할 수 있습니다.";
        TutorialTexts[6] = "주사위 굴리기, 점수 선택을 완료하면 상대방에게 차례가 넘어가고\n전과 같은 과정을 거쳐 서로 번갈아가며 점수판의 모든 칸을 채울 때까지 플레이합니다.";
        TutorialTexts[7] = "점수판을 모두 채웠을 때 각 칸에서 얻은 점수의 합이 더 높은 플레이어가 승리합니다.";
        TutorialTexts[8] = "재밌는 플레이 하시길 바랍니다.";
    }

    // Update is called once per frame
    void Update()
    {
        TutorialTxt.text = TutorialTexts[TutorialButton.TutorialNum - 1];
    }
}
