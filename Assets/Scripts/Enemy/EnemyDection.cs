using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class EnemyDection : IEnemy
{
    [SerializeField]
    private List<SteeringBehaviour> steeringBehaviours;

    [SerializeField]
    private List<Detector> detectors;

    [SerializeField]
    private float detectionDelay = 0.05f, aiUpdateDelay = 0.06f, attackDelay = 1f, waitDelay = 3, maxWaitDelay = 3;    

    //Inputs sent from the Enemy AI to the Enemy controller
    public UnityEvent OnAttackPressed;
    public UnityEvent<Vector2> OnMovementInput, OnPointerInput;

    [SerializeField]
    private Vector2 movementInput;

    [SerializeField]
    private ContextSolver movementDirectionSolver;
    public Vector3 startPos;
    bool following = false;  
    Seeker seeker;

    private void Start()
    {   
        aiData = GetComponent<AiData>();
        //Detecting Player and Obstacles around
        InvokeRepeating("PerformDetection", 0, detectionDelay);
        seeker = GetComponent<Seeker>();
        startPos = transform.position;
        aiData.startPos = startPos;
    }

    private void PerformDetection()
    {
        foreach (Detector detector in detectors)
        {
            detector.Detect(aiData);
        }
    }

    private void Update()
    {
        if(CorriodorFirstDungeonGenrator.instance.generating)
            return;
            
        //Enemy AI movement based on Target availability
        if (aiData.currentTarget != null)
        {
            //Looking at the Target
            OnPointerInput?.Invoke(aiData.currentTarget.position);
            if (following == false)
            {
                following = true;
                StartCoroutine(ChaseAndAttack());
            }
        }
        else if (aiData.GetTargetsCount() > 0)
        {
            //Target acquisition logic
            aiData.currentTarget = aiData.targets[0];
        }
        //Moving the Agent
        OnMovementInput?.Invoke(movementInput);
    }

    private IEnumerator ChaseAndAttack()
    {
        if (aiData.currentTarget == null)
        {
            //Stopping Logic
            movementInput = Vector2.zero;
            following = false;
            StartCoroutine(WaitAndLook());   
            yield break;
        }
        else
        {
            float distance = Vector2.Distance(aiData.currentTarget.position, transform.position);

            if (distance < stats.attackDistance)
            {
                //Attack logic
                movementInput = Vector2.zero;
                OnAttackPressed?.Invoke();
                yield return new WaitForSeconds(attackDelay);
                StartCoroutine(ChaseAndAttack());
            }
            else
            {
                //Chase logic
                movementInput = movementDirectionSolver.GetDirectionToMove(steeringBehaviours, aiData);
                yield return new WaitForSeconds(aiUpdateDelay);
                StartCoroutine(ChaseAndAttack());
            }

        }
    }

    IEnumerator WaitAndLook()
    {
        Path p; 
        List<Vector3> nodes = new();
        
        waitDelay = maxWaitDelay;
        p = seeker.StartPath(transform.position, startPos);
        while(waitDelay > 0)
        {
            waitDelay -= Time.deltaTime;
            
            if(aiData.currentTarget != null)
                yield break;
            yield return null;
        }
        
        nodes = p.vectorPath;

        if(nodes.Count != p.vectorPath.Count)
        {
            nodes = p.vectorPath;
        }

        foreach (var node in nodes)
        {
            while(Vector2.Distance(transform.position, node) > 0.2f)
            {   
                float[] interests = new float[8];
                float[] dangers = new float[8];

                foreach (var detector in detectors)
                {
                    detector.Detect(aiData);
                }

                (dangers, interests) = steeringBehaviours[0].GetSteering(dangers, interests, aiData);
                (dangers, interests) = steeringBehaviours[1].GetSteering(dangers, interests, aiData);

                Vector2 directionToTarget = (Vector2)node - (Vector2)transform.position;

                for (int i = 0; i < interests.Length; i++)
                {
                    float result = Vector2.Dot(directionToTarget.normalized, Directions.eightDirections[i]);

                    //accept only directions at the less than 90 degrees to the target direction
                    if (result > 0)
                    {
                        float valueToPutIn = result;
                        if (valueToPutIn > interests[i])
                        {
                            interests[i] = valueToPutIn;
                        }
                    }
                }

                for (int i = 0; i < 8; i++)
                {
                    interests[i] = Mathf.Clamp01(interests[i] - dangers[i]);
                }

                //get the average direction
                Vector2 outputDirection = Vector2.zero;
                for (int i = 0; i < 8; i++)
                {
                    outputDirection += Directions.eightDirections[i] * interests[i];
                }

                outputDirection.Normalize();

                transform.position += (Vector3)outputDirection * stats.speed * Time.deltaTime;
                if(aiData.currentTarget != null)
                    yield break;

                yield return null;
            }  
        }
        Debug.Log("Complete");
    }


   

    public override void Move(Vector2 pos)
    {
        transform.position  += (Vector3)pos * stats.speed * Time.deltaTime;
    }

    public override void Attack()
    {
        Debug.Log("Attack");
    }
}
