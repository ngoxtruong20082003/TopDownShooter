using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CustomCursor : MonoBehaviour
{
    public static CustomCursor Instance {get; private set;}
    [SerializeField] private RectTransform crosshair;
    [SerializeField] private float scale= 1f;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        Cursor.visible = false;

        if(crosshair != null)
            crosshair.localScale = Vector3.one * scale;
    }

    void Update()
    {
       if(crosshair != null)
        crosshair.position = Mouse.current.position.ReadValue();
    }

    void OnDisable() => Cursor.visible = true;

//chỉ hoạt động trong Editor ( khi build game thì bỏ)
#if UNITY_EDITOR
    void OnValidate()
    {
        if(crosshair != null)
        {
            if (crosshair != null) 
                crosshair.localScale = Vector3.one * scale;
        }
    }
#endif
}
