using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Table : MonoBehaviour
{
    //public bool flag;
    string myTag;

    // Start is called before the first frame update
    void Start()
    {
        myTag = this.gameObject.tag;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //オブジェクトが離れたらタグを戻す
        this.gameObject.tag = myTag;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //オブジェクトが置かれたらタグを"Untagged"に変更、マウスを押している間はまだ置いていないと判断
        if (!Input.GetMouseButton(0))
        {
            this.gameObject.tag = "Untagged";
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        //オブジェクトが置かれたらタグを"Untagged"に変更、マウスを押している間はまだ置いていないと判断
        if (!Input.GetMouseButton(0))
        {
            this.gameObject.tag = "Untagged";
        }
    }
}
