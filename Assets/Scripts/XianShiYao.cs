using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XianShiYao : MonoBehaviour
{
    public GameObject lockimage;
    public GameObject YaoCao;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!lockimage.activeSelf)
            YaoCao.SetActive(true);
        else
            YaoCao.SetActive(false);
    }
}
