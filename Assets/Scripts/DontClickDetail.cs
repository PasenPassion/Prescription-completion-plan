using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontClickDetail : MonoBehaviour
{

    public Detail detail;
    public GameObject lockimage;

    private void Update()
    {
        if (lockimage.activeSelf)
            detail.enabled = false;
        else if (!lockimage.activeSelf)
        {
            detail.enabled = true;
        }
    }
}
