using UnityEngine;
using System.Collections;
using System.Linq;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    [System.Serializable]
    public class DialogueEntry
    {
        public string text;
        public float speed = 0.05f; // Default text speed
    }

    public DialogueEntry[] dialogueLines;
    public Text dialogueText;

    private int currentLineIndex = 0;
    private bool isTyping = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) // Interaction key
        {
            if (!isTyping)
            {
                if (currentLineIndex < dialogueLines.Length)
                {
                    StartCoroutine(TypeDialogue(dialogueLines[currentLineIndex]));
                    currentLineIndex++;
                }
                else
                {
                    dialogueText.text = ""; // Clear text when dialogue ends
                    currentLineIndex = 0; // Reset for next interaction
                }
            }
        }
    }

    private IEnumerator TypeDialogue(DialogueEntry entry)
    {
        isTyping = true;
        dialogueText.text = "";
        
        foreach (char letter in entry.text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(entry.speed);
        }
        
        isTyping = false;
    }
}
