using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawnerScript : MonoBehaviour
{
    public GameObject tile;
    public int spawnRate = 2;
    public float timer = 0;
    public GameObject cam;
    public LogicScript logic;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            if (logic.isAlive)
            {
                transform.position = new Vector3(Random.Range(-5,4), cam.transform.position.y + 10, 1);
                Instantiate(tile, transform.position, transform.rotation);
                timer = 0;
            }
        }

    }
}
