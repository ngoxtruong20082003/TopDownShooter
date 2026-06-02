using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName ="Shop/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    public List<ShopItem> items = new List<ShopItem>();

    private Dictionary<int, ShopItem> lookup;

    public void BuildLookup()
    {
        lookup = new Dictionary<int, ShopItem>();
        foreach(var item in items)
        {
            if(item == null) continue;
            if(lookup.ContainsKey(item.id))
            {
                Debug.LogWarning($"[ItemDatabase] trung id {item.id} : {item.name} vs {lookup[item.id].name}");
                continue;
            }
            lookup[item.id] = item;
        }    
    }

    public ShopItem GetById(int id)
    {
        if(lookup == null) 
            BuildLookup();
        return lookup.TryGetValue(id, out var item) ? item : null;
    }

#if UNITY_EDITOR
    [ContextMenu("Validate Database")]
    private void Validate()
    {
        BuildLookup();
        Debug.Log($"[ItemDatabase] {items.Count} items, {lookup.Count} unique ids");
    }
#endif
}
