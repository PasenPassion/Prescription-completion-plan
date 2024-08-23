using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChooseFrame : MonoBehaviour
{
    public GameObject panel;
    
    
    public void Enter()
    {
        if(panel!=null)
        panel.SetActive(true);
    }
    public void Exit()
    {
        if(panel!=null)
        panel.SetActive(false);
    }
    
}
