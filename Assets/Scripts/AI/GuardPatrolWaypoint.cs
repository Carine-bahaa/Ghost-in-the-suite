using UnityEngine;

/// <summary>Waypoint marker with the guard's pause time for this route point.</summary>
[DisallowMultipleComponent]
public sealed class GuardPatrolWaypoint : MonoBehaviour
{
    [SerializeField, Min(0f)] private float waitTime = 1f;

    public float WaitTime => waitTime;

    public void SetWaitTime(float seconds)
    {
        waitTime = Mathf.Max(0f, seconds);
    }
}
