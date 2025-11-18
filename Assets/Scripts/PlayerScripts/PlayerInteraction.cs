using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerInteraction : MonoBehaviour
{
    private bool inRange;
    private string currentNPC;
    NPCDialogController npcDialogController;
    void Start()
    {
        npcDialogController = FindObjectOfType<NPCDialogController>();
    }


    void Update()
    {
        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Player interacted with NPC1");
            NPCDialogController.instance.StartDialogue(currentNPC);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {    
            inRange = true;
            currentNPC = other.gameObject.tag; 
     }

    private void OnTriggerExit2D(Collider2D other){
            inRange = false;
            currentNPC = null;
    }
        
 }

