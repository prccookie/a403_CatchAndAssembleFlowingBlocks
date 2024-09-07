using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using YamlDotNet.Core.Tokens;

public class Option_Button : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private Manager manager;

    private string myname;
    private string mynameNO2;

    private SpriteRenderer spriteRenderer;

    private Image image01;

    // Start is called before the first frame update
    void OnEnable()
    {
        myname = this.gameObject.name;
        mynameNO2 = myname.Substring(2, 1);

        image01 = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mynameNO2 == "B")
        {
            if (!manager._bgm)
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
            if (manager._bgm)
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
            if (!manager._se)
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
            if (manager._se)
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
            if (!manager._zoom)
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
            if (manager._zoom)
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
        //if (!manager.pauseoption) return;
        ButtonClick();
    }

    private void ButtonClick()
    {
        if (mynameNO2 == "B")
        {
            manager._bgm = true;
        }
        else if (mynameNO2 == "b")
        {
            manager._bgm = false;
        }
        else if (mynameNO2 == "S")
        {
            manager._se = true;
        }
        else if (mynameNO2 == "s")
        {
            manager._se = false;
        }
        else if (mynameNO2 == "Z")
        {
            manager._zoom = true;
        }
        else if (mynameNO2 == "z")
        {
            manager._zoom = false;
        }
    }
}
