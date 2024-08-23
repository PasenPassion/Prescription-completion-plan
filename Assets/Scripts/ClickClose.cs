using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickClose : MonoBehaviour
{
    public GameObject panel;
   
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            panel.SetActive(false);
    }
}
