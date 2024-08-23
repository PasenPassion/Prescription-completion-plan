using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DontClickYao : MonoBehaviour
{
    public GameObject lockimage;
    public GameObject Liang;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (lockimage.activeSelf)
        {
            Liang.SetActive(false);
            var events = gameObject.GetComponent<EventTrigger>();
            events.enabled = false;
        }
        else
        {
            var events = gameObject.GetComponent<EventTrigger>();
            events.enabled = true;
        }
    }
}
