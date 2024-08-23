using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudMove : MonoBehaviour
{
    public float speed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(gameObject.transform.position);
        transform.position += Vector3.down * Time.deltaTime * speed;
        if (transform.position.y <= 3.46||transform.position.y>=3.8)
            speed = -speed;
    }
}
