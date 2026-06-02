using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayMusic : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance?.PlayBgm(AudioManager.Instance.dungeonMusic);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
