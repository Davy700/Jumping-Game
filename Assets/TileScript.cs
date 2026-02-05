using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class TileScript : MonoBehaviour
{
    public float timer = 0;
    public double wait = 0.5;
    private bool isCollided = false;
    public LogicScript logic;
    public GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        if (logic.isAlive) 
        {
            logic.addScore(1);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (isCollided)
        {
            if (timer < wait)
            {
                timer += Time.deltaTime;
            }
            else
            {
                this.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
                isCollided = false;
                if (transform.position.y > Camera.main.transform.position.y + 9)
                {
                    logic.gameOver();
                }
            }
        }
        if (transform.position.y < Camera.main.transform.position.y - 12 || transform.position.y > Camera.main.transform.position.y + 11)
        {
            Destroy(this.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.gameObject.layer == 6)
        {
            isCollided = true;

        }
    }
}
