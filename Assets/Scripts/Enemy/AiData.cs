using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AiData : MonoBehaviour
{
    public List<Transform> targets = null;
    public Collider2D[] obstacles = null;
    public List<Collider2D> enemies = null;
    public Transform currentTarget;
    public Vector2 startPos;
    public Vector2 tempPos;

    public int GetTargetsCount() => targets == null ? 0 : targets.Count;

    public void Remove(Collider2D ob)
    {
        if(enemies.Contains(ob))
            enemies.Remove(ob);
    }
}
