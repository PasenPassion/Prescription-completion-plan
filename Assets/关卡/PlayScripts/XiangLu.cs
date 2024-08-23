using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class XiangLu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public GameObject XuanZhong;
    public GameObject num;
    public GameObject ZheZhao;
    public int number = 0;
    // Start is called before the first frame update
    void Start()
    {
        XuanZhong.SetActive(false);
        ZheZhao.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if(number == 0)
        {
            ZheZhao.SetActive(true);
        }
        else
        {
            ZheZhao.SetActive(false);
        }
        num.GetComponent<TextMeshPro>().text = number.ToString();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (number > 0)
        {
            JiFen.Time = JiFen.Time >= 20 ? (JiFen.Time - 20) : 0;
            number--;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (number > 0)
        {
            XuanZhong.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        XuanZhong.SetActive(false);
    }
}
