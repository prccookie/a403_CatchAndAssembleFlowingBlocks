using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Generater : MonoBehaviour
{
    //[SerializeField]
    private Manager myManager;
    //[SerializeField] 
    private Generater _me;


    //積み木オブジェクト用のスプライト
    [SerializeField]
    private Sprite[] tsumikiSprits = new Sprite[15];


    [SerializeField] private GameObject Tsumikis;//生成する積み木オブジェクト

    Vector2[] ikesu = new Vector2[5];//置き場配列
    [SerializeField]
    private GameObject[] ikesu_obj = new GameObject[5];

    [SerializeField] private GameObject workers;//生成する作業員オブジェクト

    private void Awake()
    {
        Workergenerate(1, 3.75f, 3);
        Workergenerate(2, 3.75f, -3);
        Workergenerate(3, 0, -3);
        Workergenerate(4, -3.75f, -3);
        Workergenerate(5, -3.75f, 3);
    }
    // Start is called before the first frame update
    void Start()
    {
        myManager = GetComponent<Manager>();
        _me = GetComponent<Generater>();
        ikesu[0] = ikesu_obj[0].transform.position;//置き場1
        ikesu[1] = ikesu_obj[1].transform.position;//置き場2
        ikesu[2] = ikesu_obj[2].transform.position;//置き場3
        ikesu[3] = ikesu_obj[3].transform.position;//置き場4
        ikesu[4] = ikesu_obj[4].transform.position;//置き場5
        //Tsumikigenerate(1, 1);
        Tsumikigenerate(2, 2);
        Tsumikigenerate(3, 3);
        //Tsumikigenerate(4, 4);
        //Tsumikigenerate(5, 5);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Tsumikigenerate(int n_ikesu, int n_neta)
    {
        //n_ikesuに対応する位置に、n_netaに対応する種類の積み木オブジェクトを生成
        GameObject tsumikiObject = Instantiate<GameObject>(Tsumikis, ikesu[n_ikesu - 1], Quaternion.identity);
        Sakana tsumikiScript; //呼ぶスクリプトにあだなをつける
        tsumikiScript = tsumikiObject.GetComponent<Sakana>();//生成した積み木オブジェクトにアセットされているスクリプトSakanaを呼び出す
        tsumikiScript.suisoNO = n_ikesu;//変数を引き継がせる
        tsumikiScript.netaNO = n_neta;
        tsumikiScript.manager = myManager;
        tsumikiScript.generater = _me;

        tsumikiScript.sakanaSprite = tsumikiSprits[n_neta];//スプライトを引き継がせる

    }

    public void Workergenerate(int i, float x, float y)
    {
        GameObject worker = Instantiate<GameObject>(workers, new Vector3(x, y, 0), Quaternion.identity);
        worker.name = "worker"+i; // クローンしたオブジェクトの名前を変更
    }
}
