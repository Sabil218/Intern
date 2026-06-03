using UnityEngine;
using System;

public class CrabManager : MonoBehaviour
{
    public static CrabManager Instance;

    public int totalCrabs = 3;
    private int enteredCrabs = 0;

    public event Action OnAllCrabsEntered;

    void Awake()
    {
        Instance = this;
    }

    public void CrabEntered()
    {
        enteredCrabs++;
        Debug.Log("Kepiting masuk: " + enteredCrabs + "/" + totalCrabs);

        if (enteredCrabs >= totalCrabs)
        {
            Debug.Log("SEMUA kepiting masuk! Trigger event kamera!");
            OnAllCrabsEntered?.Invoke();
        }
    }

}
