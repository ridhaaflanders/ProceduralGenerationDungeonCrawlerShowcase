using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public static CursorManager instance;
    [SerializeField] Texture2D[] cursorSprite;
    [SerializeField] Texture2D defaultCursor;
    Vector2 hotspot;


    // Start is called before the first frame update
    void Awake()
    {
        instance = this;
        hotspot = new Vector2(defaultCursor.width/2, defaultCursor.height/2);
    }

    public void SetCursor(int cursor)
    {
        Cursor.SetCursor(cursorSprite[cursor], hotspot, CursorMode.Auto);
    }

    public void Default()
    {
        Cursor.SetCursor(defaultCursor, hotspot, CursorMode.Auto);
    }
}
