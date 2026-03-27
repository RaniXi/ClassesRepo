using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;


public class BulletAI: MonoBehaviour
{
    public Transform target;

    public float updateRate = 0.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        
    }
    void Start()
    {
        InvokeRepeating(nameof(UpdatePath), 0f, updateRate);
    }

    // Update is called once per frame
    void UpdatePath()
    {
        if (target != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
        }
    }
}
