using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio2 : MonoBehaviour
{
    public static int audio2 = 0;
    public GameObject sound;
    private void Update()
    {
        GetComponent<Animator>().SetBool("FadeOut", audio2 == 1);
        if (audio2 == 0 || audio2 == 1)
            sound.SetActive(true);
        else
            sound.SetActive(false);
    }
}
