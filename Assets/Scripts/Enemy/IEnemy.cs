using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IEnemy : MonoBehaviour
{
    public EnemyStats stats;
    public bool dead = false; 
    protected AiData aiData;

    private void Update() 
    {
        if(Player.instance.inConversation)
            return;
    }
    
     public void TakeDamge(int dmg)
    {
        stats.health -= dmg;
        if (stats.health <= 0)
            Die();
    }
    
    public void Die()
    {
        dead = true;
        EnemyManager.instance.RemoveEnemy(GetComponent<Collider2D>());
        StopAllCoroutines();
        Destroy(gameObject);
    }

    public virtual void Move(Vector2 pos)
    {

    }

    public virtual void Attack()
    {

    }

    public void RemoveEnemy(Collider2D enemy)
    {
        if(aiData != null)
            aiData.Remove(enemy);
    }
}
