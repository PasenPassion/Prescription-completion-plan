using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class JieSuo : MonoBehaviour
{
    public GameObject panel;

    private void Update()
    {
        
        if (Suo1.open >= 10)
            panel.SetActive(false);
    }
}
