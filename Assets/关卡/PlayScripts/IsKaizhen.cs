using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IsKaizhen : MonoBehaviour
{
    public GameObject Wenzhen;
    public GameObject Xinshou;
    public GameObject panel;
    int x = 0;
    int y = 0;
    void Update()
    {
        if(Wenzhen.activeSelf&&y==0)
        {
            y = 1;
        }
        if(!Wenzhen.activeSelf&&!Xinshou.activeSelf&&x==0&&y==1)
        {
            panel.SetActive(true);
            x = 1;
        }
    }
}