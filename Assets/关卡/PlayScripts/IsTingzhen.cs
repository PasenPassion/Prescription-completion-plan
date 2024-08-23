using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsTingzhen : MonoBehaviour
{
    public static bool play = false;
    public GameObject panel;

    void Update()
    {
        if (play)
            panel.SetActive(true);
        else
        {
            panel.SetActive(false);
        }

    }
}
