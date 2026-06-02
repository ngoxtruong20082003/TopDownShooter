using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopRoomController : MonoBehaviour
{
    [SerializeField] private ShopSlot[] slots;
    [SerializeField] private int[] candidateIds = {1, 2, 100, 101, 102, 103, 104, 105, 200};

    void Start()
    {
        var ids = (int[])candidateIds.Clone();
        for(int i = 0; i < ids.Length; i++)
        {
            int j = Random.Range(i, ids.Length);
            (ids[i], ids[j]) = (ids[j], ids[i]);
        }

        for(int i = 0; i < slots.Length && i < ids.Length; i++)
        {
            slots[i].SetItemById(ids[i]);
        }
    }
}
