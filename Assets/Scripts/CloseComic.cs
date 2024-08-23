using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseComic : MonoBehaviour
{
    public GameObject comic5;
    public GameObject close;
    private void Awake()
    {
        close.SetActive(false);
    }
    void Update()
    {
        if (comic5.transform.position.x == 0)
            close.SetActive(true);
    }
}
