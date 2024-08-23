using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RaySwitch : MonoBehaviour
{
    public new GameObject camera;
    public GameObject Kaizhen;
    public GameObject Tingzhen;
    public GameObject Wenzhen;
    public bool hasChange = false;
    private void Start()
    {
        
    }
    private void Update()
    {
        var Ray = camera.GetComponent<Physics2DRaycaster>();
        if (Kaizhen.activeSelf || Tingzhen.activeSelf || Wenzhen.activeSelf)
        {
            Ray.enabled = false;
            hasChange = false;
        }
        else if (!Kaizhen.activeSelf && !Tingzhen.activeSelf&& !hasChange)
        {
            Ray.enabled = true;
            hasChange = true;
        }
    }
}
