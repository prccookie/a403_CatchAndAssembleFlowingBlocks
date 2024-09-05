using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Vector2 p1;//プレイヤーの中心座標、可変
    Vector2 p2;//生肉皿の中心座標、固定
    Vector2 p3;//コンロの中心座標、固定 
    float r1 = 1.0f / 2;//プレイヤーの半径
    float r2 = 5.5f / 2;//生肉皿の半径
    float r3 = 5.5f / 2;//コンロの半径

    Vector2 dir2;//p1 - p2 プレイヤーと生肉皿の距離・方向
    Vector2 dir3;//p1 - p3 プレイヤーとコンロの距離・方向

    float d2; //dir2の距離のみ
    float d3; //dir3の距離のみ

    float timer2 = 0;//生肉皿タイマー
    float timer3 = 0;//コンロタイマー

    [SerializeField] GameObject r_meat;//掴んだ生肉画像
    bool flag_meat;//掴んだ生肉フラグ

    [SerializeField] GameObject b_meat;//コンロに置いた肉オブジェクト

    // Start is called before the first frame update
    void Start()
    {
        p2 = new Vector2(5.0f, -0.6f);
        p3 = new Vector2(-5.0f, -0.6f);

        this.r_meat.SetActive(false);
        flag_meat = false;
    }

    // Update is called once per frame
    void Update()
    {
        p1 = transform.position;
        dir2 = p1 - p2;
        d2 = dir2.magnitude;
        dir3 = p1 - p3;
        d3 = dir3.magnitude;

        if (d2 < r2 - (r1 / 2) && !flag_meat) 
        {
            //DaDで生肉皿に位置があった、触れたではなく入ったにしたかったが、入ったにすると判定が厳しかったので/2して判定を甘くする
            //Debug.Log("肉を掴んでます");
            timer2 += Time.deltaTime;
        }
        else if (d3  < r3 - (r1 / 2) && flag_meat)
        {
            //DaDでコンロに位置があった、触れたではなく入った
            //Debug.Log("肉を焼いてます");
            timer3 += Time.deltaTime;
        }
        else
        {
            //皿とコンロのどちらとも離れている
            //Debug.Log("");
            timer2 = 0;
            timer3 = 0;
        }

        if (timer2 > 0.5f)
        {
            //肉を掴む
            this.r_meat.SetActive(true);
            flag_meat = true;
        }
        if (timer3 > 0.5f)
        {
            //肉をコンロに置く
            this.r_meat.SetActive(false);
            flag_meat = false;
            Instantiate(b_meat,transform.position, Quaternion.identity);
        }
    }
}
