using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Roaming Settings")]
    public float roamRadius = 20.0f;
    public Transform roamCenter;
    private float arrivalThreshold = 0.5f;
    private int maxSampleTries = 30;
    public float sampleMaxDistance = 5.0f;
    private float stuckSpeedThreshold = 0.1f;
    public float stuckTime = 2.0f;

    private NavMeshAgent agent;
    private Vector3 home;
    private float slowTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        home = roamCenter ? roamCenter.position : transform.position;
        PickNewDestination();
    }

    // Update is called once per frame
    void Update()
    {
        if(!agent.pathPending && agent.remainingDistance <= arrivalThreshold)
        {
            PickNewDestination();
            return;
        }

        if(agent.velocity.magnitude < stuckSpeedThreshold * stuckSpeedThreshold)
        {
            slowTimer += Time.deltaTime;
            if(slowTimer >= stuckTime)
            {
                PickNewDestination();
                slowTimer = 0f;
            }
        }
        else
        {
            slowTimer = 0f;
        }
    }

    private void PickNewDestination()
    {
        Vector3 center = roamCenter ? roamCenter.position : home;
        for (int i = 0; i < maxSampleTries; i++)
        {
            Vector3 randomDirection = Random.insideUnitSphere * roamRadius;
            randomDirection += center;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomDirection, out hit, sampleMaxDistance, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
                return;
            }
        }

        // If we fail to find a valid point, just go back home
        agent.SetDestination(home);
    }


    void OnDrawGizmosSelected()
    {
        Vector3 center = roamCenter ? roamCenter.position : (Application.isPlaying ? home : transform.position);
        Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.25f);
        Gizmos.DrawSphere(center, 0.15f);
        Gizmos.DrawWireSphere(center, roamRadius);
    }

}
