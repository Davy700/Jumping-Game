using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class characterScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float jumpStrength = 15;
    public float moveSpeed = 5;
    public bool jumpAllowed = false;
    public Vector2 boxSize;
    public float castDistance;
    public LayerMask groundLayer;
    public LogicScript logic;
    // Start is called before the first frame update
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (logic.isAlive)
        {
            if (Input.GetKey(KeyCode.A))
            {
                transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.position = transform.position + (Vector3.right * moveSpeed) * Time.deltaTime;
            }
            if (isGrounded() && Input.GetKey(KeyCode.Space))
            {
                myRigidbody.velocity = Vector2.up * jumpStrength;
            }
            if (transform.position.y < Camera.main.transform.position.y - 11)
            {
                logic.gameOver();
            }
        }

    }

    // private void OnCollisionEnter2D(Collision2D collision) 
    // {
    //     jumpAllowed = true;

    // }
    // private void OnCollisionExit2D(Collision2D other) {
    //     jumpAllowed = false;
    // }

    public bool isGrounded()
    {
        if (Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private void OnDrawGizmos() 
    {
        Gizmos.DrawWireCube(transform.position-transform.up * castDistance, boxSize);
    }
}
