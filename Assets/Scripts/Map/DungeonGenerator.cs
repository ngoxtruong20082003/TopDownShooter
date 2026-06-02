using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using Pathfinding;

public class DungeonGenerator : MonoBehaviour
{
    [Header("Tham So Layout")]
    [Tooltip("Tong so phong muon sinh")]
    public int roomCount = 8;

    [Tooltip("Seed cho random. De 0 = random that, Khac 0 = co dinh de debug")]
    public int seed = 0;

    [Header("Prefab phong")]
    public GameObject spawnRoomPrefab;
    public List<GameObject> combatRoomPrefabs;
    public GameObject shopRoomPrefab;
    public GameObject bossRoomPrefab;

    [Header("Khoang cach giua cac phong")]
    [Tooltip("Do tu tam phong nay den tam phong ke")]
    public Vector2 roomSpacing = new Vector2(34f, 24f);

    [Header("Parent cho phong spawn ra")]
    public Transform roomParent;

    [Header("Corridor Prefab")]
    public GameObject corridorHorizontalPrefab;
    public GameObject corridorVerticalPrefab;

    [Header("Door Plug")]
    public GameObject doorPlugVerticalPrefab;
    public GameObject doorPlugHorizontalPrefab;

    [Header("Player")]
    public Transform player;

    private Dictionary<Vector2Int, Room> spawnedRooms = new Dictionary<Vector2Int, Room>();
    private static readonly Vector2Int[] Directions = new Vector2Int[]
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    void Start()
    {
        BuildDungeon();
    }
    //Sinh layput dang grid logic. Tra ve Dictionary: vi tri drid -> loai phong
    public Dictionary<Vector2Int, RoomType> GenerateLayout()
    {
        if(seed != 0)
            Random.InitState(seed);
        var layout = new Dictionary<Vector2Int, RoomType>();

        Vector2Int spawnPos = Vector2Int.zero;
        layout.Add(spawnPos, RoomType.Spawn);

        Vector2Int firstRoom = spawnPos + Vector2Int.up;
        layout.Add(firstRoom, RoomType.Combat);
        Vector2Int currentPos = firstRoom;

        int safety = 0;
        const int MAX_SAFETY = 1000;

        int targetCount = roomCount - 1;

        while(layout.Count < roomCount && safety < MAX_SAFETY)
        {
            safety++;

            Vector2Int dir = Directions[Random.Range(0, Directions.Length)];
            Vector2Int nextPos = currentPos + dir;

            if(IsAdjacentToSpawn(nextPos) && nextPos != firstRoom)
            {
                continue;
            }

            if(layout.ContainsKey(nextPos))
            {
                 if(Random.value < 0.5f)
                {
                    currentPos = GetRandomKey(layout);
                }
                continue;
            }

            layout.Add(nextPos,RoomType.Combat);
            currentPos = nextPos;
        }

        if(safety >= MAX_SAFETY)
            Debug.LogWarning($"[DungeonGenerator] Đạt giới hạn safety ({MAX_SAFETY}). " +
                             $"Chỉ sinh được {layout.Count}/{roomCount} phòng.");

        AssignSpecialRoom(layout);
        return layout;
    }

    private bool IsAdjacentToSpawn(Vector2Int pos)
    {
        Vector2Int spawnPos = Vector2Int.zero;
        int dx = Mathf.Abs(pos.x - spawnPos.x);
        int dy = Mathf.Abs(pos.y - spawnPos.y);
        return(dx + dy) == 1;
    }
    private Vector2Int GetRandomKey(Dictionary<Vector2Int, RoomType> dict)
    {
        int randomIndex = Random.Range(0, dict.Count);
        int i = 0;
        foreach(var key in dict.Keys)
        {
            if(i == randomIndex) return key;
            i++;
        }
        return Vector2Int.zero;
    }

    // ============================================================
    //  DEBUG HELPERS — bấm chuột phải vào component để test
    // ============================================================

    [ContextMenu("Test Generate Layout")]
    private void TestGenerateLayout()
    {
        var layout = GenerateLayout();

        Debug.Log($"=== Sinh được {layout.Count} phòng ===");
        foreach (var kv in layout)
            Debug.Log($"  {kv.Key} → {kv.Value}");

        Debug.Log("\n" + DrawAscii(layout));
    }


    /// <summary>
    /// Vẽ layout dưới dạng ASCII trong console — dễ nhìn hơn list dài.
    /// </summary>
    private string DrawAscii(Dictionary<Vector2Int, RoomType> layout)
    {
        if (layout.Count == 0) return "(rỗng)";

        // Tìm bounding box của layout
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        foreach (var pos in layout.Keys)
        {
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.y < minY) minY = pos.y;
            if (pos.y > maxY) maxY = pos.y;
        }

        // Vẽ từ trên xuống dưới (Y cao → thấp)
        var sb = new StringBuilder();
        for (int y = maxY; y >= minY; y--)
        {
            for (int x = minX; x <= maxX; x++)
            {
                var pos = new Vector2Int(x, y);
                if (layout.TryGetValue(pos, out RoomType type))
                {
                    sb.Append(TypeToChar(type));
                }
                else
                {
                    sb.Append('.');
                }
                sb.Append(' '); // khoảng cách cho đỡ dính
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private char TypeToChar(RoomType type)
    {
        switch (type)
        {
            case RoomType.Spawn:  return 'S';
            case RoomType.Combat: return 'C';
            case RoomType.Shop:   return 'M'; // M = Market
            case RoomType.Boss:   return 'B';
            default: return '?';
        }
    }

    public void BuildDungeon()
    {
        ClearDungeon();

        Dictionary<Vector2Int, RoomType> layout = GenerateLayout();

        foreach(var kv in layout)
        {
            Vector2Int gridPos = kv.Key;
            RoomType type = kv.Value;

            GameObject prefab = PickPrefab(type);
            if(prefab == null)
            {
                Debug.LogWarning($"Khong co prefab cho type{type}, bo qua o {gridPos}");
                continue;
            }

            Vector3 worldPos = GridToWorld(gridPos);
            GameObject instance = Instantiate(prefab, worldPos, Quaternion.identity, roomParent);
            instance.name = $"Room_ {type}_{gridPos.x}_{gridPos.y}";

            Room roomComp = instance.GetComponent<Room>();
            if(roomComp == null)
            {
                Debug.LogError($"Prefab {prefab.name} thieu component Room.cs");
                continue;
            }

            spawnedRooms.Add(gridPos, roomComp);
        }

        SpawnCorridors();
        PlugUnusedDoors();
        SpawnPlayer();
        
        if(AstarPath.active != null) 
            AstarPath.active.Scan();

        Debug.Log("[DungeonGenerator] A* scan lai sau khi build");
        Debug.Log($"[DungeonGenerator] Build xong: {spawnedRooms.Count} phong.");
    }

/// Chuyển vị trí grid logic sang world position.
    private Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(
            gridPos.x * roomSpacing.x,
            gridPos.y * roomSpacing.y,
            0f
        );
    }

/// Chọn prefab phù hợp cho loại phòng. Combat có pool nên random.
    private GameObject PickPrefab(RoomType type)
    {
        switch(type)
        {
            case RoomType.Spawn:
                return spawnRoomPrefab;

            case RoomType.Combat:
                if(combatRoomPrefabs == null || combatRoomPrefabs.Count == 0)
                    return null;
                return combatRoomPrefabs[Random.Range(0, combatRoomPrefabs.Count)];

            case RoomType.Shop:
                return shopRoomPrefab;
            
            case RoomType.Boss:
                return bossRoomPrefab;

            default:
             return null;
        }
    }

/// Xóa toàn bộ phòng đã spawn (gọi trước khi rebuild).   
    public void ClearDungeon()
    {
        if(roomParent != null)
        {
            //Xoa tat ca cac con cua roomParent 
            for(int i = roomParent.childCount - 1; i >= 0; i--)
            {
                GameObject child = roomParent.GetChild(i).gameObject;
                if(Application.isPlaying)
                    Destroy(child);
                else
                    DestroyImmediate(child);
            }
        }
        spawnedRooms.Clear();
    }

    private static DoorDirection OppositeDirection(DoorDirection dir)
    {
        switch(dir)
        {
            case DoorDirection.Top: return DoorDirection.Bottom;
            case DoorDirection.Bottom: return DoorDirection.Top;
            case DoorDirection.Left: return DoorDirection.Right;
            case DoorDirection.Right: return DoorDirection.Left;
            default: return DoorDirection.Top;
        }
    } 

    private static Vector2Int DirectionToVector(DoorDirection dir)
    {
        switch(dir)
        {
           case DoorDirection.Top: return Vector2Int.up;
           case DoorDirection.Bottom: return Vector2Int.down;
           case DoorDirection.Left: return Vector2Int.left;
           case DoorDirection.Right: return Vector2Int.right;
           default: return Vector2Int.zero;
        }
    }

/// Sinh corridor giua cac cap phong ke nhau tren grid
    private void SpawnCorridors()
    {
        DoorDirection[] dirToCheck = { DoorDirection.Right, DoorDirection.Top };

        foreach(var kv in spawnedRooms)
        {
            Vector2Int gridPosA = kv.Key;
            Room roomA = kv.Value;

            foreach(var dir in dirToCheck)
            {
                Vector2Int gridPosB = gridPosA + DirectionToVector(dir);
                if(!spawnedRooms.TryGetValue(gridPosB, out Room roomB)) continue;

                Transform doorA = roomA.GetDoor(dir);
                Transform doorB = roomB.GetDoor(OppositeDirection(dir));
                if(doorA == null || doorB == null)
                {
                    Debug.LogWarning($"Phong {gridPosA} hoac {gridPosB} thieu cua khop huong {dir} — bo qua corridor.");
                    continue;
                }

                //Chon prefab corridor phu hop huong
                GameObject prefab = (dir == DoorDirection.Right) ? corridorHorizontalPrefab : corridorVerticalPrefab;

                if(prefab == null)
                {
                    Debug.LogWarning("Chua gan corridor prefab cho huong " + dir);
                    continue;
                }

                //Instantiate corridor
                GameObject instance = Instantiate(prefab,Vector3.zero, Quaternion.identity, roomParent);
                instance.name = $"Corridor_{gridPosA}_{gridPosB}";

                Corridor corr = instance.GetComponent<Corridor>();
                if(corr == null || corr.endA ==null)
                {
                    Debug.LogError($"Corridor prefab {prefab.name} thieu component hoac endA");
                    continue;
                }
                
                Vector3 offset = doorA.position - corr.endA.position;
                instance.transform.position += offset;

                roomA.MarkDoorOpen(dir);
                roomB.MarkDoorOpen(OppositeDirection(dir));
            }
        }
    }

/// Bit cac cua khong co phong ke
    private void PlugUnusedDoors()
    {
        DoorDirection[] allDirs =
        {
            DoorDirection.Top, DoorDirection.Bottom,
            DoorDirection.Left, DoorDirection.Right,
        };

        foreach(var kv in spawnedRooms)
        {
            Vector2Int gridPos = kv.Key;
            Room room = kv.Value;

            foreach(var dir in allDirs)
            {
                if(!room.HasDoor(dir)) continue;

                Vector2Int neighborPos = gridPos + DirectionToVector(dir);
                if(spawnedRooms.ContainsKey(neighborPos)) continue;

                GameObject plugPrefab = (dir == DoorDirection.Top || dir == DoorDirection.Bottom) ? doorPlugVerticalPrefab : doorPlugHorizontalPrefab;

                if(plugPrefab == null)
                {
                    Debug.LogWarning($"Chua gan prefab DoorPlug cho huong {dir}");
                    continue;
                }

                Transform doorAnchor = room.GetDoor(dir);
                GameObject plug = Instantiate(plugPrefab, doorAnchor.position, Quaternion.identity, roomParent);
                plug.name = $"Plug_{gridPos}_{dir}";
            }
        }
    }

/// Dem so o lan can (4 huong) ci trong layout
    private int CountNeighbors(Dictionary<Vector2Int, RoomType> layout, Vector2Int pos)
    {
        int count = 0;
        Vector2Int[] dirs = {Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right};
        foreach(var d in dirs)
        {
            if(layout.ContainsKey(pos + d)) count++;
        }
        return count;
    }

///Sau khi sinh layout  all_combat, danh dau 1 phong lam boss 1 phong lam shop
    private void AssignSpecialRoom(Dictionary<Vector2Int, RoomType> layout)
    {
        Vector2Int? farthestCombat = null;
        int maxDist = -1;
        foreach(var kv in layout)
        {
            if(kv.Value != RoomType.Combat) continue;
            int dist = Mathf.Abs(kv.Key.x) + Mathf.Abs(kv.Key.y);

            if(dist > maxDist)
            {
                maxDist = dist;
                farthestCombat = kv.Key;
            }
        }

        if(!farthestCombat.HasValue)
        {
            Debug.LogWarning("Khong co phong Combat nao - khong the dat Boss");
            return;
        }

        //Dat Boss o ngay phia tren phong xa nhat
        Vector2Int bossPos = farthestCombat.Value + Vector2Int.up;

        //Dam bao vi tri Boss chua co phong
        if(layout.ContainsKey(bossPos))
        {
            Debug.LogWarning($"Vi tri Boss {bossPos} da co phong — thu huong khac... " +
                                "Game van chay duoc nhung Boss dat tam o vi tri nay.");
        }

        layout[bossPos] = RoomType.Boss;
        Debug.Log($"[DungeonGenerator] Boss dat tai {bossPos} phia tren phong {farthestCombat.Value}");

        int floor = GameProgress.Instance != null ? GameProgress.Instance.currentFloor : 1;
        bool shouldSpawnShop = (floor % 2 == 1); //chi dat shop o cac floor le ( 1, 3, 5 ...)

        if(!shouldSpawnShop)
        {
            Debug.LogWarning($"[DungeonGenerator] Floor {floor} chẵn — bỏ qua spawn shop");
            return;
        }

        List<Vector2Int> leaves = new List<Vector2Int>();

        foreach(var kv in layout)
        {
            if(kv.Value != RoomType.Combat) continue;

            if(kv.Key == farthestCombat.Value) continue;

            if(CountNeighbors(layout, kv.Key) == 1)
                leaves.Add(kv.Key);
        }

        if(leaves.Count > 0)
        {
            Vector2Int shopPos = leaves[Random.Range(0, leaves.Count)];
            layout[shopPos] = RoomType.Shop;
            Debug.Log($"[DungeonGenerator] dat shop tai {shopPos}");
        }
        else
        {
            var fallback = new List<Vector2Int>();
            foreach(var kv in layout)
            {
                if(kv.Value == RoomType.Combat && kv.Key != farthestCombat.Value)
                    fallback.Add(kv.Key);
            }
            if(fallback.Count > 0)
            {
                Vector2Int shopPos = fallback[Random.Range(0, fallback.Count)];
                layout[shopPos] = RoomType.Shop;
                Debug.Log($"[DungeonGenerator] Khong co la — dat shop tam o {shopPos}");
            }
            else
            {
                Debug.LogWarning("Khong co combat room nao de dat shop");
            }
        }
    } 

/// Tele player vao phong spawnRoom khi build xong
    private void SpawnPlayer()
    {
        if(player == null)
        {
            Debug.LogWarning("Chua gan player vao DungeonGenerator");
            return;
        }

        Room spawnRoom = null;
        foreach (var kv in spawnedRooms)
        {
            if(kv.Value.type == RoomType.Spawn)
            {
                spawnRoom = kv.Value;
                break;
            }
        }

        if(spawnRoom == null)
        {
            Debug.LogError("Khong tim thay spawnRoom ");
            return;
        }

        Vector3 spawnPos = (spawnRoom.playerSpawnPoint != null)? spawnRoom.playerSpawnPoint.position : spawnRoom.transform.position;

        player.position = spawnPos;
        Debug.Log($"[DungeonGenerator] Player spawn tai {spawnPos}");
    }


/// context test
    [ContextMenu("Build Dungeon")]
    private void TestBuildDungeon()
    {
        BuildDungeon();
    }

    [ContextMenu("Clear Dungeon")]
    private void TestClearDungeon()
    {
        ClearDungeon();
    }
}
