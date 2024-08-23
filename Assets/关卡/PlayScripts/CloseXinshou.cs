using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseXinshou : MonoBehaviour
{
    public GameObject panel;

    public void Click()
    {
        if(panel.activeSelf)
        panel.SetActive(false);
    }
}
