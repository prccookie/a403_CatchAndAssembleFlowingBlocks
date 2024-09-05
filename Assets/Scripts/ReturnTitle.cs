using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ReturnTitle : MonoBehaviour, IPointerClickHandler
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
        
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        Time.timeScale = 1.0f;
        manager.SceneToTitle();
    }
}
