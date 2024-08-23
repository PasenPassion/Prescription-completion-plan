using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Role : MonoBehaviour
{
    public GameObject House1;
    public GameObject House2;
    //public GameObject House3;

    public float Speed = 2.7f;
    private Vector3 pt;
    //private float HouseRadius = 2.9f;
    Vector3 house = Vector3.zero;
    private bool motion;
    private void Awake()
    {
        if (EnterTheHouse.nHouse == 1)
        {
            EnterTheHouse.nHouse = 0;
            house.x = 0.33f;
            house.y = transform.position.y;
            house.z = 0;
            transform.position = house;
        }
        else if (EnterTheHouse.nHouse == 2)
        {
            EnterTheHouse.nHouse = 0;
            house.x = 16.57f;
            house.y = transform.position.y;
            house.z = 0;
            transform.position = house;
        }
        //else if (EnterTheHouse.nHouse == 3)
        //{
        //    EnterTheHouse.nHouse = 0;
        //    house.x = 32.44f;
        //    house.y = transform.position.y;
        //    house.z = 0;
        //    transform.position = house;
        //}
        else
            transform.position = new Vector3(-5.8f, -1.49f, 0);
        EnterTheHouse.nHouse = 0;
        pt = transform.position;
    }
    void Update()
    {
        
        Vector3 localScale = transform.localScale;
        //if (EnterTheHouse.enter == 1)
        //{
        //    house = House1.transform.position;
        //    house.y = transform.position.y;
        //    house.z = transform.position.z;
        //    if (house.x < transform.position.x && localScale.x > 0)
        //    {
        //        localScale.x *= -1f;
        //        transform.localScale = localScale;
        //        //transform.rotation.eulerAngles=Vector3
        //        //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
        //        //    Vector3.up * 180, Time.deltaTime * 1000);
        //    }
        //    else if (house.x > transform.position.x && localScale.x < 0)
        //    {
        //        localScale.x *= -1f;
        //        transform.localScale = localScale;
        //    }
        //    transform.position = Vector3.MoveTowards(transform.position, house, Time.deltaTime * Speed);
        //    if (transform.position.x == house.x)
        //        EnterTheHouse.enter = 0;
        //}
        //else if (EnterTheHouse.enter == 2)
        //{
        //    house = House2.transform.position;
        //    house.y = transform.position.y;
        //    house.z = transform.position.z;
        //    if (house.x < transform.position.x && localScale.x > 0)
        //    {
        //        localScale.x *= -1f;
        //        transform.localScale = localScale;
        //        //transform.rotation.eulerAngles=Vector3
        //        //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
        //        //    Vector3.up * 180, Time.deltaTime * 1000);
        //    }
        //    else if (house.x > transform.position.x && localScale.x < 0)
        //    {
        //        localScale.x *= -1f;
        //        transform.localScale = localScale;
        //    }
        //    transform.position = Vector3.MoveTowards(transform.position, house, Time.deltaTime * Speed);
        //    if (transform.position.x == house.x)
        //        EnterTheHouse.enter = 0;
        //}
        //else if (EnterTheHouse.enter == 3)
        //{
        //    house = House3.transform.position;
        //    house.y = transform.position.y;
        //    house.z = transform.position.z;
        //    if (house.x < transform.position.x && localScale.x > 0)
        //    {
        //        localScale.x *= -1f;
        //        transform.localScale = localScale;
        //        //transform.rotation.eulerAngles=Vector3
        //        //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
        //        //    Vector3.up * 180, Time.deltaTime * 1000);
        //    }
        //    else if (house.x > transform.position.x && localScale.x < 0)
        //    {
        //        localScale.x *= -1f;
        //        transform.localScale = localScale;
        //    }
        //    transform.position = Vector3.MoveTowards(transform.position, house, Time.deltaTime * Speed);
        //    if (transform.position.x == house.x)
        //        EnterTheHouse.enter = 0;
        //}
        //else if (EnterTheHouse.enter == 0)
        //{
        if (Input.GetMouseButtonDown(0))
        {
            pt = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            pt.z = 0;
            if (House1.activeSelf)
                EnterTheHouse.nHouse = 1;
            else if (House2.activeSelf)
                EnterTheHouse.nHouse = 2;
            //else if (House3.activeSelf)
            //    EnterTheHouse.nHouse = 3;
            else
                motion = true;
        }
        if (EnterTheHouse.nHouse==1)
        {
            house.x = 0.33f;
            house.y = transform.position.y;
            house.z = 0;
            if (house.x != transform.position.x)
            {
                if (house.x < transform.position.x && localScale.x > 0)
                {
                    localScale.x *= -1f;
                    transform.localScale = localScale;
                    //transform.rotation.eulerAngles=Vector3
                    //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
                    //    Vector3.up * 180, Time.deltaTime * 1000);
                }
                else if (house.x > transform.position.x && localScale.x < 0)
                {
                    localScale.x *= -1f;
                    transform.localScale = localScale;
                }
            }
            transform.position = Vector3.MoveTowards(transform.position, house, Time.deltaTime * Speed);
        }
        else if (EnterTheHouse.nHouse==2)
        {
            house.x = 16.57f;
            house.y = transform.position.y;
            house.z = 0;
            if (house.x != transform.position.x)
            {
                if (house.x < transform.position.x && localScale.x > 0)
                {
                    localScale.x *= -1f;
                    transform.localScale = localScale;
                    //transform.rotation.eulerAngles=Vector3
                    //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
                    //    Vector3.up * 180, Time.deltaTime * 1000);
                }
                else if (house.x > transform.position.x && localScale.x < 0)
                {
                    localScale.x *= -1f;
                    transform.localScale = localScale;
                }
            }
            transform.position = Vector3.MoveTowards(transform.position, house, Time.deltaTime * Speed);
        }
        //else if (EnterTheHouse.nHouse==3)
        //{
        //    house.x = 32.44f;
        //    house.y = transform.position.y;
        //    house.z = 0;
        //    if (house.x != transform.position.x)
        //    {
        //        if (house.x < transform.position.x && localScale.x > 0)
        //        {
        //            localScale.x *= -1f;
        //            transform.localScale = localScale;
        //            //transform.rotation.eulerAngles=Vector3
        //            //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
        //            //    Vector3.up * 180, Time.deltaTime * 1000);
        //        }
        //        else if (house.x > transform.position.x && localScale.x < 0)
        //        {
        //            localScale.x *= -1f;
        //            transform.localScale = localScale;
        //        }
        //    }
        //    transform.position = Vector3.MoveTowards(transform.position, house, Time.deltaTime * Speed);
        //}
        else
        {

            
            if (pt.x>=-7.6&&pt.y<=39.2&&pt.y <= 0 && pt.y >= -3 &&motion)
            {
                pt.y = transform.position.y;
                //if (pt.x < transform.position.x)
                //    IsFacingRight = false;
                //else
                //    IsFacingRight = true;

                if (pt.x != transform.position.x)
                {
                    if (pt.x < transform.position.x && localScale.x > 0)
                    {
                        localScale.x *= -1f;
                        transform.localScale = localScale;
                        //transform.rotation.eulerAngles=Vector3
                        //transform.eulerAngles = Vector3.MoveTowards(transform.eulerAngles,
                        //    Vector3.up * 180, Time.deltaTime * 1000);
                    }
                    else if (pt.x > transform.position.x && localScale.x < 0)
                    {
                        localScale.x *= -1f;
                        transform.localScale = localScale;
                    }
                }

                transform.position = Vector3.MoveTowards(transform.position, pt, Time.deltaTime * Speed);

            }

        }
    }
}
