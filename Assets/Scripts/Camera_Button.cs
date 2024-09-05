using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Camera_Button : MonoBehaviour, IPointerClickHandler
{
    Camera _cam;
    [SerializeField]
    private Manager manager;
    private SpriteRenderer spriteRenderer;
    private Image image01;
    private string myname;
    private int myid = 100;
    //private Color Mycolor;
    // Start is called before the first frame update
    void Start()
    {
        myname = this.gameObject.name;
        _cam = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        image01 = GetComponent<Image>();
        //Mycolor = spriteRenderer.color;
        if (myname == "Camera_Button0")
            myid = 0;
        if (myname == "Camera_Button1")
            myid = 1;
        if (myname == "zoom")
            myid = 10;
    }

    // Update is called once per frame
    void Update()
    {
        if (myid == 10)
        {
            if (manager.cam_zoom == 0)
                image01.color = Color.white;
            if (manager.cam_zoom == 1)
                image01.color = Color.blue;
        }
        else if (myid == manager.cam_zoom)
            spriteRenderer.color = Color.yellow;
        else
            spriteRenderer.color = Color.black;
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if (myid == 10)
        {
            if (manager.cam_zoom == 1)
            {
                _cam.orthographicSize = 5.0f;
                _cam.transform.position = new Vector3(0, 0, -10);
                manager.cam_zoom = 0;
            }
            else if (manager.cam_zoom == 0)
            {
                _cam.orthographicSize = Mathf.Clamp(((float)Screen.height / (float)Screen.width / 0.15f), 3.75f, 5.0f);
                _cam.transform.position = new Vector3(0, (float)Screen.height / (float)Screen.width * 1.77f - 3.8f, -10);
                manager.cam_zoom = 1;
            }
        }
        else if (manager.playgame == 1)
        {
            if (manager.cam_zoom == 1 && myname == "Camera_Button0")
            {
                _cam.orthographicSize = 5.0f;
                _cam.transform.position = new Vector3(0, 0, -10);
                manager.cam_zoom = 0;
            }
            if (manager.cam_zoom == 0 && myname == "Camera_Button1")
            {
                _cam.orthographicSize = Mathf.Clamp(((float)Screen.height / (float)Screen.width / 0.15f), 3.75f, 5.0f);
                _cam.transform.position = new Vector3(0, (float)Screen.height / (float)Screen.width * 1.77f - 3.8f, -10);
                manager.cam_zoom = 1;
            }
            Debug.Log("Screen.height:" + Screen.height + ", Screen.width:" + Screen.width + ", Aspect:" + 1.0f * Screen.height / Screen.width + " , " + 1.0f * Screen.width / Screen.height);
            //アスペクト比0.75:全体時ギリギリ、拡大不可 0.695:拡大まだ不可 0.562:拡大しても左右が映る 0.50~0.462:拡大しても左右が余る
            //答え：アスペクト比÷0.15をカメラサイズにする。ただし3.75を下限とする。
            //アスペクト比0.75のときは、カメラ位置y=-2.5f程度が妥当 0.8:-2.4f  0.625:-2.6f 0.56:-2.75f 0.462:-3f
            //答え：アスペクト比*1.77-3.8     
        }
    }
}
