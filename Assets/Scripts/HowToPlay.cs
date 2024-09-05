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
        str[0] = "レーンの上をさまざまなブロックが流れています。\nヒトをタッチして目的のブロックを拾いましょう。\n\nふきだしの中身が目的のブロックです。";
        str[1] = "目的のブロックが近づいてきたら、ヒトをタッチしよう。タッチするとブロックを拾います。\n\n違うブロックは拾わないので安心してね。";
        str[2] = "タッチしてから3秒以内に拾えなかったヒトは、そのあと3秒の間タッチできなくなります。";
        str[3] = "目的のブロックを全て拾うと組み立てます。\n組み立てるとブロックの数だけ得点が入ります。";
        str[4] = "「たくさん」モードは150秒の間でより高い得点を目指しましょう。「てばやく」モードは100点達成までの時間を縮めましょう。「ひたすら」モードは飽きるまでブロックを拾って組み立てましょう。";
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
