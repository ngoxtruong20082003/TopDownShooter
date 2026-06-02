using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Toast : MonoBehaviour
{
    public static Toast Instance {get; private set;}
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float duration = 2f;

    private float hideTime;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if(panel != null) 
            panel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(panel != null && panel.activeSelf && Time.unscaledTime >= hideTime)
            panel.SetActive(false);
    }

    public void Show(string message)
    {
        if(panel == null || text == null) return;
        text.text = message;
        panel.SetActive(true);
        hideTime = Time.unscaledTime + duration;
    }
}
