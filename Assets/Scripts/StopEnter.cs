using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopEnter : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;
    void Update()
    {
        if (panel1.activeSelf)
            panel2.SetActive(false);
        else if(!panel1.activeSelf)
        {
            panel2.SetActive(true);
        }
    }
}
