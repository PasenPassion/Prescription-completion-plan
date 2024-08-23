using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class Mouse : MonoBehaviour
{
    public Texture2D cur1;
    public Texture2D cur2;
    public Texture2D cur3;
    public Vector2 range;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.SetCursor(cur1, range, CursorMode.Auto);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Cursor.SetCursor(cur3, range, CursorMode.Auto);

        }
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.SetCursor(cur2, range, CursorMode.Auto);

        }
        if (Input.GetMouseButtonUp(0))
        {
            Cursor.SetCursor(cur1, range, CursorMode.Auto);

        }
    }
}
