using UnityEngine;
using UnityEngine.AI;

public static class NavMeshAgentExpantion
{
    public static bool IsMovingToDestination(this NavMeshAgent agent)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
            return false;

        if (agent.isStopped)
            return false;

        // 経路計算中なら「向かう準備中」として扱うかは仕様次第
        if (agent.pathPending)
            return true;

        if (!agent.hasPath)
            return false;

        // stoppingDistance 以内に入ったら到着扱い
        if (agent.remainingDistance <= agent.stoppingDistance)
            return false;

        return true;
    }
}
