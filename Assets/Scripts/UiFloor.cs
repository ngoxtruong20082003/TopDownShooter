using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UiFloor : MonoBehaviour
{
   [SerializeField] private TextMeshProUGUI text;

    void Start()
    {
        int floor = GameProgress.Instance != null ? GameProgress.Instance.currentFloor : 1;
        if(text != null) 
            text.text = $"Floor {floor}";
    }
}
