using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    public bool always = false;
    public bool flip = true;
    
    void Awake()
    {
        if (flip) transform.LookAt(Camera.main.transform, Vector3.down);
        if (!flip) transform.LookAt(Camera.main.transform, Vector3.up);
    }

    // Update is called once per frame
    void Update()
    {
        if (always) {
            if (flip) transform.LookAt(Camera.main.transform, Vector3.down);
            if (!flip) transform.LookAt(Camera.main.transform, Vector3.up);
        }
    }
}
