using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectModel : MonoBehaviour
{

    private GameStart m_GameStart;

    public int abscissa = 0;
    public int ordinate = 0;

    public GameObject Selecting;


    public void OnInit(GameStart game, int abscissa, int ordinate)
    {
        m_GameStart = game;
        this.abscissa = abscissa;
        this.ordinate = ordinate;
    }


    private void Awake()
    {
        Selecting.SetActive(false);
    }
}
