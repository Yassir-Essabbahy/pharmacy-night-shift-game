using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class CustomerMovement : MonoBehaviour
{

    [Header("References")]
    public Animator animator;

    [Header("Navigation")]
    public Transform targetDestination;
    private NavMeshAgent agent;
    private bool hasArrived = false;
    private bool isLeaving = false;

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip bellClip;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null) animator = GetComponentInChildren<Animator>();

        // FORCE the agent onto the NavMesh instantly to prevent errors
        agent.Warp(transform.position);

        // Safety check before setting destination
        if (targetDestination != null && agent.isOnNavMesh)
        {
            agent.SetDestination(targetDestination.position);
        }
    }

    void Update()
    {
        // SAFETY CHECK: If the agent isn't fully on the mesh yet, do nothing. 
        // This completely stops the "GetRemainingDistance" error!
        if (!agent.isOnNavMesh) return;

        // ----Animator LOGIC-------------
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }

        //check if we still moving
        if (!hasArrived && targetDestination != null)
        {
            // Now it is safe to check the remaining distance
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                if (isLeaving)
                {
                    Destroy(gameObject);   
                }
                else
                {
                ArrivedAtCounter();
                    
                }
            }
        }         
    }

    private void ArrivedAtCounter()
    {
        hasArrived = true;

        //Stop the agent
        agent.isStopped = true;
        agent.updateRotation = false;

        //rotate to face the player
        if (targetDestination != null)
        {
            transform.rotation = targetDestination.rotation; 
        }
        //enable interaction
        gameObject.tag = "InteractNPC";

        AudioSource.PlayClipAtPoint(bellClip, transform.position);

        Debug.Log("Customer has arrived at the counter.");


        // TODO : BELL SOUND HERE 
    }

public void LeaveStore(Transform exitPoint)
    {
        // Safety check: Did we forget to assign the exit point in the inspector?
        if (exitPoint == null)
        {
            Debug.LogError("Exit point is missing! The NPC doesn't know where to go.");
            return;
        }

        // THIS IS CRITICAL FOR TESTING: 
        // If you don't see this in your Console, your dialogue script is NOT calling this method!
        Debug.Log("NPC was told to leave! Heading to: " + exitPoint.name);

        isLeaving = true;
        hasArrived = false;

        // Reset the path to clear its memory of stopping at the counter
        agent.ResetPath(); 
        
        agent.isStopped = false;
        agent.updateRotation = true;
        
        gameObject.tag = "Untagged";

        targetDestination = exitPoint;
        agent.SetDestination(exitPoint.position);
    }
}