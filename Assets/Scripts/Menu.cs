using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject menu;
    public static bool IsShow;
    void Start()
    {
        menu.SetActive(false);
        IsShow = false;
        Time.timeScale = (1);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)||ReturnGame.back||EnterMenu.enter)
        {
            if(IsShow)
            {
                menu.SetActive(false);
                IsShow = false;
                Time.timeScale = (1);
                ReturnGame.back = false;
            }
            else
            {
                menu.SetActive(true);
                IsShow = true;
                Time.timeScale = (0);
                EnterMenu.enter = false;
            }
        }
    }
}
