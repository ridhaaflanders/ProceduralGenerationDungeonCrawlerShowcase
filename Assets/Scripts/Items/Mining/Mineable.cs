using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ResourceType {stone, iron}
public class Mineable : MonoBehaviour
{
    public int health;
    public int amount;
    public ResourceType type = ResourceType.stone;

    public void TakeDamge(int x)
    {
        health -= x;
        if(health <= 0)
          Break();
    }

    public void Break()
    {
        PlayerManager.instance.Mine(amount, type);
        Destroy(gameObject);
    }

    private void OnMouseEnter() 
    {
        CursorManager.instance.SetCursor(0);
    }

    private void OnMouseExit() 
    {
        CursorManager.instance.Default();
    }
}

