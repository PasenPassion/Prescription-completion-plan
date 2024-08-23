using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackSpace : MonoBehaviour
{
    public EasyTransition.TransitionManager transitionManager;

    public void LoadScene()
    {
        string transitionID = "CircleWipe";
        transitionManager.LoadScene(JieSuan.FanHui, transitionID,0);
        Audio.audio=0;
    }
}
