using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyAIPath : MonoBehaviour
{
    private Seeker seeker;
    private Path currentPath;
    private int waypointIndex;
    [SerializeField] private float repathInterval = 0.5f;
    [SerializeField] private float waypointReachDist = 0.3f;
    private float lastRepathTime;

    void Awake() => seeker = GetComponent<Seeker>();

    public Vector2 GetMoveDir(Vector3 target)
    {
        if(seeker != null && Time.time - lastRepathTime > repathInterval && seeker.IsDone())
        {
            seeker.StartPath(transform.position, target, OnPathDone);
            lastRepathTime = Time.time;
        }

        if(currentPath == null || waypointIndex >= currentPath.vectorPath.Count)
            return Vector2.zero;
        
        Vector3 waypoint = currentPath.vectorPath[waypointIndex];
        Vector2 dir = ((Vector2)waypoint - (Vector2)transform.position).normalized;

        if(Vector2.Distance(transform.position, waypoint) < waypointReachDist) waypointIndex++;

        return dir;
    }

    void OnPathDone(Path p)
    {
        if(p.error) return;
        currentPath = p;
        waypointIndex = 0;
    }
}
