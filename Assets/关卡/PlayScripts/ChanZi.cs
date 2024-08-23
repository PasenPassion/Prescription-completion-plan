using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChanZi : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public GameObject XuanZhong;
    public GameObject num;
    public GameObject ZheZhao;
    public int number = 0;
    private int Liang = 0;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (CaoZuo.IsChanChu)
        {
            number++;
            CaoZuo.IsChanChu = false;
        }
        else if (number > 0)
        {
            CaoZuo.IsChanChu = true;
            number--;

        }
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (number > 0)
        {
            XuanZhong.SetActive(true);
        }
        Liang = 1;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!CaoZuo.IsChanChu)
        {
            XuanZhong.SetActive(false);
        }
        Liang = 0;
    }

    // Start is called before the first frame update
    void Start()
    {
        XuanZhong.SetActive(false);
        ZheZhao.SetActive(true);

    }

    // Update is called once per frame
    void Update()
    {
        if (number == 0)
        {
            ZheZhao.SetActive(true);
        }
        else
        {
            ZheZhao.SetActive(false);
        }
        num.GetComponent<TextMeshPro>().text = number.ToString();
        if(Liang == 0&&!CaoZuo.IsChanChu)
        {
            XuanZhong.SetActive(false);
        }
    }
}
