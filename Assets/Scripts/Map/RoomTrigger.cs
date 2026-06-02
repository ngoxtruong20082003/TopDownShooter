using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Room))]
public class RoomTrigger : MonoBehaviour
{
    [Header("Tag cua player de detect")]
    public string  playerTag = "Player";

    [Header("Door Barrier Prefab")]
    public GameObject doorBarrierVerticalPrefab;
    public GameObject doorBarrierHorizontalPrefab;

    [Header("Trang thai")]
    [SerializeField] private bool isActivated = false;
    [SerializeField] private bool isCleared = false;

    [Header("Enemy Spawning")]
    [Tooltip("Pool enemy prefab - Random chon 1 cho moi spawn point")]
    public List<GameObject> enemyPrefabs;

    [Tooltip("So enemy spawn(neu < so spawn point, se random chon)")]
    public int enemyCount = 3;

    private List<Enemy> aliveEnemies = new List<Enemy>();
    private Room room;
    public List<GameObject> spawnedBarriers = new List<GameObject>();

    void Awake()
    {
        room = GetComponent<Room>();
    }

    void Start()
    {
        if(room.type == RoomType.Combat || room.type == RoomType.Boss)
        {
            Invoke(nameof(SpawnEnemies),0.2f); // scan xong 0.2s sau moi sinh enemy
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag(playerTag)) return;
        if(isActivated) return;
        if(room.type != RoomType.Combat && room.type != RoomType.Boss) return;

        ActivateRoom();
    }    

    private void ActivateRoom()
    {
        isActivated = true;
        //Debug.Log($"[RoomTrigger] Player vao phong {room.type} tai {transform.position}");

        CloseDoors();

        if(room.type == RoomType.Boss)
        {
            AudioManager.Instance?.PlayBgm(AudioManager.Instance.bossMusic);
        }

        foreach(var enemy in aliveEnemies)
        {
            enemy.aiEnabled = true;
        }

        if(aliveEnemies.Count == 0)
        {
            OnRoomCleared();
        }
    }

    private void SpawnEnemies()
    {
        if(enemyPrefabs == null || enemyPrefabs.Count == 0)
        {
            //Debug.LogWarning($"[RoomTrigger] Phong {room.type} chua co enemy prefab");
            OnRoomCleared();
            return;
        }

        //Scale enemy count theo flood
        int actualCount = enemyCount;
        if(GameProgress.Instance != null && GameProgress.Instance.currentFloor > 1)
            actualCount = Mathf.RoundToInt(enemyCount * (1f + (GameProgress.Instance.currentFloor - 1) * 0.2f));

        int spawnCount = Mathf.Min(enemyCount, room.spawnPoints.Length);
        List<Transform> shuffled = new List<Transform>(room.spawnPoints);

        for(int i = 0; i < spawnCount; i++)
        {
            int idx = Random.Range(i, shuffled.Count);
            (shuffled[i], shuffled[idx]) = (shuffled[idx], shuffled[i]);

            Transform sp = shuffled[i];
            GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];
            GameObject inst = Instantiate(prefab, sp.position, Quaternion.identity, transform);

            Enemy enemy = inst.GetComponent<Enemy>();

            if(enemy == null)
            {
                //Debug.LogError($"Prefab {prefab.name} thieu Enemy.cs");
                Destroy(inst);
                continue;
            }

            enemy.OnDied += HandleEnemyDied;
            aliveEnemies.Add(enemy);
        }

        //Debug.Log($"[RoomTrigger] Spawn {aliveEnemies.Count} enemy");

        foreach(var enemy in aliveEnemies)
        {
            enemy.aiEnabled = false;
        }
    }

    private void HandleEnemyDied(Enemy enemy)
    {
        enemy.OnDied -= HandleEnemyDied;

        aliveEnemies.Remove(enemy);
        //Debug.Log($"[RoomTrigger] Enemy chet, con {aliveEnemies.Count} con");

        if(aliveEnemies.Count == 0)
        {
            OnRoomCleared();
        }
    }

    public void OnRoomCleared()
    {
        if(isCleared) return;
        isCleared = true;
        //Debug.Log($"[RoomTrigger] Phong {room.type} da clear!");

        OpenDoors();
    }

    private void CloseDoors()
    {
        DoorDirection[] allDirs =
        {
            DoorDirection.Top,
            DoorDirection.Bottom, 
            DoorDirection.Left, 
            DoorDirection.Right
        };

        foreach(var dir in allDirs)
        {
            if(!room.IsDoorOpen(dir)) continue;

            Transform doorAnchor = room.GetDoor(dir);
            if(doorAnchor == null) continue;

            GameObject barrierPrefab = (dir == DoorDirection.Top || dir == DoorDirection.Bottom) ? doorBarrierVerticalPrefab : doorBarrierHorizontalPrefab;

            if(barrierPrefab == null)
            {
                //Debug.LogWarning($"Chua gan DoorBarrier prefab cho huong {dir}");
                continue;
            }

            GameObject barrier = Instantiate(barrierPrefab, doorAnchor.position, Quaternion.identity, transform);
            barrier.name = $"Barrier_{dir}";
            spawnedBarriers.Add(barrier);
        }
    }

    private void OpenDoors()
    {
        foreach(var b in spawnedBarriers)
        {
            if(b != null) Destroy(b);
        }
        spawnedBarriers.Clear();
    }

    //=== DEBUG: Test mo cua ti inspector ===
    [ContextMenu("Test: Force Clear Room")]
    private void TestForceClear()
    {
        OnRoomCleared();
    }
}
