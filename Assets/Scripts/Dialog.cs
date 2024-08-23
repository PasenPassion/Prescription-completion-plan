using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Dialog : MonoBehaviour
{
    public TMP_Text dialogueText;
    //public Text dialogueText;
    public GameObject dialoguePanel;
    public TextAsset Textcontent;
    public int DialogCount;
    public Queue<string> sentences = new Queue<string>();
    //List<string> textlist = new List<string>();
    public int index=0;
    bool IsFull = false;
    void Awake()
    {
        
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(false);
        sentences.Clear();
        //textlist.Clear();
        var dialogue = Textcontent.text.Split('\n');
        foreach (var sentence in dialogue)
        {
            sentences.Enqueue(sentence);
            //textlist.Add(sentence);
        }
        //if(Input.GetMouseButtonDown(0))
        //DisplayDialog();
    }
    IEnumerator TypeText(TMP_Text tMP_Text,string str,float interval)
    {
        int i = 0;
        IsFull = false;

        while (i <= str.Length)
        {
            if (IsFull)
            {
                tMP_Text.text = str;
                i = str.Length + 1;//break;
                IsFull = false;
                //yield return new WaitForSeconds(interval);
                //YaoFangDialog.IsShow = true;

            }
            else
            {
                tMP_Text.text = str.Substring(0, i++);
                //if (Input.GetMouseButtonDown(0))
                //    tMP_Text.text = str;
               
                yield return new WaitForSeconds(interval);
                //if (dialogueText.text == str)
                //    YaoFangDialog.IsShow = true;
            }
        }
        }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            IsFull = true;
    }
    public void DisplayDialog1()
    {
        //每行逐字显示在同一个地方
        dialoguePanel.SetActive(true);
        //if (sentences.Count == 0)
        if(index==DialogCount)
        {
            EndDialogue();
            return;
        }

        string str = sentences.Dequeue();
        //dialogueText.text = sentence;
        //dialogueText.text = textlist[index];

        //string str = textlist[index];
        //if(Input.GetMouseButtonDown(0))
        //{
        //    dialogueText.text = str;
        //    YaoFangDialog.IsShow = true;
        //}
            
        //else
        StartCoroutine(TypeText(dialogueText, str, 0.1f));
        
        index++;

    }
    
    public void DisplayDialog2()
    {
        //对话
        dialoguePanel.SetActive(true);
        //if (sentences.Count == 0)
        if(index==DialogCount)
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
    public void DisplayDialog3()
    {
        //全文逐字显示
        dialoguePanel.SetActive(true);
        //if (sentences.Count == 0)
        if (index == 1)
        {
            EndDialogue();
            return;
        }
        string str= Textcontent.text;
        
        //dialogueText.text = sentence;
        //dialogueText.text = textlist[index];

        //string str = textlist[index];
        //if(Input.GetMouseButtonDown(0))
        //{
        //    dialogueText.text = str;
        //    YaoFangDialog.IsShow = true;
        //}

        //else
        StartCoroutine(TypeText(dialogueText, str, 0.03f));

        index++;
    }
    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}
//public class Dialog : MonoBehaviour
//{
//    // Start is called before the first frame update
//    [Header("ui组件")]
//    public TMP_Text font;
//    public Image face;
//    [Header("文本文件")]
//    public TextAsset textfile;
//    public int index;

//    List<string> textlist = new List<string>();
//    void Start()
//    {
//        GetTextFromFile(textfile);
//        index = 0;
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            font.text = textlist[index];
//            index++;
//            if (index == 5 && Input.GetMouseButtonDown(0))
//            {
//                gameObject.SetActive(false);
//            }
//        }
//    }
//    void GetTextFromFile(TextAsset file)
//    {
//        textlist.Clear();
//        index = 0;
//        var lineData = file.text.Split('\n');
//        foreach (var line in lineData)
//        {
//            textlist.Add(line);
//        }
//    }
//}