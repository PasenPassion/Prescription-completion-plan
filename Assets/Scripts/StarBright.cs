using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hStarIs
{
    public static int star11 = 0;
    public static int star12 = 0;
    public static int star13 = 0;
    public static int star14 = 0;
    public static int star21 = 0;
    public static int star22 = 0;
    public static int star23 = 0;
    public static int star24 = 0;
}
public class StarBright : MonoBehaviour
{
    public int level;
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;

    void Update()
    {
        if (hStarIs.star11 < StarIs.star1)
            hStarIs.star11 = StarIs.star1;
        if (hStarIs.star12 < StarIs.star2)
            hStarIs.star12 = StarIs.star2;
        if (hStarIs.star13 < StarIs.star3)
            hStarIs.star13 = StarIs.star3;
        if (hStarIs.star14 < StarIs.star4)
            hStarIs.star14 = StarIs.star4;
        if (hStarIs.star21 < StarIIs.star1)
            hStarIs.star21 = StarIIs.star1;
        if (hStarIs.star22 < StarIIs.star2)
            hStarIs.star22 = StarIIs.star2;
        if (hStarIs.star23 < StarIIs.star3)
            hStarIs.star23 = StarIIs.star3;
        if (hStarIs.star24 < StarIIs.star4)
            hStarIs.star24 = StarIIs.star4;
        //if (StarIs.star1 >= hStarIs.star11)
        //    hStarIs.star1 = StarIs.star1;
        //if (StarIs.star1 >= hStarIs.star1)
        //    hStarIs.star1 = StarIs.star1;
        //if (StarIs.star1 >= hStarIs.star1)
        //    hStarIs.star1 = StarIs.star1;
        //if (StarIs.star1 >= hStarIs.star1)
        //    hStarIs.star1 = StarIs.star1;
        if (level == 11)
        {
            
            if (hStarIs.star11 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star11 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star11 == 1)
                panel1.SetActive(true);
        }
        if (level == 12)
        {
            //if (hStarIs.star12 < StarIs.star2)
            //    hStarIs.star12 = StarIs.star2;
            if (hStarIs.star12 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star12 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star12 == 1)
                panel1.SetActive(true);
        }
        if (level == 13)
        {
            if (hStarIs.star13 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star13 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star13 == 1)
                panel1.SetActive(true);
        }
        if (level == 14)
        {
            if (hStarIs.star14 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star14 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star14 == 1)
                panel1.SetActive(true);

        }
        //if (level == 21) 
        //{ 
        //    if (StarIs1.star1 == 3)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //        panel3.SetActive(true);
        //    }
        //    if(StarIs1.star1==2)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //    }
        //    if (StarIs1.star1 == 1)
        //        panel1.SetActive(true);
        //}
        //if (level == 22) 
        //{ 
        //    if (StarIs1.star2 == 3)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //        panel3.SetActive(true);
        //    }
        //    if(StarIs1.star2==2)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //    }
        //    if (StarIs1.star2 == 1)
        //        panel1.SetActive(true);
        //}
        //if (level == 23) 
        //{ 
        //    if (StarIs1.star3 == 3)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //        panel3.SetActive(true);
        //    }
        //    if(StarIs1.star3==2)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //    }
        //    if (StarIs1.star3 == 1)
        //        panel1.SetActive(true);
        //}
        //if (level == 24) 
        //{ 
        //    if (StarIs1.star4 == 3)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //        panel3.SetActive(true);
        //    }
        //    if(StarIs1.star4==2)
        //    {
        //        panel1.SetActive(true);
        //        panel2.SetActive(true);
        //    }
        //    if (StarIs1.star4 == 1)
        //        panel1.SetActive(true);
        //}

        if (level == 21)
        {
            if (hStarIs.star21 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star21 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star21 == 1)
                panel1.SetActive(true);
        }
        if (level == 22)
        {
            if (hStarIs.star22 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star22 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star22 == 1)
                panel1.SetActive(true);
        }
        if (level == 23)
        {
            if (hStarIs.star23 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star23 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star23 == 1)
                panel1.SetActive(true);
        }
        if (level == 24)
        {
            if (hStarIs.star24 == 3)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
                panel3.SetActive(true);
            }
            if (hStarIs.star24 == 2)
            {
                panel1.SetActive(true);
                panel2.SetActive(true);
            }
            if (hStarIs.star24 == 1)
                panel1.SetActive(true);
        }
    }
}
