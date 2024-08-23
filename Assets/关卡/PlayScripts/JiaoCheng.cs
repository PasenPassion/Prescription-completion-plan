using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JiaoCheng : MonoBehaviour
{
    public GameObject Wenzhen;
    public GameObject kaishi;
    public GameObject Zhidao;
    int x = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Zhidao.activeSelf)
        {
            Wenzhen.SetActive(false);
            kaishi.SetActive(false);
        }
        else if(!Zhidao.activeSelf&&x==0)
        {
            Wenzhen.SetActive(true);
            kaishi.SetActive(true);
            x = 1;
        }
    }
}
