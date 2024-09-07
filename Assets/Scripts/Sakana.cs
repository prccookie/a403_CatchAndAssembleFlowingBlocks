using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.VisualScripting;
using UnityEngine;

public class Sakana : MonoBehaviour
{
    private SpriteRenderer sushiRenderer;
    [System.NonSerialized]
    public Sprite sakanaSprite;
    [System.NonSerialized]
    public Sprite sashimiSprite;
    [System.NonSerialized]
    public Sprite sushiSprite;
    [System.NonSerialized]
    public Sprite saraSprite;

    [System.NonSerialized]
    public Manager manager;
    [System.NonSerialized]
    public Generater generater;

    Vector2 p1; //現在位置、常時更新

    Vector2 return_point;//帰還位置
    Vector2 next_point;//次の目的地
    GameObject next_object;//次の目的地
    GameObject[] conv_objects = new GameObject[2];//目的地コンベア
    int conv_LR;//0:左、1:右
    bool b1 = false;
    bool b2 = false;

    Vector2 table1_1;//目的地1
    Vector2 table1_2;//目的地1b
    Vector2 table2_1;//目的地2
    Vector2 table2_2;//目的地2b

    //GameObject[] table3s = new GameObject[6];

    float timer;

    int status;//状態フラグ
    int on_trig;//接触フラグ
    public int suisoNO;//積み木出現位置ナンバー、生成時に代入
    public int netaNO;//積み木種類ナンバー、生成時に代入
    int tableNO;//注文先食卓ナンバー

    bool return_move = false;//帰還中フラグ、ONのとき帰還行動をする
    Vector2 return_v;

    int life = 4;//ライフ、半周ごとに1減少、0になるとDestroy

    // Start is called before the first frame update
    void Start()
    {
        sushiRenderer = GetComponent<SpriteRenderer>();
        return_point = this.transform.position;//帰還位置を初期位置に設定
        next_point = table1_1;//目的地を設定

        sushiRenderer.sprite = sakanaSprite;//画像を更新


        status = 0;//積み木の状態、どこにいるか
        on_trig = 0;//同上、どこと接しているか

        table1_1 = manager.Table1_1.transform.position;
        table1_2 = manager.Table1_2.transform.position;

        table2_1 = manager.Table2_1.transform.position;
        table2_2 = manager.Table2_2.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        p1 = this.transform.position;

        conv_objects[0] = manager.Conveyor_L;
        conv_objects[1] = manager.Conveyor_R;
        if (on_trig == 0)
        {
            if (status == 0)
            {
                if (this.transform.position.x > 0)
                {
                    return_point = this.gameObject.transform.position;//帰還位置を更新
                    next_point = table1_1;//目的地を更新
                    next_object = manager.Table1_1;
                    conv_LR = 1;
                }
                else
                {
                    return_point = this.gameObject.transform.position;//帰還位置を更新
                    next_point = table1_2;//目的地を更新
                    next_object = manager.Table1_2;
                    conv_LR = 0;
                }
                status++;
            }
            else if (status == 1)
            {
                timer += Time.deltaTime;
                //目的地のタグを確認
                if (next_object.tag != "Table1" && !b1)
                {
                    timer = 0;
                }
                else if (next_object.tag == "Table1")
                    b1 = true;
                //目的地へ移動
                this.transform.position = return_point + (next_point - return_point) * Mathf.Clamp(2 * (timer - 0.5f), 0.0f, 1.0f);
                if (timer >= 1.0f)
                {
                    on_trig++;
                    timer = 0;
                }
            }
            else
            {
                //on_trigが0のままstatusが2以上になるのは、本来はありえない 
                //ありえないので生成しなおす
                generater.Tsumikigenerate(suisoNO, netaNO);
                Debug.Log("生成しなおす");
                Destroy(this.gameObject);
            }
        }
        if (on_trig == 1)
        {
            //アニメーション停止
            this.gameObject.transform.eulerAngles = new Vector3(0, 0, 0);
            timer += Time.deltaTime;
            if (status == 1)
            {
                if (this.transform.position.x > 0)
                {
                    return_point = table1_1;//帰還位置を更新
                    next_point = table2_1;//目的地を更新
                    next_object = manager.Table2_1;
                    conv_LR = 1;
                }
                else
                {
                    return_point = table1_2;//帰還位置を更新
                    next_point = table2_2;//目的地を更新
                    next_object = manager.Table2_2;
                    conv_LR = 0;
                }

                //（帰還位置に更新された）目的地の中央へ移動
                transform.position = return_point;
                status++;
                timer = 0;
            }
            else if (status == 2)
            {
                //目的地のタグを確認
                if (next_object.tag != "Table2" && !b2)
                {
                    timer = 0;
                }
                else if (next_object.tag == "Table2")
                    b2 = true;
                //目的地へ移動
                this.transform.position = return_point + (next_point - return_point) * Mathf.Clamp(2 * timer, 0.0f, 1.0f);
                if (timer >= 0.5f)
                {
                    status++;
                    timer = 0;
                }
            }
            else if (status == 3)
            {
                if (this.transform.position.x > 0)
                {
                    return_point = table2_1;//帰還位置を更新
                                            //next_point = next3_1;//目的地を更新
                }
                else
                {
                    return_point = table2_2;//帰還位置を更新
                                            //next_point = next3_2;//目的地を更新
                }

                //（帰還位置に更新された）目的地の中央へ移動
                transform.position = return_point;
                status++;
                timer = 0;
                //次の積み木を生成
                //置き場ナンバーは引き継ぐ、部品の種類は現在の注文からランダムで決定
                int neo_neta = manager.order2[Random.Range(0, 6), Random.Range(0, 4)];
                //選択された注文状況が「完了」だった場合は再抽選
                if (neo_neta == 0)
                {
                    neo_neta = manager.order2[Random.Range(0, 6), Random.Range(0, 4)];
                }
                //再抽選しても現在の注文状況が「完了」だった場合はランダムで決定
                if (neo_neta == 0)
                {
                    neo_neta = Random.Range(manager.buhin_min, manager.buhin_max + 1);
                }
                generater.Tsumikigenerate(suisoNO, neo_neta);
            }
            else if (status == 4)
            {
                //コンベアの状態を確認
                if (conv_objects[conv_LR].transform.childCount == 0)
                {
                    //コンベアの子オブジェクトになる
                    transform.parent = conv_objects[conv_LR].transform;
                    return_point = this.transform.localPosition;
                    next_point = this.transform.parent.position;
                    //transform.localPosition = new Vector2(0,0);
                    status++;
                    timer = 0;
                }
            }
            else if (status == 5)
            {
                //ローカル座標(0,0)へ移動
                transform.localPosition = return_point - return_point * Mathf.Clamp(2 * timer, 0.0f, 1.0f);
            }
            else if (status == 6)
            {
                //ローカル座標(0,0)へ移動
                transform.localPosition = return_point - return_point * Mathf.Clamp(2 * timer, 0.0f, 1.0f);
                if(timer >= 0.7f)
                {
                    //sushiRenderer.sprite = saraSprite;
                    //作業場の子オブジェクトにする
                    transform.parent = this.transform.parent.gameObject.transform.GetChild(1).gameObject.transform.GetChild(4).gameObject.transform.GetChild(manager.order_volum[tableNO]-1).transform;
                    return_point = this.transform.localPosition;
                    next_point = this.transform.parent.position;
                    manager.worker_mae[tableNO] = false;
                    status++;
                    timer = 0;
                }
            }
            else if (status == 7)
            {
                //作業場へ移動
                transform.localPosition = return_point - return_point * Mathf.Clamp(2 * timer, 0.0f, 1.0f);
                transform.localScale = (2 - Mathf.Clamp(2 * timer, 0.0f, 0.6f)) *(Vector3.one);
                if (timer >= 0.5f)
                {
                    manager.order_volum[tableNO]--;
                    status++;
                    on_trig++;
                    timer = 0;
                    if (manager.order_volum[tableNO] != 0)
                    {
                        manager.worker_mae[tableNO] = true;
                        manager.worker_tap[tableNO] = true;
                        manager.order_catch[tableNO] = true;
                    }
                }
            }
        }
        else if (on_trig == 2)
        {
            if (status == 8)
            {
                if (manager.order_volum[tableNO] == 0)
                {
                    timer += Time.deltaTime;
                    if (timer >= 1.5f)
                    {
                        SoundManager.Instance.Play("ポン");
                        manager.score++;
                        Destroy(gameObject);
                    }
                    if (timer >= 1.0f)
                    {
                        manager.order_finish[tableNO] = true;
                    }
                }
            }
        }

        if (return_move) 
        {
            return_v = return_point - (Vector2)this.transform.position;//現在の位置から、帰還位置まで進むベクトル
            transform.position = (Vector2)transform.position + return_v * Time.deltaTime * 20;
            //近づいたら到着とみなす
            if(return_v.magnitude < 0.5f)
            {
                transform.position = return_point;
                return_move = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        string[] tags = new string[] { "Table1"/*, "Table2", "Table3" */};

        foreach (string tag in tags)
        {
            if (collision.gameObject.CompareTag(tag))
            {
                //目的地から離れた
                on_trig = 0;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (timer == 0)
        {
            //触れている目的地を判断
            if (collision.gameObject.tag == "Table1")
            {
                on_trig = 1;
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //
        if (collision.gameObject.tag == "Damaged")
        {
            life--;
            if (life <= 0)
                Destroy(this.gameObject);
        }
            if (status == 5)
        {
            //コンベアでお客の前に運ばれたとき
            if (collision.gameObject.tag == "Customer")
            {
                //お客の番号を確認
                string yourname = collision.gameObject.name;
                string yournameNO1 = yourname.Substring(9, 1);
                int yourNO = int.Parse(yournameNO1);
                if (manager.order_catch[yourNO] == false)
                    return;
                //注文内容と照合する
                for (int i = 0; i < 4; ++i)
                {
                    if (netaNO == manager.order2[yourNO, i])
                    {
                        //作業員の子オブジェクトになる
                        transform.parent = collision.gameObject.transform.parent.gameObject.transform.parent.gameObject.transform;
                        return_point = this.transform.localPosition;
                        next_point = this.transform.parent.position;
                        tableNO = yourNO;
                        manager.order2[yourNO, i] = 0;
                        manager.order_bool[yourNO] = true;
                        manager.order_catch[yourNO] = false;
                        timer = 0;
                        status++;
                    }
                }
            }
        }
    }
}
