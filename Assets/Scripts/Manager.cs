using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Manager : MonoBehaviour
{
    [System.NonSerialized] public int playgame = 0;//0:準備中、1:ゲーム中
    [System.NonSerialized] public bool pausegame = false;//f:ゲーム中、t:ポーズ中
    [System.NonSerialized] public bool pauseoption = false;//f:ゲーム中orポーズ中、t:ポーズ中かつ設定画面
    public int cam_zoom = 0;
    private bool endgame = false;//true:ゲーム終了
    [System.NonSerialized] public int score;//皿数
    private float timer00 = -3.0f;//ゲーム開始用タイマー
    private float timer01;//経過時間
    private int timeINT;//表示用int型時間
    private float timeFLT;//表示用float型時間
    //[System.NonSerialized] 
    public int mode;//モード、0:たくさん,1:てばやく,2:ひたすら
    private float mode0 = 150.0f;//たくさんモード制限時間
    private int mode1 = 100; //てばやくモード目標皿数
    //[System.NonSerialized] 
    public int level;//難易度、0:かんたん,1:,2:むずかしい,3:
    //[System.NonSerialized]
    public bool _bgm = true;//BGM
    //[System.NonSerialized]
    public bool _se = true;//SE
    //[System.NonSerialized]
    public bool _zoom = false;//Zoom
    //[System.NonSerialized]
    public int AdsCount;//動画広告用カウント、Titleから入力
    private int countdown = 3;//カウントダウンSE
    [System.NonSerialized] 
    public int seihin_min;//注文製品最小番号、難易度により変更
    [System.NonSerialized] 
    public int seihin_max;//注文製品最大番号、難易度により変更
    [System.NonSerialized]
    public int buhin_min;//注文部品最小番号、難易度により変更
    [System.NonSerialized]
    public int buhin_max;//注文部品最大番号、難易度により変更

    private int order_random;
    [System.NonSerialized] 
    public int[] order = new int[6];//注文製品
    public bool[] order_bool = new bool[6];//注文部品表示更新用スイッチ
    public int[] order_volum = new int[6];//注文部品残り数、0になると新しい注文を出す
    public bool[] order_catch = {true, true, true, true, true, true};//部品取得フラグ
    public bool[] order_finish = { false, false, false, false, false, false };//組立完了スイッチ
    public bool[] worker_tap = { true, true, true, true, true, true }; //trueのとき、作業員のタップが有効
    public bool[] worker_doing = { false, false, false, false, false, false }; //trueのとき、作業員のcoliderが有効化する
    public bool[] worker_mae = { true, true, true, true, true, true }; //trueのとき、作業員はレーンに向かって前を向く。falseだと背を向ける。
    [System.NonSerialized]
    public int[,] order2 = new int[6,4];//注文部品,作業員6x最大部品数4

    [SerializeField]
    private GameObject TextCountdown;
    private TextMeshProUGUI TXcountdown;
    [SerializeField]
    private GameObject TextScore;
    [SerializeField]
    private GameObject TextTime;
    [SerializeField]
    private GameObject TextTime2;
    [SerializeField]
    private GameObject TextMode;
    [SerializeField]
    private GameObject TextModeC;
    [SerializeField]
    private GameObject TextModeC3;
    [SerializeField]
    private GameObject TextMonitor;

    private TextMeshPro TXScore;
    private TextMeshPro TXTime;
    private TextMeshPro TXTime2;
    private TextMeshPro TXMode;
    private TextMeshPro TXModeC;
    private TextMeshPro TXLevel;

    //座標取得用
    public GameObject Table1_1;
    public GameObject Table1_2;

    public GameObject Table2_1;
    public GameObject Table2_2;

    //コンベア判定
    public GameObject Conveyor_L;
    public GameObject Conveyor_R;

    //リザルトボード
    [SerializeField]
    private GameObject Curtain;
    [SerializeField]
    private GameObject Resultboard;
    [SerializeField]
    private GameObject TextResult;
    private TextMeshProUGUI TXResult;
    [SerializeField]
    private GameObject ReturnTitle;

    string str1;
    string str2;
    string str3;
    string str4;
    string st_001;
    string st_002;
    string st_003;

    //効果音
    private bool SE01 = false;
    private bool SE02 = false;
    private bool SE03 = false;
    private bool SE04 = false;
    private bool SE05 = false;
    private bool SE06 = false;

    private bool SE01on = false;
    private bool SE02on = false;
    private bool SE03on = false;
    private bool SE04on = false;
    private bool SE05on = false;
    private bool SE06on = false;

    //ハイスコア
    int highscore1;//たくさんモード
    int highscore2;
    int highscore3;
    float hightime1;//てばやくモード
    float hightime2;
    float hightime3;
    bool scoresave = true;

    private AudioSource audioSource = null;
    [SerializeField]
    private GameObject _canvas;
    CanvasScaler cs;

    // Start is called before the first frame update
    void Start()
    {
        TXcountdown = TextCountdown.GetComponent<TextMeshProUGUI>();
        TXScore = TextScore.GetComponent<TextMeshPro>();
        TXTime = TextTime.GetComponent<TextMeshPro>();
        TXTime2 = TextTime2.GetComponent<TextMeshPro>();
        TXMode = TextMode.GetComponent<TextMeshPro>();
        TXModeC = TextModeC.GetComponent<TextMeshPro>();
        TXResult = TextResult.GetComponent<TextMeshProUGUI>();
        Curtain.SetActive(false);
        Resultboard.SetActive(false);
        TXResult.text = "";
        ReturnTitle.SetActive(false);
        audioSource = GetComponent<AudioSource>();
        cs = _canvas.GetComponent<CanvasScaler>();

        //たくさんモード
        if (mode == 0)
        {
            str1 = "たくさん";
            TXMode.text = "<font=\"07nikumarufont SDF\" material=\"07nikumarufont SDF red\">とくてん</font>\n\n<font=\"07nikumarufont SDF\" material=\"07nikumarufont SDF orange\">のこり</font>";
            highscore1 = PlayerPrefs.GetInt("HIGHSCORE_" + level + "_1", 0);
            highscore2 = PlayerPrefs.GetInt("HIGHSCORE_" + level + "_2", 0);
            highscore3 = PlayerPrefs.GetInt("HIGHSCORE_" + level + "_3", 0);
            TextModeC3.SetActive(false);
        }
        //てばやくモード
        else if (mode == 1)
        {
            str1 = "てばやく";
            TXMode.text = "<font=\"07nikumarufont SDF\" material=\"07nikumarufont SDF red\">あと</font>\n\n<font=\"07nikumarufont SDF\" material=\"07nikumarufont SDF orange\">じかん</font>";
            /*<font="07nikumarufont SDF" material="07nikumarufont SDF red">あと</font>\n\n<font="07nikumarufont SDF" material="07nikumarufont SDF orange">のこり</font>*/
            hightime1 = PlayerPrefs.GetFloat("HIGHTIME_" + level + "_1", 999.90f);
            hightime2 = PlayerPrefs.GetFloat("HIGHTIME_" + level + "_2", 999.91f);
            hightime3 = PlayerPrefs.GetFloat("HIGHTIME_" + level + "_3", 999.92f);
            TextModeC3.SetActive(true);
        }
        //ひたすらモード
        else if (mode == 2)
        {
            str1 = "ひたすら";
            TXMode.text = "<font=\"07nikumarufont SDF\" material=\"07nikumarufont SDF red\">とくてん</font>\n\n<font=\"07nikumarufont SDF\" material=\"07nikumarufont SDF orange\">じかん</font>";
            TextModeC3.SetActive(false);
        }
        //共通
        TextMonitor.SetActive(false);
        if (level == 0)
        {
            str2 = "　かんたん";
            //部品：1-6、製品：2-8
            buhin_min = 1;
            buhin_max = 6;
            seihin_min = 2;
            seihin_max = 8;
        }
        if (level == 1)
        {
            str2 = "　ふつう　";
            //部品：1-8、製品：1-11
            buhin_min = 1;
            buhin_max = 8;
            seihin_min = 1;
            seihin_max = 11;
        }
        if (level == 2)
        {
            str2 = "　きびしい";
            //部品：3-14、製品：7-17
            buhin_min = 3;
            buhin_max = 14;
            seihin_min = 7;
            seihin_max = 17;
        }
        if (level == 3)
        {
            str2 = "　むちゃ　";
            //部品：1-14、製品：11-20,17を除く//実際は12-20、17選択時は11に変更されるようにする
            buhin_min = 1;
            buhin_max = 14;
            seihin_min = 12;
            seihin_max = 20;
        }
        str3 = "\nただいまのけっか　";
        str4 = "\nいままでのきろく";
        TXModeC.text = str1 + str2;

        NextOrder(0);
        NextOrder(1);
        NextOrder(2);
        NextOrder(3);
        NextOrder(4);
        NextOrder(5);
    }

    // Update is called once per frame
    void Update()
    {
        //共通
        SoundManager.Instance._se = this._se;
        audioSource.mute =!_bgm;
        if (_zoom)//かくだいONOFF
        {
            Camera.main.orthographicSize = 4.8f * Screen.height / Screen.width;
            Camera.main.transform.rotation = Quaternion.Euler(0, 0, 90);
            cs.referenceResolution = new Vector2(800, 999);
            _canvas.transform.GetChild(0).gameObject.transform.localRotation = Quaternion.Euler(0, 0, -90);
            Screen.orientation = ScreenOrientation.Portrait; // 縦画面に固定
        }
        else if (!_zoom)
        {
            Camera.main.orthographicSize = 5.5f;
            Camera.main.transform.rotation = Quaternion.identity;
            cs.referenceResolution = new Vector2(999, 800);
            _canvas.transform.GetChild(0).gameObject.transform.localRotation = Quaternion.Euler(0, 0, 0);
            Screen.orientation = ScreenOrientation.LandscapeLeft; // 横画面に固定
        }
        timer00 += (1 - playgame) * Time.deltaTime;
        timer01 += playgame * Time.deltaTime;
        //TXTime.text = string.Format("{0:0}<size=7>{1:0}</size>", timeINT / 10 , timeINT % 10);
        //TXTime.text = string.Format("{0:0.0}</size>", timeFLT);
        string time001 = string.Format("{0:0.0}", Mathf.Clamp(timeFLT, 0.0f, 9999.9f));
        string[] time002 = time001.Split('.');
        TXTime.text = time002[0];
        TXTime2.text = string.Format("<color=#E6E6E600>0</color><size=7>{0}</size>", time002[1]);
        //TXTime2.text = TXTime2.text.Replace("0.", "<color=#E6E6E600>0</color><size=7>");
        if (endgame) 
        {
            if (playgame != 0)
            {
                playgame = 0;
                TXcountdown.fontSize = 20;
                TXcountdown.text = "おしまい";
                SoundManager.Instance.Play("おしまい");
            }
            if (timer00 <= 2.1f)
            {
                TextCountdown.transform.localScale = Vector3.one * (timer00);
                if (timer00 >= 2.0f)
                {
                    TXcountdown.text = "";
                }
            }
            //カーテンを表示
            if(timer00 >= 2.5f)
            {
                Curtain.SetActive(true);
            }
            if (timer00 >= 3.4f)
            {
                Resultboard.SetActive(true);
            }
            if (timer00 >= 4.3f)
            {
                TXResult.text = string.Format("{0}<color=#ECC37B00>{1}</color>", str1, str2);
                SE01 = true;
            }
            if (timer00 >= 5.2f)
            {
                TXResult.text = string.Format("{0}{1}", str1, str2);
                SE02 = true;
            }
        }
        else if(playgame == 1)
        {
            if (timer01 <= 1.1f)
            {
                TextCountdown.transform.localScale = Vector3.one * Mathf.Clamp(timer01, 0.0f, 1.0f);
                if (timer01 >= 1.0f)
                {
                    TXcountdown.text = "";
                    timer00 = 1.0f;
                }
            }
        }
        else if (playgame == 0) 
        {
            if (timer00 >= 0.0f)
            {
                playgame = 1;
                TXcountdown.fontSize = 50;
                TextCountdown.transform.localScale = Vector3.zero;
                TXcountdown.text = "はじめ";
                SoundManager.Instance.Play("はじめ");
                TextMonitor.SetActive(true);
                audioSource.Play();
            }
            else if (timer00 >= -1.0f)
            {
                TXcountdown.text = "1";
                if(countdown == 1)
                {
                    SoundManager.Instance.Play("カカッ");//
                    countdown--;
                }
            }
            else if (timer00 >= -2.0f)
            {
                TXcountdown.text = "2";
                if (countdown == 2)
                {
                    SoundManager.Instance.Play("ドドン");//
                    countdown--;
                }
            }
            else if (timer00 >= -3.0f)
            {
                TXcountdown.text = "3";
                if (countdown == 3)
                {
                    SoundManager.Instance.Play("ドン");//変更予定
                    countdown--;
                }
            }
        }
        //効果音を鳴らす
        if(SE01 && !SE01on)
        {
            SoundManager.Instance.Play("拍子木");
            SE01on = true;
        }
        if (SE02 && !SE02on)
        {
            SoundManager.Instance.Play("拍子木");
            SE02on = true;
        }
        if (SE03 && !SE03on)
        {
            SoundManager.Instance.Play("拍子木");
            SE03on = true;
        }
        if (SE04 && !SE04on)
        {
            SoundManager.Instance.Play("拍子木");
            SE04on = true;
        }
        if (SE05 && !SE05on)
        {
            SoundManager.Instance.Play("拍子木");
            SE05on = true;
        }
        if (SE06 && !SE06on)
        {
            SoundManager.Instance.Play("琴");
            SE06on = true;
        }
        //ゲーム終了後
        if (!scoresave)
        {
            ReturnTitle.SetActive(true);
        }
        //たくさんモード
        if (mode == 0)
        {
            TXScore.text = score + "";
            timeINT = (int)((mode0 - timer01) * 10);
            timeFLT = mode0 - timer01;
            if (timer01 >= mode0)
            {
                endgame = true;
            }
            if (timer00 >= 6.1f)
            {
                TXResult.text = string.Format("{0}{1}{2}<color=#ECC37B00>{3}</color>", str1, str2, str3, score);
                SE03 = true;
            }
            if (timer00 >= 7.0f)
            {
                TXResult.text = string.Format("{0}{1}{2}{3}", str1, str2, str3, score);
                SE04 = true;
            }
            if (timer00 >= 7.9f)
            {
                if (highscore1 < 10)
                {
                    st_001 = "<color=#ECC37B00>000</color>";
                }
                else
                {
                    st_001 = "<color=#ECC37B00>00</color>";
                }
                if (highscore2 < 10)
                {
                    st_002 = "<color=#ECC37B00>000</color>";
                }
                else
                {
                    st_002 = "<color=#ECC37B00>00</color>";
                }
                if (highscore3 < 10)
                {
                    st_003 = "<color=#ECC37B00>000</color>";
                }
                else
                {
                    st_003 = "<color=#ECC37B00>00</color>";
                }
                TXResult.text = string.Format("{0}{1}{2}{3}{4}\n1　{8}{5}\n2　{9}{6}\n3　{10}{7}", str1, str2, str3, score, str4, highscore1, highscore2, highscore3, st_001, st_002, st_003);
                SE05 = true;
            }
            if (timer00 >= 8.8f)
            {
                if (scoresave)
                {
                    //ハイスコアの比較と更新を行う
                    if(score > highscore3)
                    {
                        highscore3 = score;
                    }
                    if(highscore3 > highscore2)
                    {
                        int a = highscore2;
                        highscore2 = highscore3;
                        highscore3 = a;
                    }
                    if (highscore2 > highscore1)
                    {
                        int a = highscore1;
                        highscore1 = highscore2;
                        highscore2 = a;
                    }
                    PlayerPrefs.SetInt("HIGHSCORE_" + level + "_1", highscore1);
                    PlayerPrefs.SetInt("HIGHSCORE_" + level + "_2", highscore2);
                    PlayerPrefs.SetInt("HIGHSCORE_" + level + "_3", highscore3);
                    scoresave = false;
                }
                if (highscore1 < 10)
                {
                    st_001 = "<color=#ECC37B00>000</color>";
                }
                else
                {
                    st_001 = "<color=#ECC37B00>00</color>";
                }
                if (highscore2 < 10)
                {
                    st_002 = "<color=#ECC37B00>000</color>";
                }
                else
                {
                    st_002 = "<color=#ECC37B00>00</color>";
                }
                if (highscore3 < 10)
                {
                    st_003 = "<color=#ECC37B00>000</color>";
                }
                else
                {
                    st_003 = "<color=#ECC37B00>00</color>";
                }
                TXResult.text = string.Format("{0}{1}{2}{3}{4}\n1　{8}{5}\n2　{9}{6}\n3　{10}{7}", str1, str2, str3, score, str4, highscore1, highscore2, highscore3, st_001, st_002, st_003);
                SE06 = true;
            }
        }
        //てばやくモード
        else if (mode == 1)
        {
            TXScore.text = Mathf.Clamp(mode1 - score, 0, 100) + "";
            timeINT = (int)(timer01 * 10);
            timeFLT = timer01;
            if (score >= mode1)
            {
                endgame = true;
            }
            if (timer00 >= 6.1f)
            {
                TXResult.text = string.Format("{0}{1}{2}<color=#ECC37B00>{3:0.0}</color>", str1, str2, str3, timer01);
                SE03 = true;
            }
            if (timer00 >= 7.0f)
            {
                TXResult.text = string.Format("{0}{1}{2}{3:0.0}", str1, str2, str3, timer01);
                SE04 = true;
            }
            if (timer00 >= 7.9f)
            {
                if(hightime1 < 100)
                {
                    st_001 = "<color=#ECC37B00>00</color>";
                }
                else 
                {
                    st_001 = "<color=#ECC37B00>0</color>";
                }
                if (hightime2 < 100)
                {
                    st_002 = "<color=#ECC37B00>00</color>";
                }
                else
                {
                    st_002 = "<color=#ECC37B00>0</color>";
                }
                if (hightime3 < 100)
                {
                    st_003 = "<color=#ECC37B00>00</color>";
                }
                else
                {
                    st_003 = "<color=#ECC37B00>0</color>";
                }
                TXResult.text = string.Format("{0}{1}{2}{3:0.0}{4}\n1　{8}{5:0.0}\n2　{9}{6:0.0}\n3　{10}{7:0.0}", str1, str2, str3, timer01, str4, hightime1, hightime2, hightime3, st_001, st_002, st_003);
                SE05 = true;
            }
            if (timer00 >= 8.8f)
            {
                if (scoresave)
                {
                    //ハイスコアの比較と更新を行う
                    if (timer01 < hightime3)
                    {
                        hightime3 = timer01;
                    }
                    if (hightime3 < hightime2)
                    {
                        float a = hightime2;
                        hightime2 = hightime3;
                        hightime3 = a;
                    }
                    if (hightime2 < hightime1)
                    {
                        float a = hightime1;
                        hightime1 = hightime2;
                        hightime2 = a;
                    }
                    PlayerPrefs.SetFloat("HIGHTIME_" + level + "_1", hightime1);
                    PlayerPrefs.SetFloat("HIGHTIME_" + level + "_2", hightime2);
                    PlayerPrefs.SetFloat("HIGHTIME_" + level + "_3", hightime3);
                    scoresave = false;
                }
                if (hightime1 < 100)
                {
                    st_001 = "<color=#ECC37B00>00</color>";
                }
                else
                {
                    st_001 = "<color=#ECC37B00>0</color>";
                }
                if (hightime2 < 100)
                {
                    st_002 = "<color=#ECC37B00>00</color>";
                }
                else
                {
                    st_002 = "<color=#ECC37B00>0</color>";
                }
                if (hightime3 < 100)
                {
                    st_003 = "<color=#ECC37B00>00</color>";
                }
                else
                {
                    st_003 = "<color=#ECC37B00>0</color>";
                }
                TXResult.text = string.Format("{0}{1}{2}{3:0.0}{4}\n1　{8}{5:0.0}\n2　{9}{6:0.0}\n3　{10}{7:0.0}", str1, str2, str3, timer01, str4, hightime1, hightime2, hightime3, st_001, st_002, st_003);
                SE06 = true;
            }
        }
        //ひたすらモード
        else if (mode == 2)
        {
            TXScore.text = score + "";
            timeINT = (int)(timer01 * 10);
            timeFLT = timer01;
        }
    }

    public void NextOrder(int tableNO)
    {
        order[tableNO] = Random.Range(seihin_min, seihin_max + 1);
        order_bool[tableNO] = true;

        //部品:1だるま、2長方、3三角、4電球、5運転席、6プロペラ、7スタンド、8カバー、9車輪、10荷台、11ショベル、12ドーザー、13尾翼、14主翼

        //かんたん
        //部品：1-6、製品：2-8
        //ふつう
        //部品：1-8、製品：1-11
        //きびしい
        //部品：3-14、製品：7-17
        //むちゃ
        //部品：1-14、製品：11-20,17を除く//実際は12-20、17選択時は11に変更されるようにする

        //部品:1だるま、2長方、3三角、4電球、5運転席、6プロペラ
        //1マイク（2長方、7スタンド）

        //2雪だるま（1だるま、3三角）
        //3懐中電灯（4電球、2長方）
        //4鏡餅（1だるま、4電球）
        //5潜水艦（5運転席、6プロペラ）
        //6リニアモーターカー（5運転席、2長方）

        //7アイスクリーム（3三角、4電球）
        //8風車小屋（6プロペラ、3三角）

        //部品:3三角、4電球、6プロペラ、7スタンド、8カバー
        //9デスクライト（4電球、7スタンド、8カバー）
        //10扇風機（6プロペラ、7スタンド、8カバー）
        //11クリスマスツリー（7スタンド、3三角、4電球）

        //部品:5運転席、6プロペラ、9車輪、10荷台、11ショベル、12ドーザー、13尾翼、14主翼
        //17そり（10荷台、14主翼）
        //12ショベルカー（5運転席、9車輪、11ショベル）
        //13ブルドーザー（5運転席、9車輪、12ドーザー）
        //14ダンプトラック（5運転席、9車輪、10荷台）
        //15ヘリコプター（6プロペラ、5運転席、＜7スタンド＞、14主翼）
        //16プロペラ飛行機（6プロペラ、5運転席、13尾翼、14主翼）

        //18宮殿（2長方、7スタンド、3三角、1だるま）
        //19ドリルカー（5運転席、8カバー、9車輪、13尾翼）
        //20ロボット（5運転席、2長方、11ショベル、12ドーザー）


        if (order[tableNO] == 1)
        {
            //1マイク（2長方、7スタンド）
            order2[tableNO, 0] = 2;
            order2[tableNO, 1] = 7;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 2)
        {
            //2雪だるま（1だるま、3三角）
            order2[tableNO, 0] = 1;
            order2[tableNO, 1] = 3;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 3)
        {
            //3懐中電灯（4電球、2長方）
            order2[tableNO, 0] = 4;
            order2[tableNO, 1] = 2;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 4)
        {
            //4鏡餅（1だるま、4電球）
            order2[tableNO, 0] = 1;
            order2[tableNO, 1] = 4;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }

        if (order[tableNO] == 5)
        {
            //5潜水艦（5運転席、6プロペラ）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 6;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 6)
        {
            //6リニアモーターカー（5車体前、2長方）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 2;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 7)
        {
            //7アイスクリーム（3三角、4電球）
            order2[tableNO, 0] = 3;
            order2[tableNO, 1] = 4;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 8)
        {
            //8風車小屋（6プロペラ、3三角）
            order2[tableNO, 0] = 6;
            order2[tableNO, 1] = 3;
            order2[tableNO, 2] = 0;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 2;
        }
        if (order[tableNO] == 9)
        {
            //9デスクライト（4電球、7スタンド、8カバー）
            order2[tableNO, 0] = 4;
            order2[tableNO, 1] = 7;
            order2[tableNO, 2] = 8;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 3;
        }
        if (order[tableNO] == 10)
        {
            //10扇風機（6プロペラ、7スタンド、8カバー）
            order2[tableNO, 0] = 6;
            order2[tableNO, 1] = 7;
            order2[tableNO, 2] = 8;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 3;
        }
        if (order[tableNO] == 11)
        {
            //11クリスマスツリー（7スタンド、3三角、4電球）
            order[tableNO] = 11;
            order2[tableNO, 0] = 7;
            order2[tableNO, 1] = 3;
            order2[tableNO, 2] = 4;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 3;
        }
        if (order[tableNO] == 12)
        {
            //12ショベルカー（5運転席、9車輪、11ショベル）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 11;
            order2[tableNO, 2] = 9;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 3;
        }
        if (order[tableNO] == 13)
        {
            //13ブルドーザー（5運転席、9車輪、12ドーザー）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 12;
            order2[tableNO, 2] = 9;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 3;
        }
        if (order[tableNO] == 14)
        {
            //14ダンプトラック（5運転席、9車輪、10荷台）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 10;
            order2[tableNO, 2] = 9;
            order2[tableNO, 3] = 0;
            order_volum[tableNO] = 3;
        }
        if (order[tableNO] == 15)
        {
            //15ヘリコプター（6プロペラ、5運転席、7スタンド、14主翼）
            order2[tableNO, 0] = 6;
            order2[tableNO, 1] = 5;
            order2[tableNO, 2] = 7;
            order2[tableNO, 3] = 14;
            order_volum[tableNO] = 4;
        }
        if (order[tableNO] == 16)
        {
            //16プロペラ飛行機（6プロペラ、5運転席、13尾翼、14主翼）
            order2[tableNO, 0] = 6;
            order2[tableNO, 1] = 5;
            order2[tableNO, 2] = 13;
            order2[tableNO, 3] = 14;
            order_volum[tableNO] = 4;
        }
        if (order[tableNO] == 17)
        {
            if (level == 3)
            {
                //11クリスマスツリー（7スタンド、3三角、4電球）
                order2[tableNO, 0] = 7;
                order2[tableNO, 1] = 3;
                order2[tableNO, 2] = 4;
                order2[tableNO, 3] = 0;
                order_volum[tableNO] = 3;
            }
            else
            {
                //17そり（10荷台、14主翼）
                order2[tableNO, 0] = 10;
                order2[tableNO, 1] = 14;
                order2[tableNO, 2] = 0;
                order2[tableNO, 3] = 0;
                order_volum[tableNO] = 2;
            }
        }
        if (order[tableNO] == 18)
        {
            //18宮殿（2長方、7スタンド、3三角、1だるま）
            order2[tableNO, 0] = 2;
            order2[tableNO, 1] = 7;
            order2[tableNO, 2] = 3;
            order2[tableNO, 3] = 1;
            order_volum[tableNO] = 4;
        }
        if (order[tableNO] == 19)
        {
            //19ドリルカー（5運転席、8カバー、9車輪、13尾翼）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 8;
            order2[tableNO, 2] = 9;
            order2[tableNO, 3] = 13;
            order_volum[tableNO] = 4;
        }
        if (order[tableNO] == 20)
        {
            //20ロボット（5運転席、2長方、11ショベル、12ドーザー）
            order2[tableNO, 0] = 5;
            order2[tableNO, 1] = 2;
            order2[tableNO, 2] = 11;
            order2[tableNO, 3] = 12;
            order_volum[tableNO] = 4;
        }
    }

    public void SceneToTitle()
    {
        //変数_bgm、_se、_zoomの値を送ってシーン遷移
        // イベントに登録
        SceneManager.sceneLoaded += GameSceneLoaded;
        // シーン切り替え
        SceneManager.LoadScene("TitleScene");
    }
    //シーン遷移を行う引数あり返り値なしのメソッド
    private void GameSceneLoaded(Scene next, LoadSceneMode mode1)
    {
        // シーン切り替え後のスクリプトを取得
        var TitleManager = GameObject.FindWithTag("GameController").GetComponent<Title>();

        // データを渡す処理
        TitleManager._bgm = _bgm;
        TitleManager._se = _se;
        TitleManager._zoom = _zoom;

        // イベントから削除
        SceneManager.sceneLoaded -= GameSceneLoaded;
    }

}
