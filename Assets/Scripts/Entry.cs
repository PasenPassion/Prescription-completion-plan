using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;


public class Entry : MonoBehaviour, IPointerClickHandler
{
    public EasyTransition.TransitionManager transitionManager;
    public string _sceneName;
    private int isFade=0;
    float timer = 0;
    public void OnPointerClick(PointerEventData eventData)
    {
        Audio.audio++;
        isFade = 1;
    }
    private void Update()
    {
        if (isFade==1)
        {
            timer += Time.deltaTime;
           
        }
        if(timer>=1)
        {
            isFade = 0;
            string transitionID = "CircleWipe";
            transitionManager.LoadScene(_sceneName, transitionID, 0f);
            Audio.audio++;
            timer = 0;
        }
    }
}


