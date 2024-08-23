using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnterTheHouse : MonoBehaviour
{ 

    public GameObject Role;
    public float houseX;
    public static int nHouse = 0;
    public EasyTransition.TransitionManager transitionManager;
    string transitionID = "CircleWipe";
    private void Update()
    {
        string SceneName = "Ò©·¿" + nHouse;
        if (nHouse!=0&&Role.transform.position.x == houseX)
        {
            var role = Role.GetComponent<Role>();
            role.enabled = false;
            transitionManager.LoadScene(SceneName, transitionID, 1);
            
        }
        //if (Role.transform.position.x <= houseX+0.5|| Role.transform.position.x >= houseX - 0.5)
        //    enter = 1;
    }
    
    
    //public void LoadScene()
    //{
    //    if(nHouse==1)
    //    enter = 1;
    //    if(nHouse==2)
    //    enter = 2;
    //    if(nHouse==3)
    //    enter = 3;
    //}
}
