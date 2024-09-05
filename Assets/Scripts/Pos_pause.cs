using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Pos_pause : MonoBehaviour
{
    [SerializeField]
    private Manager manager;
    [SerializeField]
    private GameObject Pos1;
    [SerializeField]
    private GameObject Pos2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!manager._zoom)
        {
            this.transform.position = Pos1.transform.position;
            this.transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
        else if (manager._zoom)
        {
            this.transform.position = Pos2.transform.position;
            this.transform.localRotation = Quaternion.Euler(0, 0, -90);
        }
    }
}
