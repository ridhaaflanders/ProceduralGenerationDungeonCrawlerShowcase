using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    bool followPlayer = false;
    public float speed = 3f;
    public float offsetX, offsetY;
    Animator animator;
    public static CameraFollow instance { get; private set; }

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        instance = this;
    }

    public void Shake()
    {
        //animator.SetTrigger("Shake");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(followPlayer)
            FollowPlayer();
    }

    public void SetFollowPlayer(bool follow)
    {
        followPlayer = follow;
    }

    void FollowPlayer()
    {
        Vector3 target = new Vector3(Player.instance.transform.position.x + offsetX, Player.instance.transform.position.y + offsetY, transform.position.z);
        Vector3 smooth = Vector3.Lerp(transform.position, target, speed * Time.fixedDeltaTime);
        transform.position = smooth;
    }
}
