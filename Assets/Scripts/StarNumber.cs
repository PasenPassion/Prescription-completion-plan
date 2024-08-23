using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarNumber : MonoBehaviour
{
    private int x = 0;
    void Update()
    {
        if (gameObject.activeSelf&&x==0)
        {
            Suo1.open++;
            x = 1;
        }
    }
}
