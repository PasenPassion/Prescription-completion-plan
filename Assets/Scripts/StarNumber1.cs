using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarNumber1 : MonoBehaviour
{
    private int x = 0;
    void Update()
    {
        if (gameObject.activeSelf&&x==0)
        {
            Suo2.open++;
            x = 1;
        }
    }
}
