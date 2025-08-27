using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyDetector : Detector
{
    [SerializeField]
    private float detectionRadius = 2;

    [SerializeField]
    private LayerMask layerMask;

    [SerializeField]
    private bool showGizmos = true;
    List<Collider2D> colliders;

    public override void Detect(AiData aiData)
    {
        aiData.enemies = new();
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, detectionRadius, layerMask);
        
        for (int i = 0; i < cols.Length; i++)
        {
            if(cols[i].gameObject == transform.parent.gameObject)
                continue;
            else if(cols[i].gameObject.GetComponent<IEnemy>().dead)
                continue;
            else
                aiData.enemies.Add(cols[i]);
        }
    }

    
    private void OnDrawGizmos()
    {
        if (showGizmos == false)
            return;
        if (Application.isPlaying && colliders != null)
        {
            Gizmos.color = Color.red;
            foreach (Collider2D obstacleCollider in colliders)
            {
                Gizmos.DrawSphere(obstacleCollider.transform.position, 0.2f);
            }
        }
    }
}
