using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Worker : MonoBehaviour
{
    public Manager manager;
    public Sprite[] tsumikiSprits = new Sprite[15];
    public Sprite[] kanseiSprits = new Sprite[21];
    private string myname;
    public int _worker;
    private int[] MyOrder = new int[4];

    private GameObject _person;
    private GameObject _images;

    private GameObject _Cir0;
    private GameObject _Cir1;
    private GameObject _Cir2;
    private GameObject _Cir3;
    private GameObject _Squ;
    private GameObject _Coli;
    private GameObject _Expl;

    private SpriteRenderer[] _sprite_C = new SpriteRenderer[4];
    private SpriteRenderer _sprite_Sq;

    private GameObject order0;
    private GameObject order1;
    private GameObject order2;
    private GameObject order3;

    private SpriteRenderer[] _sprite_O = new SpriteRenderer[4];

    float timer;

    private Person_Button person_button;
    [SerializeField]
    private Sprite monoc_shoumen;
    [SerializeField]
    private Sprite coler_shoumen;
    [SerializeField]
    private Sprite monoc_senaka;
    [SerializeField]
    private Sprite color_senaka;

    private void Awake()
    {

    }
    // Start is called before the first frame update
    void Start()
    {
        _person = transform.GetChild(0).gameObject;
        _images = transform.GetChild(1).gameObject;
        myname = this.gameObject.name;
        _worker = int.Parse(myname.Substring(6,1));
        _Cir0 = _images.GetComponent<Transform>().transform.GetChild(0).gameObject;
        _Cir1 = _images.GetComponent<Transform>().transform.GetChild(1).gameObject;
        _Cir2 = _images.GetComponent<Transform>().transform.GetChild(2).gameObject;
        _Cir3 = _images.GetComponent<Transform>().transform.GetChild(3).gameObject;
        _Squ = _images.GetComponent<Transform>().transform.GetChild(4).gameObject;
        _Coli = _images.GetComponent<Transform>().transform.GetChild(5).gameObject;
        _Expl = _images.GetComponent<Transform>().transform.GetChild(6).gameObject;
        _sprite_C[0] = _Cir0.GetComponent<SpriteRenderer>();
        _sprite_C[1] = _Cir1.GetComponent<SpriteRenderer>();
        _sprite_C[2] = _Cir2.GetComponent<SpriteRenderer>();
        _sprite_C[3] = _Cir3.GetComponent<SpriteRenderer>();
        _sprite_Sq = _Squ.GetComponent<SpriteRenderer>();
        _sprite_C[0].color = Color.clear;
        _sprite_C[1].color = Color.clear;
        _sprite_C[2].color = Color.clear;
        _sprite_C[3].color = Color.clear;
        _sprite_Sq.color = Color.clear;
        _Expl.SetActive(false);

        person_button = _person.GetComponent<Person_Button>();
        person_button.manager = manager;

        if (this.gameObject.transform.position.y < 0)
        {
            _images.transform.Rotate(new Vector3(0, 0, 180));//下側にいたら向きを反転させる
            _Squ.transform.rotation = Quaternion.identity;//スクウェアだけは向きを戻す

            person_button.waiting_f = monoc_senaka;
            person_button.doing_f = color_senaka;
            person_button.waiting_b = monoc_shoumen;
            person_button.doing_b = coler_shoumen;
        }
        else
        {
            person_button.waiting_f = monoc_shoumen;
            person_button.doing_f = coler_shoumen;
            person_button.waiting_b = monoc_senaka;
            person_button.doing_b = color_senaka;
        }

        order0 = Instantiate(_Cir0, _Cir0.transform.position, Quaternion.identity);
        order1 = Instantiate(_Cir1, _Cir1.transform.position, Quaternion.identity);
        order2 = Instantiate(_Cir2, _Cir2.transform.position, Quaternion.identity);
        order3 = Instantiate(_Cir3, _Cir3.transform.position, Quaternion.identity);
        _sprite_O[0] = order0.GetComponent<SpriteRenderer>();
        _sprite_O[1] = order1.GetComponent<SpriteRenderer>();
        _sprite_O[2] = order2.GetComponent<SpriteRenderer>();
        _sprite_O[3] = order3.GetComponent<SpriteRenderer>();
        _sprite_O[0].sortingOrder = 1;
        _sprite_O[1].sortingOrder = 1;
        _sprite_O[2].sortingOrder = 1;
        _sprite_O[3].sortingOrder = 1;
        order0.name = "order0"; // クローンしたオブジェクトの名前を変更
        order0.transform.parent = this.transform; // 親子関係にする
        order1.name = "order1";
        order1.transform.parent = this.transform;
        order2.name = "order2";
        order2.transform.parent = this.transform;
        order3.name = "order3";
        order3.transform.parent = this.transform;
        _Coli.name = _Coli.name + _worker;
        _person.name = _person.name + _worker;
        
        if(manager.level == 3)
        {
            //難易度むちゃのとき、17番の画像を11クリスマスツリーに変更
            kanseiSprits[17] = kanseiSprits[11];
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.order_bool[_worker])
        {
            for (int i = 0; i < 4; ++i)
            {
                MyOrder[i] = manager.order2[_worker, i];
                _sprite_O[i].sprite = tsumikiSprits[MyOrder[i]];
                if (MyOrder[i] == 0)
                {
                    _sprite_C[i].color = Color.clear;
                    _sprite_O[i].color = Color.clear;
                }
                else
                {
                    _sprite_C[i].color = Color.cyan;
                    _sprite_O[i].color = Color.white;
                }
            }
            manager.order_bool[_worker] = false;
        }
        if (manager.order_finish[_worker])
        {
            timer += Time.deltaTime;
            _Expl.SetActive(true);
            if(timer > 0.5f)
            {
                _sprite_Sq.sprite = kanseiSprits[manager.order[_worker]];
                _sprite_Sq.color = Color.white;
            }
            if (timer > 1)
            {
                _Expl.SetActive(false);
            }
            if (timer > 2)
            {
                _sprite_Sq.sprite = kanseiSprits[0];
                _sprite_Sq.color = Color.clear;
                timer = 0;
                manager.order_finish[_worker] = false;
                manager.NextOrder(_worker);
                manager.worker_mae[_worker] = true;
                manager.worker_tap[_worker] = true;
                manager.order_catch[_worker] = true;
            }
        }
        if (manager.worker_doing[_worker])
        {
            _Coli.SetActive(true);
        }
        if (!manager.worker_doing[_worker])
        {
            _Coli.SetActive(false);
        }
    }
}
