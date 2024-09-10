using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carier : MonoBehaviour
{
    [SerializeField]
    private Manager manager;
    private SpriteRenderer spriteRenderer;
    private Color Mycolor;
    private string Myname;
    public float Mytimer = 0;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Mycolor = spriteRenderer.color;
        Myname = this.gameObject.name;
        Myname = Myname.Substring(10, 2);
        Mytimer = float.Parse(Myname);
    }

    // Update is called once per frame
    void Update()
    {
        float clampedPosX = Mathf.Clamp(transform.localPosition.x, -6.0f, 6.0f);
        float clampedPosY = Mathf.Clamp(transform.localPosition.y, -2.0f, 2.0f);
        transform.localPosition = new Vector2(clampedPosX, clampedPosY);
        /*
        if(transform.localPosition.x <= -6.0 && transform.localPosition.y < 2.0)
        {
            this.gameObject.transform.position += transform.up * Time.deltaTime * 2;
        }
        else if (transform.localPosition.y >= 2.0 && transform.localPosition.x < 6.0)
        {
            this.gameObject.transform.position += transform.right * Time.deltaTime * 2;
        }
        else if (transform.localPosition.x >= 6.0 && transform.localPosition.y > -2.0)
        {
            this.gameObject.transform.position -= transform.up * Time.deltaTime * 2;
        }
        else if (transform.localPosition.y <= -2.0 && transform.localPosition.x > -6.0)
        {
            this.gameObject.transform.position -= transform.right * Time.deltaTime * 2;
        }
        */
        if (transform.localPosition.x == -6.0 && Mathf.Abs(transform.localPosition.y + 1.2f) < 0.1f)
        {
            manager.Conveyor_L = this.gameObject;
        }
        else if (transform.localPosition.x == 6.0 && Mathf.Abs(transform.localPosition.y - 1.2f) < 0.1f)
        {
            manager.Conveyor_R = this.gameObject;
        }

        //if(manager.Conveyor_L == this.gameObject)
        //spriteRenderer.color = Color.red;
        //else if (manager.Conveyor_R == this.gameObject)
        //spriteRenderer.color = Color.yellow;
        //else
        //spriteRenderer.color = Mycolor;

        Mytimer -= Time.deltaTime * 2;
        if (Mytimer < 0)
        {
            Mytimer += 32;
        }
        else if (Mytimer < 4)
        {
            this.gameObject.transform.position = new Vector2(-6, 2 - Mytimer);
        }
        else if (Mytimer < 16)
        {
            this.gameObject.transform.position = new Vector2(Mytimer - 10, -2);
        }
        else if (Mytimer < 20)
        {
            this.gameObject.transform.position = new Vector2(6, Mytimer - 18);
        }
        else if (Mytimer < 32)
        {
            this.gameObject.transform.position = new Vector2(26 - Mytimer, 2);
        }
    }
}
