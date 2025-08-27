using System.Linq;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using System;

public enum PlayerState {normal, rolling, attacking, mine}
public class Player : MonoBehaviour
{
    public static Player instance { get; private set; }
    [SerializeField] float speed, maxRollSpeed, rollSpeed, rollSpeedMin;
    Rigidbody2D rb;
    float horizontal, vertical;
    public LayerMask ground;
    public float bound, range, offset, attkForce, maxAttkForce, attkForceMin, exp;
    Animator animator;
    float atkDelay = 0;
    public PlayerState state = PlayerState.normal;
    Transform attackPos;
    Vector2 rollDir, attackDir;
    public int damage, mineAttk, health;
    public bool inConversation = false;
    SkillSheet skillsSheet;

    private void Awake() 
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        attackPos = transform.GetChild(0).GetComponent<Transform>();
        skillsSheet = new();
        HealthBar.instance.SetMaxHealth(health);
        ExpBar.instance.ResetExp();
    }

    private void Start() {
        CameraFollow.instance.SetFollowPlayer(true);
    }
    
    private void Update() 
    {
        // if(CorriodorFirstDungeonGenrator.instance.generating)
        //     return;

        if(inConversation)
            return;

        #region attackPos
        float x = Camera.main.ScreenToWorldPoint(Input.mousePosition).x - transform.position.x;
        float y = Camera.main.ScreenToWorldPoint(Input.mousePosition).y - transform.position.y;

        if(x < -offset)
            x = -offset;
        if(x > offset)
            x = offset;

         if(y < -offset)
            y = -offset;
        if(y > offset)
            y = offset;

        attackPos.localPosition = new Vector2(x, y);
        #endregion
        
        switch (state)
        {
            case PlayerState.normal:
                horizontal = Input.GetAxisRaw("Horizontal");
                vertical = Input.GetAxisRaw("Vertical");
                atkDelay -= Time.deltaTime;
                if(Input.GetKeyDown(KeyCode.LeftAlt))
                {
                    rollDir = new Vector2(horizontal, vertical);
                    rollSpeed = maxRollSpeed;
                    state = PlayerState.rolling;
                }

                if(Input.GetMouseButtonDown(0) && atkDelay <= 0)
                {
                    animator.SetTrigger("attack");
                    atkDelay = 0.3f;
                    attkForce = maxAttkForce;
                    attackDir = new Vector2(Mathf.Clamp(attackPos.localPosition.x, -1, 1), Mathf.Clamp(attackPos.localPosition.y, -1, 1));
                    AnimateAttack();
                    Attack();
                }

                if(Input.GetMouseButtonDown(1) && atkDelay <= 0)
                {
                    atkDelay = 0.3f;
                    attkForce = maxAttkForce;
                    Mine();
                }          
                break;

            case PlayerState.rolling:
                float rollSpeedDrop = 5f;
                rollSpeed -= rollSpeed * rollSpeedDrop * Time.deltaTime;

                if(rollSpeed < rollSpeedMin)
                    state = PlayerState.normal;
                break;

            case PlayerState.attacking:
                float attackSpeedDrop = 5f;
                attkForce -= attkForce * attackSpeedDrop * Time.deltaTime;

                if(attkForce < attkForceMin)
                    state = PlayerState.normal;
                break;

            case PlayerState.mine:
                float mineSpeedDrop = 5f;
                attkForce -= attkForce * mineSpeedDrop * Time.deltaTime;

                if(attkForce < attkForceMin)
                    state = PlayerState.normal;
                break;
        }

        Animate();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        switch (state)
        {
            case PlayerState.normal:
                rb.linearVelocityX = horizontal * speed;
                rb.linearVelocityY = vertical * speed;
                break;

            case PlayerState.rolling:
                rb.linearVelocity = rollDir * rollSpeed;
                break;

            case PlayerState.attacking:
                if(horizontal != 0 || vertical != 0)
                    break;
                rb.linearVelocity = attackDir * attkForce;
                break;
        }
        
    }

    public void Animate()
    {
        int x = 0;

        if(rb.linearVelocity == Vector2.zero)
        {
            x = 0;
        }
            
        if(horizontal > 0)
        {
            x = 1;
        }
        
        if(horizontal < 0)
        {
            x = 4;
        }

        if(vertical > 0)
            x = 2;

        if(vertical < 0)
            x = 3;

        animator.SetInteger("walk", x);
    }

    void AnimateAttack()
    {

        int y = 0;
        
        if(attackPos.localPosition.y > 0)
            y = 1;
        else
            y = 0;
        
        
        if(attackPos.localPosition.x < -bound && attackPos.localPosition.y <= bound && attackPos.localPosition.y >= -bound)
        {
            //attack left
            y = 3;
        }

        if(attackPos.localPosition.x > bound && attackPos.localPosition.y <= bound && attackPos.localPosition.y >= -bound)
        {
            //attack right
            y = 2;
        }
            
        animator.SetInteger("attackPos", y);
        CameraFollow.instance.Shake();
    }

    public void Attack()
    {
        state = PlayerState.attacking;

        Collider2D[] cols = Physics2D.OverlapCircleAll(attackPos.position, range);

        foreach (var item in cols)
        {
            if(item.tag == "Enemy")
            {
                item.GetComponent<IEnemy>().TakeDamge(damage);
            }
        }   
    }

    private void Mine()
    {
        state = PlayerState.mine;

        Collider2D[] cols = Physics2D.OverlapCircleAll(attackPos.position, range);

        foreach (var item in cols)
        {
            if(item.tag == "Resource")
            {
                item.GetComponent<Mineable>().TakeDamge(mineAttk);
            }
        }
    }

    public void SetConversation(bool t)
    {
        inConversation = t;
    }

    public void AddExp(float amount)
    {
        exp += amount;
        ExpBar.instance.SetExp(exp);
        if(exp >= 100)
        {
            if(exp > 100)
            {
                LevelUp();
                exp -= 100;
                return;
            }

            LevelUp();
            exp = 0;
        }
    }

    public void LevelUp()
    {
        skillsSheet.LevelUp();
        ExpBar.instance.ResetExp();
    }

    public void TakeDamage(int x)
    {
        health -= x;
        HealthBar.instance.SetHealth(health);
        if(health < 0)
            Die();
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}

public class SkillSheet
{
    Dictionary<string, int> skills = new Dictionary<string, int>();

    public SkillSheet()
    {
        skills.Add("Acrobatics", RandomSkill());
        skills.Add("Strength", RandomSkill());
        skills.Add("Lockpicking", RandomSkill());
        skills.Add("Medicine", RandomSkill());
        skills.Add("Speed", RandomSkill());
        skills.Add("Ranged", RandomSkill());
        skills.Add("Barter", RandomSkill());
        skills.Add("Speech", RandomSkill());
        skills.Add("Mine", RandomSkill());
        skills.Add("Discovery", RandomSkill());

    }

    public void LevelUp()
    {
        List<string> list = new();
        int x = 0;
        while(x < 3)
        {
            string s = skills.ElementAt(UnityEngine.Random.Range(0, skills.Count)).Key;
            if(list.Contains(s))
              continue;

            list.Add(s);
            skills[s] += UnityEngine.Random.Range(1, 3);
            if(skills[s] > 100)
                skills[s] = 100;
            
            x++;
        }

        Print();
    }

    public void Print()
    {
        foreach (var item in skills)
        {
            Debug.Log(item.Key + " " + item.Value);
        }
    }

    public int RandomSkill(int min = 0, int max = 100)
    {
        return UnityEngine.Random.Range(min, max);
    }

    public int GetSkill(string skill)
    {
        int x = skills[skill];
        return x;
    }
}