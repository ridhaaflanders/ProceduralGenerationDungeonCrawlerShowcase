using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : ICollectable
{
    Rigidbody2D rb;
    bool hasTarget  = false;
    Vector3 target;
    public int value;
    private void Awake() 
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public override void Collect()
    {
        PlayerManager.instance.AddMoney(value);
        Destroy(gameObject);
    }

    private void FixedUpdate() 
    {
        if(hasTarget)
        {
            Vector2 tarDir = (target - transform.position).normalized;
            rb.linearVelocity = tarDir * 10;
        }
    }

    public void SetTarget(Vector3 t)
    {
        target = t;
        hasTarget = true;
    }
}
