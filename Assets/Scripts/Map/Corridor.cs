using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum  CorridorOrientation {Horizontal, Vertical}


public class Corridor : MonoBehaviour
{
    public CorridorOrientation orientation;

    [Header("2 dau corridor")]
    public Transform endA;
    public Transform endB;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        if(endA != null)
        {
            Gizmos.DrawWireSphere(endA.position, 0.4f);
        }
        if(endB != null)
        {
            Gizmos.DrawWireSphere(endB.position, 0.4f);
        }
        if(endA != null && endB != null)
        {
            Gizmos.DrawLine(endA.position, endB.position);
        }
    }
}
