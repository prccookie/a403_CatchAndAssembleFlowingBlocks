using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HowToPlay : MonoBehaviour
{
    [SerializeField]
    private Title TitleManager;

    [SerializeField]
    private GameObject TextHowto;
    private TextMeshProUGUI TXHowto;

    private string[] str = new string[5];
 
    [SerializeField]
    private GameObject SHIORI;
    private Vector2 ShioriPos;
    private RectTransform ShioriRect;

    [SerializeField]
    private GameObject DownButton;
    [SerializeField]
    private GameObject UpButton;
    // Start is called before the first frame update
    private void Awake()
    {
        ShioriRect = SHIORI.GetComponent<RectTransform>();
        TXHowto = TextHowto.GetComponent<TextMeshProUGUI>();
    }
    void Start()
    {
        str[0] = "レーンの上をさまざまな\nブロックが流れています。\nヒトをタッチして\n目的のブロックを拾いましょう。\nふきだしの中身が目的のブロックです。";
        str[1] = "目的のブロックが近づいたら\nヒトをタッチしよう。\nタッチするとブロックを拾います。\n違うブロックは拾わないので\n安心してね。";
        str[2] = "タッチしてから3秒以内に\n拾えなかったヒトは\nそのあと3秒の間\nタッチできなくなります。";
        str[3] = "目的のブロックを\n全て拾うと組み立てます。\n組み立てるとブロックの数だけ\n得点が入ります。";
        str[4] = "「たくさん」モードは\n150秒の間でより高い得点を目指しましょう。\n「てばやく」モードは\n100点達成までの時間を縮めましょう。\n「ひたすら」モードは飽きるまで\nブロックを拾って組み立てましょう。";
        ShioriPos = ShioriRect.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (TitleManager.gamenNO == 3)
        {
            //説明内容をpageNO番目の記述に変更
            TXHowto.text = str[TitleManager.pageNO];
            //SHIORIをpageNO番目の位置に移動
            ShioriRect.localPosition = ShioriPos + TitleManager.pageNO * new Vector2(20, 0);
            if (TitleManager.pageNO == 0)
            {
                DownButton.SetActive(false);
                UpButton.SetActive(true);
            }
            else if (TitleManager.pageNO == 4)
            {
                UpButton.SetActive(false);
                DownButton.SetActive(true);
            }
            else
            {
                DownButton.SetActive(true);
                UpButton.SetActive(true);
            }
        }
    }
}
