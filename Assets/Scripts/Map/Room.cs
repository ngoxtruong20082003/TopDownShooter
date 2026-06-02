using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// Loại phòng — sau này generator dùng để chọn prefab phù hợp
public enum RoomType
{
    Spawn,
    Combat,
    Shop,
    Boss
}

// 4 hướng cửa — quy ước cố định
public enum DoorDirection
{
    Top,
    Bottom,
    Left,
    Right
}

public class Room : MonoBehaviour
{
    [Header("Room")]
    public RoomType type;

    [Header("Door Anchors ")]
    [Tooltip("De null neu khong co cua")]
    public Transform doorTop;
    public Transform doorBottom;
    public Transform doorLeft;
    public Transform doorRight;

    [Header("Enemy Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Player Spawn Point")]
    public Transform playerSpawnPoint;

    private HashSet<DoorDirection> openDoors = new HashSet<DoorDirection>();

    public bool HasDoor(DoorDirection dir)
    {
        return GetDoor(dir) != null;
    }

    public Transform GetDoor(DoorDirection dir)
    {
        switch (dir)
        {
            case DoorDirection.Top:    return doorTop;
            case DoorDirection.Bottom: return doorBottom;
            case DoorDirection.Left:   return doorLeft;
            case DoorDirection.Right:  return doorRight;
            default: return null;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        DrawDoorGizmo(doorTop,    "Top");
        DrawDoorGizmo(doorBottom, "Bottom");
        DrawDoorGizmo(doorLeft,   "Left");
        DrawDoorGizmo(doorRight,  "Right");

        if(spawnPoints != null)
        {
            Gizmos.color = Color.red;
            foreach(var sp in spawnPoints)
            {
                if(sp != null)
                {
                    Gizmos.DrawWireSphere(sp.position, 0.4f);
                }
            }
        }
    }

    private void DrawDoorGizmo(Transform door, string label)
    {
        if (door == null) return;
        Gizmos.DrawWireSphere(door.position, 0.5f);
        
        Gizmos.color = new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawLine(transform.position, door.position);
        Gizmos.color = Color.yellow;
    }

    public void MarkDoorOpen(DoorDirection dir)
    {
        openDoors.Add(dir);
    }

    public bool IsDoorOpen(DoorDirection dir)
    {
        return openDoors.Contains(dir);
    }

    public IEnumerable<DoorDirection> GetOpenDoors()
    {
        return openDoors;
    }

}
