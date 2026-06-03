using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelProgressManager : MonoBehaviour
{

    public static LevelProgressManager Instance;

    [Header("Level Progress Flags")]
    public bool level1Done;
    public bool level2Done;
    public bool level3Done;
    public bool level4Done;

    [Header("Gate Level 4")]
    public GameObject gateLevel4;
    public GameObject gateLevel5;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void MarkLevelComplete(int levelIndex)
    {
        switch (levelIndex) 
        {
            case 1: level1Done = true; break;
            case 2: level2Done = true; break;
            case 3: level3Done = true; break;
            case 4: level4Done = true; break;
        }


        CheckGates();

    }
    void CheckGates()
    {
        //Open Gate Level 4
        if (level1Done && level2Done && level3Done)
        {
            if (gateLevel4 != null)
                gateLevel4.SetActive(true);     // gate kebuka
        }


        //Open Gate Level 5
        if (level4Done)
        {
            if (gateLevel5 != null)
                gateLevel5.SetActive(true);     // gate kebuka
        }
    }

   
}

