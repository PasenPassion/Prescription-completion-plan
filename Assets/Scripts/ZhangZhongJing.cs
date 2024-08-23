using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZhangZhongJing : MonoBehaviour
{
    public GameObject panel1;
    public GameObject dialogpanel;
    //public GameObject panel2;
    public static bool IsSay=false;
    public int number;
    void Update()
    {
        if (dialogpanel.activeSelf)
            IsSay = true;
        else
            IsSay = false;
        if(number==1)
        GetComponent<Animator>().SetBool("MoJing", Suo1.open==12&&panel1.activeSelf&&!IsSay);
        if(number==2)
        GetComponent<Animator>().SetBool("MoJing", Suo2.open==12&&panel1.activeSelf&&!IsSay);
        
            GetComponent<Animator>().SetBool("Say", IsSay);
        
        
    }
}
