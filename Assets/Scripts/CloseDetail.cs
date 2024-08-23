using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseDetail : MonoBehaviour
{
    public GameObject panel;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            panel.SetActive(false);
        //找出所有挂载该脚本的物体
        //foreach (GameObject obj in UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))//遍历场景中的所有物体 
        //{
        //    if (obj.GetComponent<CloseDetail>() != null)
        //    {
        //        Debug.Log(obj.name);//...操作
        //    }
        //}
    }
}
