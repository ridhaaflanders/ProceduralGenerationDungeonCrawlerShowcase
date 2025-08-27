using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "ScriptableObjects/Enemy")]
public class EnemyStats : ScriptableObject
{
    public int health;
    public int damage; 
    public int maxHealth;
    public float speed = 0.5f;
    public float attackDistance = 0.5f;
}
