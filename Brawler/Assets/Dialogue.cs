using UnityEngine;
using System.Collections;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public string npcName = "Sue";

    [System.Serializable]
    public class DialogueEntry
    {
        public string text;
        public float speed = 0.05f; // this gets set to 0 in the editor so we have to use defaultspeed
    }

    private float defaultSpeed = 0.03f;
    public float playerDistanceCancel = 5f;

    public DialogueEntry[] dialogueLines;
    public GameObject dialogueBox;
    public TMP_Text dialogueText;
    public TMP_Text nameplateText;

    private int currentLineIndex = 0;
    private bool isTyping = false;

    private GameObject playerInteracting;
    private Vector3 playerStartPos;
    private Vector3 playerPos;

    public void OnInteract(GameObject player)
    {
        playerInteracting = player;

        // Debug.Log(player.name);
        // dialogueBox = player.transform.Find("DialogueBox").gameObject;
        // dialogueText = dialogueBox.transform.Find("DialogueText").GetComponent<TMP_Text>();
        // nameplateText = dialogueBox.transform.Find("NameplateText").GetComponent<TMP_Text>();

        playerStartPos = playerInteracting.transform.position;

        if (currentLineIndex < dialogueLines.Length)
        {
            if (isTyping)
            {
                // If currently typing, complete the current line instantly
                StopAllCoroutines();
                dialogueText.text = dialogueLines[currentLineIndex].text;
                isTyping = false;
                currentLineIndex++;
            }
            else
            {
                // Start typing the next line
                StartCoroutine(TypeDialogue(dialogueLines[currentLineIndex]));
                // StartCoroutine(ShowBox());
            }
        }
        else
        {
            // We interacted but no dialogue left
            ExitConversation();
        }
    }

    private void Update()
    {
        if (playerInteracting)
        {
            if (Vector3.Distance(playerInteracting.transform.position, playerStartPos) > playerDistanceCancel)
            {
                ExitConversation();
            }
        }
    }

    private void ExitConversation()
    {
        playerInteracting = null;
        StopAllCoroutines();
        isTyping = false;
        dialogueBox.SetActive(false);
    }


    private IEnumerator TypeDialogue(DialogueEntry entry)
    {
        dialogueBox.SetActive(true);
        if (entry.speed == 0) entry.speed = defaultSpeed;
        isTyping = true;
        dialogueText.text = "";
        nameplateText.text = npcName;
        float speedHold = entry.speed;
        
        foreach (char letter in entry.text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(entry.speed);

            // if the character is a period, wait a little longer
            if (letter.ToString() == ".") {
                speedHold = entry.speed;
                entry.speed = 0.2f;
            }
            // when we reach a space, set the speed back to what it was
            if (letter.ToString() == " ") entry.speed = speedHold;
        }

        currentLineIndex++;
        isTyping = false;
    }


    private float hidePosY = -500;
    private float hideLerpDuration = 0.3f;

    private IEnumerator ShowBox()
    {
        RectTransform rt = dialogueBox.GetComponent<RectTransform>();
        Vector3 startPos = rt.position + new Vector3(0, hidePosY, 0);
        Vector3 endPos = rt.position;
        
        dialogueBox.SetActive(true);
        float elapsedTime = 0f;

        while (elapsedTime < hideLerpDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / hideLerpDuration;
            rt.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        rt.position = endPos;
    }

    private IEnumerator HideBox()
    {
        RectTransform rt = dialogueBox.GetComponent<RectTransform>();
        Vector3 startPos = rt.position;
        Vector3 endPos = rt.position + new Vector3(0, hidePosY, 0);
        
        float elapsedTime = 0f;

        while (elapsedTime < hideLerpDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / hideLerpDuration;
            rt.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        rt.position = endPos;
        dialogueBox.SetActive(false);
    }
}
