using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{
    public static new int audio = 0;
    public GameObject sound;
    private void Update()
    {
        GetComponent<Animator>().SetBool("FadeOut", audio == 1);
        if(audio == 0||audio==1)
            sound.SetActive(true);
        else
            sound.SetActive(false);
    }
}
