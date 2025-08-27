using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;
    private void Awake() 
    {
        instance = this;
    }

    public void RemoveEnemy(Collider2D enemy)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<IEnemy>().RemoveEnemy(enemy);
        }
    }
}
