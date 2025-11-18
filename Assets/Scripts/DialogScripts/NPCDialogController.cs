using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class NPCDialogController : MonoBehaviour
{
    
    public static NPCDialogController instance;

    [Header("UI Elements")]
    public GameObject dialogBox; // The dialog box UI
    public TMP_Text dialogText; // The text component for displaying dialog

    [Header("Dialog Data")]
    public string[] dialogLinesNPC1; 
    private int currentLineIndex = 0; // Tracks the current line of dialog

    private bool isDialogActive = false; // Tracks if dialog is currently active

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        dialogBox.SetActive(false); // Ensure the dialog box is hidden at the start
    }

    void Update()
    {
        if (isDialogActive && Input.GetKeyDown(KeyCode.Space)) // Advance dialog on spacebar press
        {
            AdvanceDialog();
        }
    }

    public void StartDialogue(string tag)
    {
    
        currentLineIndex = 0;
        isDialogActive = true;

        dialogBox.SetActive(true); 
        
        if(tag.Equals("NPC1", System.StringComparison.OrdinalIgnoreCase))
        {
             dialogText.text = dialogLinesNPC1[currentLineIndex];
        }
        // dialogText.text = dialogLinesNPC1[currentLineIndex]; 
    }

    private void AdvanceDialog()
    {
        currentLineIndex++;

        if (currentLineIndex < dialogLinesNPC1.Length)
        {
            dialogText.text = dialogLinesNPC1[currentLineIndex]; 
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        isDialogActive = false;
        dialogBox.SetActive(false);
    }
}
