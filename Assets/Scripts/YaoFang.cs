using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class YaoFang : MonoBehaviour, IPointerClickHandler
{
    public GameObject manager;
    public GameObject close;
    //public GameObject panel1;
    //public GameObject panel2;
    //public GameObject panel3;
    //public GameObject panel4;
    public static int level=100;
    public int n = 0;
    //public int count;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //if (panel1.activeSelf && x == 0)
        //{
        //    level = 1;
        //    x = 1;
        //}
        //if (panel2.activeSelf && x == 0)
        //{
        //    level = 2;
        //    x = 1;
        //}
        //if (panel3.activeSelf&&x==0)
        //{
        //    level = 3;
        //    x = 1;
        //}
        //if (panel4.activeSelf && x == 0)
        //{
        //    level = 4;
        //    x = 1;
        //}
        var detail = manager.GetComponent<Dialog>();
        if (level==n)
        {
            level = 100;
            close.SetActive(false);
            detail.index = 0;
            detail.DisplayDialog3();
            //int i = 0;
            //for (i = 0; i < count; i++)
            //{
            //    detail.DisplayDialog1();
            //    //Debug.Log(i);
            
            //}
        }
        string str = detail.Textcontent.text;

        if (str == detail.dialogueText.text)
        {
            close.SetActive(true);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //if (panel == 1)
        //    panel1.SetActive(true);
        //else if (panel == 2)
        //    panel2.SetActive(true);
        //else if (panel == 3)
        //    panel3.SetActive(true);
        //else if (panel == 4)
        //    panel4.SetActive(true);
        
        level = n;
        //Debug.Log(level);
}
}
