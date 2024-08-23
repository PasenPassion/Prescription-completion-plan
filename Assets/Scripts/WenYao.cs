using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WenYao : MonoBehaviour
{
    public GameObject panel;
    public int number;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    
    }
    public void Click()
    {
        if (panel.activeSelf)
            YaoCao.yaocao = number;
    }
}
