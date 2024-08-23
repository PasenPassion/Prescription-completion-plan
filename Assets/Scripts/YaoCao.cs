using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class YaoCao : MonoBehaviour
{
    public TMP_Text dialogueText;
    //public Text dialogueText;
    public GameObject dialoguePanel;
    private int DialogCount=5;
    public Queue<string> sentences = new Queue<string>();
    //List<string> textlist = new List<string>();
    int index = 0;

    public static int yaocao=0;
    private TextAsset YaocaoText;
    //public GameObject yaopin;
    //public TextAsset Text1;
    //public TextAsset Text2;
    //public TextAsset Text3;
    //public TextAsset Text4;
    //public TextAsset Text5;
    //public TextAsset Text6;
    //public TextAsset Text7;
    //public TextAsset Text8;
    //public TextAsset Text9;
    //public TextAsset Text10;
    //public TextAsset Text11;
    //public TextAsset Text12;
    //public TextAsset Text13;
    private bool Display = false;
    int x = 0;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    //public void WenYao()
    //{
    //    if (yaopin.activeSelf)
    //    {
    //        ZhangZhongJing.IsSay = true;
    //        Display = true;
    //    }
    //}
    void StartDisplay()
    {
        dialoguePanel.SetActive(false);
        sentences.Clear();
        //textlist.Clear();
        var dialogue = YaocaoText.text.Split('\n');
        foreach (var sentence in dialogue)
        {
            sentences.Enqueue(sentence);
            //textlist.Add(sentence);
        }
    }
    void display()
    {
        dialoguePanel.SetActive(true);
        //if (sentences.Count == 0)
        if (index == DialogCount)
        {
            EndDialogue();
            return;
        }

        string str = sentences.Dequeue();
        //dialogueText.text = sentence;
        //dialogueText.text = textlist[index];

        //string str = textlist[index];
        dialogueText.text = str;
        index++;
    }
    private void Update()
    {
        if (yaocao != 0)
            Display = true;
        else
            Display = false;
        if (Display)
        {
            if (yaocao == 1)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/白芍");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 2)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/炙甘草");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 3)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/干姜");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 4)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/附子");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 5)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/杏仁");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 6)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/桂枝");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 7)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/麻黄");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 8)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/白术");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 9)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/生姜");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 10)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/大枣");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 11)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/知母");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 12)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/防风");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
            if (yaocao == 13)
            {
                if(x==0)
                {
                    x = 1;
                    YaocaoText = Resources.Load<TextAsset>("文本/茯苓");
                    StartDisplay();
                    display();
                }
               if(Input.GetMouseButtonDown(0))
                {
                    display();
                    x++;
                }
                if (x >= 6)
                {
                    x = 0;
                    yaocao = 0;
                }   
            }
        }
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        index = 0;
    }
}
