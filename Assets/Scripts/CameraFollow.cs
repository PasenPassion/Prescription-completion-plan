using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Player;
    new Vector3 camera = Vector3.zero;
    //Start is called before the first frame update
    void Awake()
    {
        if (Player.transform.position.x >= 0 && Player.transform.position.x <= 32.1)
            camera = Player.transform.position;
        else if (Player.transform.position.x < 0)
            camera.x = 0;
        else if (Player.transform.position.x > 32.1)
            camera.x = 32.1f;
        camera.y = 0;
        camera.z = -10;
        transform.position = camera;
    }

    // Update is called once per frame
    void Update()
    {
       
        if (Player.transform.position.x < 0&&transform.position.x!=0)
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, 0f, Time.deltaTime),
            0, transform.position.z);
        else if (Player.transform.position.x >= 0 &&transform.position.x <= 32.1)
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, Player.position.x, Time.deltaTime),
            0, transform.position.z);
        else if(Player.transform.position.x<=32.1&&transform.position.x>=32.1)
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, Player.position.x, Time.deltaTime),
            0, transform.position.z);

    }
}

