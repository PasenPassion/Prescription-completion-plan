using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeClass : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;

    public void Click()
    {
        if (!panel1.activeSelf)
        {
            panel1.SetActive(true);
            panel2.SetActive(false);
        }
    }
}
