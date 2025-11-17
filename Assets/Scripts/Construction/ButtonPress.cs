using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class ButtonPress : MonoBehaviour
{

    public Sprite buttonDown;
   public Sprite buttonUp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Entered Trigger");
        if (collision.gameObject.tag == "Box")
        {
            Debug.Log("Button Pressed");
            gameObject.GetComponent<SpriteRenderer>().sprite = buttonDown;
            // Add your button press logic here
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Exited Trigger");
        if (collision.gameObject.tag == "Box")
        {
            Debug.Log("Button Released");
            gameObject.GetComponent<SpriteRenderer>().sprite = buttonUp;
            // Add your button release logic here
        }
    }
}
