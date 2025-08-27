using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartPosDetector : Detector
{
    [SerializeField]
    private float targetDetectionRange = 5;

    [SerializeField]
    private LayerMask obstaclesLayerMask;

    [SerializeField]
    private bool showGizmos = false;

    //gizmo parameters
    private List<Transform> colliders;
    Vector2 temp;
    public override void Detect(AiData aiData)
    {
        //Check if you see the player
        Vector2 direction = (aiData.startPos - (Vector2)transform.position).normalized;
        RaycastHit2D hit = 
            Physics2D.Raycast(transform.position, direction, targetDetectionRange, obstaclesLayerMask);

        //Make sure that the collider we see is on the "Player" layer
        if (hit.collider != null)
        {
            Vector2 x = new Vector2((hit.collider.gameObject.transform.localScale
                .x/2) + hit.collider.gameObject.transform.position.x + 1,0);
            temp = x;
            aiData.tempPos = x;
        }
        else
        {
            aiData.tempPos = new Vector2();
        }
    }

    private void OnDrawGizmos()
    {
        if (showGizmos == false)
            return;
        if (Application.isPlaying && temp != Vector2.zero)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(temp, 0.2f);
        }
    }

}
