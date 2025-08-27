using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Utilities;


[RequireComponent(typeof(DiceSides))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(AudioSource))]
public class DiceRoller : MonoBehaviour {
    [Header("Dice Rolling Settings")]
    [SerializeField] float rollForce = 50f;
    [SerializeField] float torqueAmount = 5f;
    [SerializeField] float maxRollTime = 3f;
    [SerializeField] float minAngularVelocity = 0.1f;
    [SerializeField] float smoothTime = 0.1f;
    [SerializeField] float maxSpeed = 15f;
    
    [Header("UI References")]
    [SerializeField] TMPro.TextMeshProUGUI resultText;

    [Header("Audio & Particle Effects")]
    [SerializeField] AudioClip shakeClip;
    [SerializeField] AudioClip rollClip;
    [SerializeField] AudioClip impactClip;
    [SerializeField] AudioClip finalResultClip;
    [SerializeField] GameObject impactEffect;
    [SerializeField] GameObject finalResultEffect;

    DiceSides diceSides;
    // AudioSource audioSource;
    Rigidbody rb;

    CountdownTimer rollTimer;
    
    public Vector3 originPosition;
    Vector3 currentVelocity;
    bool finalize;
    public int result;
    public static DiceRoller instance;
    [SerializeField]CanvasGroup cg;
    MeshRenderer mesh;

    void Awake() {
        instance = this;
        mesh = GetComponent<MeshRenderer>();
        diceSides = GetComponent<DiceSides>();
        // audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();

        resultText.text = "Click to roll";
        originPosition = transform.position;
        
        rollTimer = new CountdownTimer(maxRollTime);
        rollTimer.OnTimerStart += PerformInitialRoll;
        rollTimer.OnTimerStop += () => finalize = true;
        rb.useGravity = false;
    }

    private void Update() 
    {
        if(Input.GetKeyDown(KeyCode.Comma))
            Show();
    }

    void FixedUpdate() {

        rollTimer.Tick(Time.deltaTime);

        if (finalize) {
            MoveDiceToCenter();
        }
    }

    public void Roll()
    {
        result = 0;

        if (rollTimer.IsRunning)
        {
            Debug.Log("Running");
            return;
        }
        else
            rollTimer.Start();
    }

    void OnCollisionEnter(Collision col) {
        if (rollTimer.IsRunning && rollTimer.Progress < 0.5f && rb.angularVelocity.magnitude < minAngularVelocity) {
            finalize = true;
        }
        
        // audioSource.PlayOneShot(impactClip);
        // var particles = InstantiateFX(impactEffect, col.contacts[0].point, 1f);
        // Destroy(particles, 1f);
    }

    void PerformInitialRoll() {
        ResetDiceState();
        rb.useGravity = true;
        resultText.text = "";
        
        Vector3 targetPosition = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));
        rb.AddForce(targetPosition * rollForce, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * torqueAmount, ForceMode.Impulse);
        
        // audioSource.clip = shakeClip;
        // audioSource.loop = true;
        // audioSource.Play();
    }

    void MoveDiceToCenter() {
        transform.position = Vector3.SmoothDamp(transform.position, originPosition, ref currentVelocity, smoothTime, maxSpeed);

        if (Vector3.Distance(originPosition, transform.position) <= 5f) {
            FinalizeRoll();
        }
    }

    void FinalizeRoll() {
        rollTimer.Stop();
        finalize = false;
        ResetDiceState();
        
        // audioSource.loop = false;
        // audioSource.Stop();
        // audioSource.PlayOneShot(finalResultClip);
        
        // var particles = InstantiateFX(finalResultEffect, transform.position, 5f);
        // Destroy(particles, 3f);
        
        result = diceSides.GetMatch();
        Debug.Log($"Dice landed on {result}");
        resultText.text = result.ToString();
        StartCoroutine(Wait());
    }

    IEnumerator Wait() 
    {
        yield return new WaitForSeconds(2);
        Hide();
    }

    void ResetDiceState() {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = originPosition;
        rb.useGravity = false;
    }
    
    GameObject InstantiateFX(GameObject fx, Vector3 position, float size) {
        var particles = Instantiate(fx, position, Quaternion.identity);
        particles.transform.localScale = Vector3.one * size;
        return particles;
    }

     public void Show()
    {
        Player.instance.SetConversation(true);
        mesh.enabled = true;
        cg.alpha = 1;
        cg.interactable = true;
    }

    public void Hide()
    {
        mesh.enabled = false;
        cg.alpha = 0;
        cg.interactable = false;
        Player.instance.SetConversation(false);
    }
}
