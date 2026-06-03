using System.Collections.Generic;
using UnityEngine;

public class UIPuzzleManager : MonoBehaviour
{
    public static UIPuzzleManager instance;

    [Header("All Bottles")]
    public UIBottleDrag[] bottles;

    [Header("Reward")]
    public GameObject rewardObject;

    [Header("Random Cork")]
    [Range(0, 9)]
    public int corkCount = 1;

    private bool puzzleDone = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        AssignRandomCorks();
    }

    void AssignRandomCorks()
    {
        foreach (UIBottleDrag bottle in bottles)
        {
            bottle.needsCork = false;
            bottle.corkRemoved = false;

            if (bottle.corkObject != null)
            {
                bottle.corkObject.SetActive(false);
            }
        }

        List<int> usedIndexes =
            new List<int>();

        while (usedIndexes.Count < corkCount)
        {
            int randomIndex =
                Random.Range(0, bottles.Length);

            if (usedIndexes.Contains(randomIndex))
                continue;

            usedIndexes.Add(randomIndex);

            UIBottleDrag randomBottle =
                bottles[randomIndex];

            randomBottle.needsCork = true;

            if (randomBottle.corkObject != null)
            {
                randomBottle.corkObject.SetActive(true);
            }
        }
    }

    public void CheckPuzzle()
    {
        if (puzzleDone) return;

        foreach (UIBottleDrag bottle in bottles)
        {
            if (!bottle.IsLocked())
            {
                return;
            }
        }

        PuzzleComplete();
    }

    void PuzzleComplete()
    {
        puzzleDone = true;

        Debug.Log("Puzzle Complete!");

        if (rewardObject != null)
        {
            rewardObject.SetActive(true);
        }
    }
}