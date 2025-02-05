using UnityEngine;

public class HideAtStart : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Time.timeSinceLevelLoad < 0.1f)
        {
            gameObject.SetActive(false);
        }
    }
}
