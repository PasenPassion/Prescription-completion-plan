using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSwitch : MonoBehaviour
{
    public GameStart game;
    public GameObject Kaizhen;
    public GameObject Tingzhen;
    public GameObject Wenzhen;

    private void Update()
    {
        if (Kaizhen.activeSelf||Tingzhen.activeSelf||Wenzhen.activeSelf)
            game.enabled = false;
        else if (!Kaizhen.activeSelf && !Tingzhen.activeSelf)
        {
            game.enabled = true;
        }
    }
}
