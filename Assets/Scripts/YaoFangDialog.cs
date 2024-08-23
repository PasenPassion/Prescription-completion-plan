using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YaoFangDialog : MonoBehaviour
{
    public GameObject dialogManager1;
    public GameObject dialogManager2;
    public static bool IsStart = true;
    public static bool IsEnd = false;
    //private bool IsShow = true;
    int x = 0;
    static int y = 0;
    //static float t = 0;
    static int i = 0;
    public int startcount, endcount;
    // Start is called before the first frame update
    void Awake()
    {
        if (IsStart)
        {
            var dialog = dialogManager1.GetComponent<Dialog>();
            dialog.StartDialogue();
            dialog.DisplayDialog2();
        }

    }
   

    void Enter()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        if (IsStart)
        {
            var dialog = dialogManager1.GetComponent<Dialog>();
            //dialog.StartDialogue();
            //string str = dialog.sentences.Dequeue();
            //if (str == dialog.dialogueText.text)
            //    IsShow = true;
            if (Input.GetMouseButtonDown(0))
            {
                dialog.DisplayDialog2();
                x++;

            }


            if (x == startcount)
            {
                IsStart = false;

            }
        }
        if (Suo1.open >= 10 && i == 0)
        {
            //Debug.Log(1);
            IsEnd = true;
            var dialog = dialogManager2.GetComponent<Dialog>();
            dialog.StartDialogue();
            dialog.DisplayDialog2();
            i = 1;
        }
        if (IsEnd)
        {
            var dialog = dialogManager2.GetComponent<Dialog>();
            if(Input.GetMouseButtonDown(0))
            {
                dialog.DisplayDialog2();
                y++;
            }
            if(y==endcount)
            IsEnd = false;
        }
    }
}
