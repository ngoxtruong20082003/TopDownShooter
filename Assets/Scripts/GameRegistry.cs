using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameRegistry : MonoBehaviour
{
    public static GameRegistry Instance {get; private set;}

    [SerializeField] private ItemDatabase itemDatabase;
    public ItemDatabase Items => itemDatabase;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        if(itemDatabase != null)
            itemDatabase.BuildLookup(); 
    }
}
