using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Xinshou : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;
    public GameObject panel4;

    public void ClickLeft()
    {
        if (panel2.activeSelf)
        {
            panel2.SetActive(false);
            panel1.SetActive(true);
        }
        if (panel3.activeSelf)
        {
            panel3.SetActive(false);
            panel2.SetActive(true);
        }
        if (panel4.activeSelf)
        {
            panel4.SetActive(false);
            panel3.SetActive(true);
        }
    }
    public void ClickRight()
    {
        if (panel3.activeSelf)
        {
            panel3.SetActive(false);
            panel4.SetActive(true);
        }

        if (panel2.activeSelf)
        {
            panel2.SetActive(false);
            panel3.SetActive(true);
        }
        if (panel1.activeSelf)
        {
            panel1.SetActive(false);
            panel2.SetActive(true);
        }
        
    }

}
