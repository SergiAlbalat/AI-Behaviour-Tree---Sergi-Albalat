using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]

public class MoveBehaviour : MonoBehaviour
{
    private NavMeshAgent _agent;
    private float _patrolRange;
    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _patrolRange = GetComponent<SphereCollider>().radius;
    }
    public void SetPatrolDestination()
    {
        if (!_agent.pathPending && _agent.remainingDistance < 0.5f)
        {
            Vector3 newDestination = GetRandomPoint(transform.position, _patrolRange);
            if (newDestination != Vector3.zero)
            {
                _agent.SetDestination(newDestination);
            }
        }
    }
    private Vector3 GetRandomPoint(Vector3 center, float range)
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 randomPoint = center + Random.insideUnitSphere * range;
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 1, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return Vector3.zero;
    }
    public void SetChaseDestination(GameObject target)
    {
        if(target != null)
            _agent.SetDestination(target.transform.position);
    }
    public void StopMovement()
    {
        _agent.SetDestination(transform.position);
    }

}
