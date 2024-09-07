using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.SceneManagement;

public class Title_Button : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private Title TitleManager;
    //[SerializeField]
    //private Manager manager;

    private string myname;
    private string mynameNO1;
    private string mynameNO2;
    private int gamenNO;

    private SpriteRenderer spriteRenderer;

    private Image image01;

    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        mynameNO1 = myname.Substring(0, 1);
        gamenNO = int.Parse(mynameNO1);
        mynameNO2 = myname.Substring(2, 1);

        image01 = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mynameNO2 == "B")
        {
            if (!TitleManager._bgm)
            {
                image01.color = Color.black;
                this.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                image01.color = Color.cyan;
                this.transform.localScale = new Vector3(1, 1, 1);
            }
        }
        else if (mynameNO2 == "b")
        {
            if (TitleManager._bgm)
            {
                image01.color = Color.black;
                this.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                image01.color = Color.cyan;
                this.transform.localScale = new Vector3(1, 1, 1);
            }
        }
        else if (mynameNO2 == "S")
        {
            if (!TitleManager._se)
            {
                image01.color = Color.black;
                this.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                image01.color = Color.cyan;
                this.transform.localScale = new Vector3(1, 1, 1);
            }
        }
        else if (mynameNO2 == "s")
        {
            if (TitleManager._se)
            {
                image01.color = Color.black;
                this.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                image01.color = Color.cyan;
                this.transform.localScale = new Vector3(1, 1, 1);
            }
        }
        else if (mynameNO2 == "Z")
        {
            if (!TitleManager._zoom)
            {
                image01.color = Color.black;
                this.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                image01.color = Color.cyan;
                this.transform.localScale = new Vector3(1, 1, 1);
            }
        }
        else if (mynameNO2 == "z")
        {
            if (TitleManager._zoom)
            {
                image01.color = Color.black;
                this.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            }
            else
            {
                image01.color = Color.cyan;
                this.transform.localScale = new Vector3(1, 1, 1);
            }
        }

    }

    public void OnPointerClick(PointerEventData pointerData)
    {
        if (TitleManager.gamenNO != gamenNO) return;
        ButtonClick();
    }

    private void ButtonClick()
    {
        //もどるボタン
        if (mynameNO2 == "R")
        {
            TitleManager.gamenNO = 0;
            TitleManager.pageNO = 0;
        }
        //たくさんボタン
        else if (mynameNO2 == "0")
        {
            TitleManager.mode = 0;
            TitleManager.gamenNO = 1;
        }
        //てばやくボタン
        else if (mynameNO2 == "1")
        {
            TitleManager.mode = 1;
            TitleManager.gamenNO = 1;
        }
        //きろくボタン
        else if (mynameNO2 == "2")
        {
            TitleManager.gamenNO = 2;
        }
        //あそびかたボタン
        else if (mynameNO2 == "3")
        {
            TitleManager.gamenNO = 3;
        }
        //ひたすらボタン
        else if (mynameNO2 == "4")
        {
            TitleManager.mode = 2;
            TitleManager.gamenNO = 1;
        }
        //せっていボタン
        else if (mynameNO2 == "5")
        {
            TitleManager.gamenNO = 4;
        }
        //きろく消去ボタン
        else if (mynameNO2 == "6")
        {
            TitleManager.gamenNO = 5;
        }
        //ページ増減ボタン
        else if (mynameNO2 == "U")
        {
            TitleManager.pageNO++;
        }
        else if (mynameNO2 == "D")
        {
            TitleManager.pageNO--;
        }
        //難易度決定ボタン
        else if (mynameNO2 == "E")
        {
            TitleManager.level = 0;
            TitleManager.SceneToMain();
        }
        else if (mynameNO2 == "N")
        {
            TitleManager.level = 1;
            TitleManager.SceneToMain();
        }
        else if (mynameNO2 == "H")
        {
            TitleManager.level = 2;
            TitleManager.SceneToMain();
        }
        else if (mynameNO2 == "I")
        {
            TitleManager.level = 3;
            TitleManager.SceneToMain();
        }
        //設定ボタン
        else if (mynameNO2 == "B")
        {
            TitleManager._bgm = true;
        }
        else if (mynameNO2 == "b")
        {
            TitleManager._bgm = false;
        }
        else if (mynameNO2 == "S")
        {
            TitleManager._se = true;
        }
        else if (mynameNO2 == "s")
        {
            TitleManager._se = false;
        }
        else if (mynameNO2 == "Z")
        {
            TitleManager._zoom = true;
        }
        else if (mynameNO2 == "z")
        {
            TitleManager._zoom = false;
        }
        else if (mynameNO2 == "r")
        {
            PlayerPrefs.DeleteAll();
            SceneManager.LoadScene("TitleScene");
        }
    }
}
