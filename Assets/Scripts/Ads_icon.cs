using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ads_icon : MonoBehaviour
{
    [SerializeField]
    private Manager manager;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (manager.AdsCount < 4)
        {
            Destroy(this.gameObject);
        }
    }
}
