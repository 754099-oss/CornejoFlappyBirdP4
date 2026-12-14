using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chirp : MonoBehaviour
{

    //Create the variable for the bird
    private Rigidbody2D rb2d;
    public float upForce = 200f;

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Check if the player presses the space bar or clicks the mouse button for movement 
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            //Reset the velocity of the bird to zero
            rb2d.AddForce(new Vector2(0, upForce));
        }
    }
}

