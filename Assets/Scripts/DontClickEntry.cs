using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontClickEntry : MonoBehaviour
{

    public Entry entry;
    public GameObject lockimage;

    private void Update()
    {
        if (lockimage.activeSelf)
            entry.enabled = false;
        else if (!lockimage.activeSelf)
        {
            entry.enabled = true;
        }
    }
}
