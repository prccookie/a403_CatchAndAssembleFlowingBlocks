using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ads_icon : MonoBehaviour
{
    [SerializeField]
    private Manager manager;
    private Image image;
    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (manager.AdsCount < 5)
        {
            image.color = Color.clear;
        }
        else
            image.color = Color.white;
    }
}
