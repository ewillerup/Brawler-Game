using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UpdateText : MonoBehaviour
{
    // Start is called before the first frame update
    public void TextUpdate(string text)
    {
        GetComponent<TextMeshProUGUI>().text = text;
    }
}
