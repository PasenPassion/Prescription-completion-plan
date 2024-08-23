using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Comic : MonoBehaviour
{
    public static bool show=true;
    public GameObject comic;
    // Start is called before the first frame update
    private void Awake()
    {
        if (show)
            comic.SetActive(true);
        else
            comic.SetActive(false);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (comic.activeSelf)
            show = false;

    }
}
