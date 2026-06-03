using System.Collections;
using UnityEngine;

public class FireflyPuzzleManager : MonoBehaviour
{
    public GameObject puzzlePanel;
    public FireflyItem[] fireflies;

    [Header("Settings")]
    public float blinkDuration = 0.4f;
    public float delayBetweenBlink = 0.5f;

    private int[] order;
    private int currentIndex;
    private bool canInput;

    private bool puzzleOpen;

    [Header("World Fireflies")]
    public FireFlyMoveArea[] worldFireflies;
    public Transform fireflyTarget;




    void Start()
    {
        puzzlePanel.SetActive(false);

        order = new int[fireflies.Length];
        for (int i = 0; i < order.Length; i++)
            order[i] = i;

        Shuffle(order); // 🔒 cuma sekali

        for (int i = 0; i < fireflies.Length; i++)
            fireflies[i].Init(this, i);
    }

    public void OpenPuzzle()
    {
        if ( puzzleOpen ) return;

        puzzleOpen = true;
        puzzlePanel.SetActive(true);
        ResetPuzzle();
        StartCoroutine(ShowOrder());
    }

    public void ClosePuzzle()
    {
        if (!puzzleOpen) return;

        StopAllCoroutines();
        puzzlePanel.SetActive(false);
        puzzleOpen = false;
        canInput = false;
    }


    void ResetPuzzle()
    {
        currentIndex = 0;
        canInput = false;

        foreach (var f in fireflies)
            f.SetOff();
    }

    IEnumerator ShowOrder()
    {
        yield return new WaitForSeconds(0.5f);

        foreach (int i in order)
        {
            fireflies[i].Blink(blinkDuration);
            yield return new WaitForSeconds(delayBetweenBlink);
        }

        canInput = true;
    }

    public void OnFireflyClicked(FireflyItem firefly)
    {
        if (!canInput) return;

        if (firefly.index == order[currentIndex])
        {
            firefly.SetOn();
            currentIndex++;

            if (currentIndex >= order.Length)
                StartCoroutine(CompletePuzzle());
        }
        else
        {
            StartCoroutine(FailPuzzle());
        }
    }

    IEnumerator FailPuzzle()
    {
        canInput = false;

        foreach (var f in fireflies)
            f.SetOff();

        ShufflePositions();
        yield return new WaitForSeconds(0.5f);

        currentIndex = 0;
        StartCoroutine(ShowOrder());
    }

    IEnumerator CompletePuzzle()
    {
        canInput = false;

        // cinematic: nyala sesuai urutan
        foreach (var f in fireflies)
            f.SetOff();

        yield return new WaitForSeconds(0.3f);

        foreach (int i in order)
        {
            fireflies[i].SetOn();
            yield return new WaitForSeconds(0.2f);
        }

        yield return new WaitForSeconds(0.8f);

        puzzlePanel.SetActive(false);
        puzzleOpen = false;

        foreach (var firefly in worldFireflies)
        {
            firefly.FlyToTarget(fireflyTarget);
        }


        // 🔥 di sini nanti trigger firefly world ke lentera
        Debug.Log("PUZZLE SELESAI");

    }

    void Shuffle(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int rnd = Random.Range(0, array.Length);
            (array[i], array[rnd]) = (array[rnd], array[i]);
        }
    }

    void ShufflePositions()
    {
        for (int i = 0; i < fireflies.Length; i++)
        {
            int rnd = Random.Range(0, fireflies.Length);
            Vector3 temp = fireflies[i].transform.position;
            fireflies[i].transform.position = fireflies[rnd].transform.position;
            fireflies[rnd].transform.position = temp;
        }
    }
}
