using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraMovingScript : MonoBehaviour
{
    public GameObject player;
    public float moveSpeed = 3;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.y > transform.position.y)
        {
            transform.position = transform.position + (Vector3.up * moveSpeed) * Time.deltaTime;
        }
    }
}
