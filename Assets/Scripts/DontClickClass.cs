using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DontClickClass : MonoBehaviour
{
    public GameObject lockimage1;
    public GameObject lockimage2;
    public GameObject lockimage3;
    public GameObject lockimage4;
    public GameObject lockimage5;
    private void Awake()
    {

    }
    private void Update()
    {

        if (lockimage1.activeSelf || lockimage2.activeSelf || lockimage3.activeSelf || lockimage4.activeSelf
            || lockimage5.activeSelf)
        {
            var events = gameObject.GetComponent<EventTrigger>();
            events.enabled = false;
        }


        else if (!lockimage1.activeSelf && !lockimage2.activeSelf && !lockimage3.activeSelf && !lockimage4.activeSelf
            && !lockimage5.activeSelf)
        {
            var events = gameObject.GetComponent<EventTrigger>();
            events.enabled = true;
        }
    }
}
