using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Person_Button : MonoBehaviour, IPointerClickHandler
{
    //Camera _cam;
    public Manager manager;

    private SpriteRenderer spriteRenderer;
    public Sprite waiting_f;
    public Sprite doing_f;
    public Sprite waiting_b;
    public Sprite doing_b;

    //manager.worler_tap[_worker]; //trueのとき、タップが有効
    //manager.worler_doing[_worker]; //trueのとき、coliderが有効化する
    //manager.worler_mae[_worker]; //trueのとき、レーン向かって前を向く。falseだと背を向ける。

    private float timer = 0;

    private string myname;
    public int _worker;

    // Start is called before the first frame update
    void Start()
    {
        //_cam = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        myname = this.gameObject.name;
        _worker = int.Parse(myname.Substring(6, 1));
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.worker_doing[_worker])
        {
            timer += Time.deltaTime;
            if (timer > 3)
            {
                manager.worker_doing[_worker] = false;
                manager.worker_mae[_worker] = false;
                timer = 0;
            }
        }
        if (!manager.worker_doing[_worker] && !manager.worker_tap[_worker]) 
        {
            timer += Time.deltaTime;
            if (timer > 3)
            {
                manager.worker_tap[_worker] = true;
                manager.worker_mae[_worker] = true;
                timer = 0;
            }
        }
        //スプライト更新
        if (manager.worker_mae[_worker] && !(manager.worker_doing[_worker] || !manager.order_catch[_worker] || manager.order_finish[_worker]))
            spriteRenderer.sprite = waiting_f;
        if (!manager.worker_mae[_worker] && !(manager.worker_doing[_worker] || !manager.order_catch[_worker] || manager.order_finish[_worker]))
            spriteRenderer.sprite = waiting_b;
        if (manager.worker_mae[_worker] && (manager.worker_doing[_worker] || !manager.order_catch[_worker] || manager.order_finish[_worker]))
            spriteRenderer.sprite = doing_f;
        if (!manager.worker_mae[_worker] && (manager.worker_doing[_worker] || !manager.order_catch[_worker] || manager.order_finish[_worker]))
            spriteRenderer.sprite = doing_b;
        //部品を拾ったとき
        if (!manager.order_catch[_worker])
        {
            manager.worker_doing[_worker] = false;
            timer = 0;
        }
    }

    public void OnPointerClick(PointerEventData pointerData)
    {
        if (manager.playgame == 1 && !manager.pausegame)
        {
            //Debug.Log("clicked");
            if (manager.worker_tap[_worker] && manager.worker_mae[_worker])
            {
                manager.worker_tap[_worker] = false;
                manager.worker_doing[_worker] = true;
                timer = 0;
            }
        }
    }
}
