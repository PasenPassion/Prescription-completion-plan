using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MakerName : MonoBehaviour
{
    public GameObject panel;

    public void Click()
    {
        panel.SetActive(true);
    }


}
