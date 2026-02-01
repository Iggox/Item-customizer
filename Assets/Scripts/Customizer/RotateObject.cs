using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RotateObject: MonoBehaviour
{
    public GameObject cafetera;
    private float speed = 0.1f;
    private bool RotateActive = false;
    private void Update()
    {
        if (RotateActive == true)
        {
            cafetera.GetComponent<Transform>().Rotate(0.0f, speed, 0.0f);
        } else if (RotateActive == false) {
            cafetera.GetComponent<Transform>().Rotate(0f, 0f, 0f);
        }
    }

    public void changeRotateActive()
    {
        RotateActive = (RotateActive == true) ? false : true;
    }


}
