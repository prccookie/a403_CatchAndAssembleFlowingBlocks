using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoomManager : MonoBehaviour
{
    [SerializeField]
    private Manager manager;
    [SerializeField]
    private GameObject wipe_0;
    [SerializeField]
    private GameObject wipe_1;
    [SerializeField]
    private GameObject wipe_2;
    [SerializeField]
    private GameObject wipe_3;
    RectTransform rect0;
    RectTransform rect1;
    RectTransform rect2;
    RectTransform rect3;

    float Aspect;
    float CanvasX;
    float CanvasY;
    float WipeWidth;
    // Start is called before the first frame update
    void Start()
    {
        rect0 = wipe_0.GetComponent<RectTransform>();
        rect1 = wipe_1.GetComponent<RectTransform>();
        rect2 = wipe_2.GetComponent<RectTransform>();
        rect3 = wipe_3.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        Aspect = 1.0f * Screen.width / Screen.height;
        CanvasY = 800.0f;
        CanvasX = CanvasY * Aspect;
        WipeWidth = CanvasX / 4;

        if (manager.cam_zoom == 0)
        {
            wipe_0.SetActive(false);
            wipe_1.SetActive(false);
            wipe_2.SetActive(false);
            wipe_3.SetActive(false);
        }
        if (manager.cam_zoom == 1)
        {
            wipe_0.SetActive(true);
            wipe_1.SetActive(true);
            wipe_2.SetActive(true);
            wipe_3.SetActive(true);
            rect0.anchoredPosition = Vector3.left * WipeWidth;
            rect3.anchoredPosition = Vector3.right * WipeWidth;
            rect0.sizeDelta = new Vector2(WipeWidth, WipeWidth * 192 / 260);
            rect1.sizeDelta = new Vector2(WipeWidth, WipeWidth * 192 / 260);
            rect2.sizeDelta = new Vector2(WipeWidth, WipeWidth * 192 / 260);
            rect3.sizeDelta = new Vector2(WipeWidth, WipeWidth * 192 / 260);
        }
    }
}
