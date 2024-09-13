using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Title : MonoBehaviour
{
    //ハイスコア
    [SerializeField]
    private GameObject TextSc_e;
    [SerializeField]
    private GameObject TextSc_n;
    [SerializeField]
    private GameObject TextSc_h;
    [SerializeField]
    private GameObject TextSc_i;
    [SerializeField]
    private GameObject TextTi_e;
    [SerializeField]
    private GameObject TextTi_n;
    [SerializeField]
    private GameObject TextTi_h;
    [SerializeField]
    private GameObject TextTi_i;

    private TextMeshProUGUI TXSc_e;
    private TextMeshProUGUI TXSc_n;
    private TextMeshProUGUI TXSc_h;
    private TextMeshProUGUI TXSc_i;
    private TextMeshProUGUI TXTi_e;
    private TextMeshProUGUI TXTi_n;
    private TextMeshProUGUI TXTi_h;
    private TextMeshProUGUI TXTi_i;

    int highscore_e_1;
    int highscore_e_2;
    int highscore_e_3;
    int highscore_n_1;
    int highscore_n_2;
    int highscore_n_3;
    int highscore_h_1;
    int highscore_h_2;
    int highscore_h_3;
    int highscore_i_1;
    int highscore_i_2;
    int highscore_i_3;
    float hightime_e_1;
    float hightime_e_2;
    float hightime_e_3;
    float hightime_n_1;
    float hightime_n_2;
    float hightime_n_3;
    float hightime_h_1;
    float hightime_h_2;
    float hightime_h_3;
    float hightime_i_1;
    float hightime_i_2;
    float hightime_i_3;

    [System.NonSerialized]
    public int gamenNO = 0; //0:タイトル画面基本、1:難易度選択、2:ハイスコア表示画面、3:あそびかた表示画面
    [System.NonSerialized]
    public int pageNO = 0; //Title_Sub用
    [System.NonSerialized]
    public int mode;//ゲームモード、メインゲームへ送る変数
    [System.NonSerialized]
    public int level;//ゲーム難易度、メインゲームへ送る変数
    [System.NonSerialized]
    public bool _bgm = true;//BGM、メインゲームへ送る変数
    [System.NonSerialized]
    public bool _se = true;//SE、メインゲームへ送る変数
    [System.NonSerialized]
    public bool _zoom = false;//Zoom、メインゲームへ送る変数
    private static int AdsCount_sta = 0;//動画広告用カウント、Staticで保持
    [System.NonSerialized]
    public bool Ads_Mobvie;//動画広告用boolカウント
    [System.NonSerialized]
    public bool Ads_MobvieEnd;//動画広告用boolカウント

    [SerializeField]
    private TextMeshProUGUI TXmode; //Title_Sub用ゲームモード表示

    //ボタン位置調整用
    [SerializeField]
    private GameObject Button_L;
    [SerializeField]
    private GameObject Button_R;
    [SerializeField]
    private GameObject Button_3;
    [SerializeField]
    private GameObject Button_4;
    [SerializeField]
    private GameObject Title_Image;
    [SerializeField]
    private GameObject Title_Blank;

    [SerializeField]
    private GameObject Button_Pr;
    private AudioSource audioSource = null;
    [SerializeField]
    private GameObject _canvas;
    CanvasScaler cs;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("AdsCount_sta = " + AdsCount_sta);
        if (AdsCount_sta >= 5 && !Ads_MobvieEnd) 
        {
            Ads_Mobvie = true;
        }
        if (Ads_MobvieEnd)
        {
            AdsCount_sta = 0;
            Ads_Mobvie = false;
            Ads_MobvieEnd = false;
        }
        TXSc_e = TextSc_e.GetComponent<TextMeshProUGUI>();
        TXSc_n = TextSc_n.GetComponent<TextMeshProUGUI>();
        TXSc_h = TextSc_h.GetComponent<TextMeshProUGUI>();
        TXSc_i = TextSc_i.GetComponent<TextMeshProUGUI>();
        TXTi_e = TextTi_e.GetComponent<TextMeshProUGUI>();
        TXTi_n = TextTi_n.GetComponent<TextMeshProUGUI>();
        TXTi_h = TextTi_h.GetComponent<TextMeshProUGUI>();
        TXTi_i = TextTi_i.GetComponent<TextMeshProUGUI>();

        //highscore1 = PlayerPrefs.GetInt("HIGHSCORE_" + level + "_1", 0);
        highscore_e_1 = PlayerPrefs.GetInt("HIGHSCORE_0_1", 0);
        highscore_e_2 = PlayerPrefs.GetInt("HIGHSCORE_0_2", 0);
        highscore_e_3 = PlayerPrefs.GetInt("HIGHSCORE_0_3", 0);
        highscore_n_1 = PlayerPrefs.GetInt("HIGHSCORE_1_1", 0);
        highscore_n_2 = PlayerPrefs.GetInt("HIGHSCORE_1_2", 0);
        highscore_n_3 = PlayerPrefs.GetInt("HIGHSCORE_1_3", 0);
        highscore_h_1 = PlayerPrefs.GetInt("HIGHSCORE_2_1", 0);
        highscore_h_2 = PlayerPrefs.GetInt("HIGHSCORE_2_2", 0);
        highscore_h_3 = PlayerPrefs.GetInt("HIGHSCORE_2_3", 0);
        highscore_i_1 = PlayerPrefs.GetInt("HIGHSCORE_3_1", 0);
        highscore_i_2 = PlayerPrefs.GetInt("HIGHSCORE_3_2", 0);
        highscore_i_3 = PlayerPrefs.GetInt("HIGHSCORE_3_3", 0);
        hightime_e_1 = PlayerPrefs.GetFloat("HIGHTIME_0_1", 999.90f);
        hightime_e_2 = PlayerPrefs.GetFloat("HIGHTIME_0_2", 999.91f);
        hightime_e_3 = PlayerPrefs.GetFloat("HIGHTIME_0_3", 999.92f);
        hightime_n_1 = PlayerPrefs.GetFloat("HIGHTIME_1_1", 999.90f);
        hightime_n_2 = PlayerPrefs.GetFloat("HIGHTIME_1_2", 999.91f);
        hightime_n_3 = PlayerPrefs.GetFloat("HIGHTIME_1_3", 999.92f);
        hightime_h_1 = PlayerPrefs.GetFloat("HIGHTIME_2_1", 999.90f);
        hightime_h_2 = PlayerPrefs.GetFloat("HIGHTIME_2_2", 999.91f);
        hightime_h_3 = PlayerPrefs.GetFloat("HIGHTIME_2_3", 999.92f);
        hightime_i_1 = PlayerPrefs.GetFloat("HIGHTIME_3_1", 999.90f);
        hightime_i_2 = PlayerPrefs.GetFloat("HIGHTIME_3_2", 999.91f);
        hightime_i_3 = PlayerPrefs.GetFloat("HIGHTIME_3_3", 999.92f);

        TXSc_e.text = string.Format("{0}\n{1}\n{2}", highscore_e_1, highscore_e_2, highscore_e_3);
        TXSc_n.text = string.Format("{0}\n{1}\n{2}", highscore_n_1, highscore_n_2, highscore_n_3);
        TXSc_h.text = string.Format("{0}\n{1}\n{2}", highscore_h_1, highscore_h_2, highscore_h_3);
        TXSc_i.text = string.Format("{0}\n{1}\n{2}", highscore_i_1, highscore_i_2, highscore_i_3);
        TXTi_e.text = string.Format("{0:0.0}</size>\n{1:0.0}</size>\n{2:0.0}</size>", hightime_e_1, hightime_e_2, hightime_e_3);
        TXTi_e.text = TXTi_e.text.Replace(".", "<size=7>");
        TXTi_n.text = string.Format("{0:0.0}</size>\n{1:0.0}</size>\n{2:0.0}</size>", hightime_n_1, hightime_n_2, hightime_n_3);
        TXTi_n.text = TXTi_n.text.Replace(".", "<size=7>");
        TXTi_h.text = string.Format("{0:0.0}</size>\n{1:0.0}</size>\n{2:0.0}</size>", hightime_h_1, hightime_h_2, hightime_h_3);
        TXTi_h.text = TXTi_h.text.Replace(".", "<size=7>");
        TXTi_i.text = string.Format("{0:0.0}</size>\n{1:0.0}</size>\n{2:0.0}</size>", hightime_i_1, hightime_i_2, hightime_i_3);
        TXTi_i.text = TXTi_i.text.Replace(".", "<size=7>");
        
        Debug.Log(Screen.height+","+ Screen.width+","+Screen.height/ (float)Screen.width);
        //横長の場合、タイトルロゴとボタンの位置を左右に広げる
        if (Screen.height / (float)Screen.width < 0.7f)
        {
            Button_R.transform.position += (Title_Image.transform.position - Title_Blank.transform.position)/2;
            Button_L.transform.position -= (Title_Image.transform.position - Title_Blank.transform.position)/2;
            Button_3.transform.position -= (Title_Image.transform.position - Title_Blank.transform.position);
            Title_Image.transform.position -= (Title_Image.transform.position - Title_Blank.transform.position);
        }
        else if (Screen.width / (float)Screen.height < 0.7f)
        {
            Button_R.transform.position += (Title_Image.transform.position - Title_Blank.transform.position)/2;
            Button_L.transform.position -= (Title_Image.transform.position - Title_Blank.transform.position)/2;
            Button_3.transform.position -= (Title_Image.transform.position - Title_Blank.transform.position);
            Title_Image.transform.position -= (Title_Image.transform.position - Title_Blank.transform.position);
        }
        audioSource = GetComponent<AudioSource>();
        cs = _canvas.GetComponent<CanvasScaler>();
    }

    // Update is called once per frame
    void Update()
    {
        if(mode == 0)
        {
            TXmode.text = "たくさん";
        }
        if (mode == 1)
        {
            TXmode.text = "てばやく";
        }
        if (mode == 2)
        {
            TXmode.text = "ひたすら";
        }

        if (gamenNO == 0)
        {
            Button_Pr.SetActive(true);
        }
        else
        {
            Button_Pr.SetActive(false);
        }
        if (_bgm)
        {
            audioSource.mute = false;
        }
        else
        {
            audioSource.mute = true;
        }
        //かくだいONOFF
        if (_zoom)
        {
            //Camera.main.orthographicSize = 7.33f;
            //Camera.main.transform.position = new Vector3(6.0f, 2.5f, -10.0f);
            //Camera.main.transform.rotation = Quaternion.Euler(0, 0, 90);
            cs.referenceResolution = new Vector2(600, 800);
            _canvas.transform.GetChild(0).gameObject.transform.localRotation = Quaternion.Euler(0, 0, -90);
            Screen.orientation = ScreenOrientation.Portrait; // 縦画面に固定
        }
        else if (!_zoom)
        {
            //Camera.main.orthographicSize = 5.5f;
            //Camera.main.transform.position = new Vector3(6.0f, 2.5f, -10.0f);
            //Camera.main.transform.rotation = Quaternion.identity;
            cs.referenceResolution = new Vector2(800, 600);
            _canvas.transform.GetChild(0).gameObject.transform.localRotation = Quaternion.Euler(0, 0, 0);
            Screen.orientation = ScreenOrientation.LandscapeLeft; // 横画面に固定
        }
    }
    public void SceneToMain()
    {
        //変数mode、levelの値を送ってシーン遷移
        // イベントに登録
        SceneManager.sceneLoaded += GameSceneLoaded;
        // シーン切り替え
        SceneManager.LoadScene("MainScene");

    }
    //シーン遷移を行う引数あり返り値なしのメソッド
    private void GameSceneLoaded(Scene next, LoadSceneMode mode1)
    {
        // シーン切り替え後のスクリプトを取得
        var Manager = GameObject.FindWithTag("GameController").GetComponent<Manager>();

        // データを渡す処理
        Manager.mode = mode;
        Manager.level = level;
        Manager._bgm = _bgm;
        Manager._se = _se;
        Manager._zoom = _zoom;
        AdsCount_sta++;
        Manager.AdsCount = AdsCount_sta;

        // イベントから削除
        SceneManager.sceneLoaded -= GameSceneLoaded;
    }

}
