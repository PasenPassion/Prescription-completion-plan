using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChooseHouse : MonoBehaviour
{
    public GameObject dark;
    public GameObject bright;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Enter()
    {
        bright.SetActive(true);
        dark.SetActive(false);
    }
    public void Exit()
    {
        bright.SetActive(false);
        dark.SetActive(true);
        
    }

}
