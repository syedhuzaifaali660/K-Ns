using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    int speed = 25;
    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(0, 5f*Time.deltaTime * speed, 0.0f, Space.Self);

    }
}
