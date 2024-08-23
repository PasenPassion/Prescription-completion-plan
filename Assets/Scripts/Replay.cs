using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Replay : MonoBehaviour
{
    public EasyTransition.TransitionManager transitionManager;

    public void LoadScene()
    {
        string transitionID = "CircleWipe";
        transitionManager.LoadScene(JieSuan.ChongWan, transitionID, 0);
    }
}

