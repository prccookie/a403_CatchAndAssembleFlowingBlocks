using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Pause_on : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    private Manager manager;
    [SerializeField]
    private GameObject Board;
    private string myname;
    // Start is called before the first frame update
    void OnEnable()
    {
        myname = this.gameObject.name;
        //if (myname == "pause")
        //    Board.SetActive(false);
        //else if (myname == "option")
        //    Board.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPointerClick(PointerEventData pointerData)
    {
        if(manager.playgame == 1 && !manager.pauseoption)
        {
            if (!manager.pausegame && myname == "pause")
            {
                Board.SetActive(true);
                manager.pausegame = true;
                Time.timeScale = 0.0f;
            }
            if (manager.pausegame && myname == "pause_off")
            {
                manager.pausegame = false;
                Time.timeScale = 1.0f;
                Board.SetActive(false);
            }
            if (manager.pausegame && myname == "option")
            {
                Board.SetActive(true);
                manager.pauseoption = true;
            }
        }
        if (manager.playgame == 1 && manager.pauseoption)
        {
            if (manager.pausegame && myname == "option_off")
            {
                manager.pauseoption = false;
                Board.SetActive(false);
            }
        }
    }

}
