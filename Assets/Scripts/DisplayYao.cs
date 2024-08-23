using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayYao : MonoBehaviour
{
    //public GameObject DetailManager;
    //int n = 0;
    public int count;
    public GameObject close;
    public GameObject Manager1;
    public GameObject Manager2;
    public GameObject Manager3;
    public GameObject Manager4;
    //int x = 0;
    private GameObject manager;
    // Start is called before the first frame update
    void Awake()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(YaoFang.level==1)
        {
            YaoFang.level = 0;
            //Debug.Log(2);
            //n = 1;
            //string managername = "DetailManager" + n;
            ////Debug.Log(managername);
            manager = Manager1;
            var dialog = manager.GetComponent<Dialog>();
            dialog.StartDialogue();
            dialog.DisplayDialog1();
            int i = 0;
            for (i=0;i<count;i++)

            dialog.DisplayDialog1();
            if (i== count)
                    close.SetActive(true);
            
        }
        if(YaoFang.level==2)
        {
            //n = 2;
            //string managername = "DetailManager" + n;
            manager = Manager2;
            var dialog = manager.GetComponent<Dialog>();
            dialog.StartDialogue();
            dialog.DisplayDialog1();
            int i = 0;
            for (i=0;i<count;i++)

            dialog.DisplayDialog1();
            if (i== count)
                    close.SetActive(true);
            YaoFang.level = 0;

        }
        if (YaoFang.level==3)
        {
            //n = 3;
            //string managername = "DetailManager" + n;
            manager = Manager3;
            var dialog = manager.GetComponent<Dialog>();
            dialog.StartDialogue();
            dialog.DisplayDialog1();
            int i = 0;
            for (i=0;i<count;i++)

            dialog.DisplayDialog1();
            if (i== count)
                    close.SetActive(true);
            YaoFang.level = 0;

        }
        if (YaoFang.level==4)
        {
            //n = 4;
            //string managername = "DetailManager" + n;
            manager = Manager4;
            var dialog = manager.GetComponent<Dialog>();
            dialog.StartDialogue();
            dialog.DisplayDialog1();
            int i = 0;
            for (i=0;i<count;i++)

            dialog.DisplayDialog1();
            if (i== count)
                    close.SetActive(true);
            YaoFang.level = 0;

        }

    }
}
