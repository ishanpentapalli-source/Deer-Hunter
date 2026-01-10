using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DeerAI : MonoBehaviour
{
    public float roamRadius = 10f;
    public float roamInterval = 5f;  // Time between movement attempts
    public float roamTime = 4f;    // Time to keep running

    private NavMeshAgent agent;
    private Animator animator;

    private float roamCooldownTimer = 0f;  // Tracks time since last movement
    private float roamActiveTimer = 0f;    // Tracks how long the deer has been moving
    private bool isMoving = false;
   

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        roamCooldownTimer += Time.deltaTime;

        // Start moving if it's time
        if (!isMoving && roamCooldownTimer >= roamInterval)
        {
            Vector3 newPos = RandomNavSphere(transform.position, roamRadius, -5);
            agent.SetDestination(newPos);
            isMoving = true;
            roamActiveTimer = 0f;           // Reset run timer
            roamCooldownTimer = 0f;         // Reset cooldown
        }

        // If currently moving, count how long we've been moving
        if (isMoving)
        {
            roamActiveTimer += Time.deltaTime;

            if (roamActiveTimer >= roamTime)
            {
                isMoving = false;
                agent.ResetPath();  
            }
        }

        // Animator control
        animator.SetBool("Run", isMoving);
        animator.SetBool("Idle", !isMoving);
    }

    // Generates a random point on NavMesh within a given radius
    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;

        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);

        return navHit.position;
    }
    public int Health = 100;
    public Slider healthBar;

    public void TakeDamage(int damage)
    {
        Health -= damage;
        healthBar.value = Health;
        if (Health <= 0)
        {
            Debug.Log("Deer Down");
            
        }
    }
}
