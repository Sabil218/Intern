using UnityEngine;
using System.Collections.Generic;

public class ItemCollectorManager : MonoBehaviour
{
    public static ItemCollectorManager Instance;
 


    [Header("Jumlah interaksi minimum")]
    [SerializeField] private int requiredInteractions = 2;
    private int interactedCount = 0;

    private HashSet<GameObject> interactedObjects = new HashSet<GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
       

        // Hitung semua object dengan tag Interact
        GameObject[] interactables = GameObject.FindGameObjectsWithTag("Interact");
        Debug.Log("Total Interactable Object di scene: " + interactables.Length);
    }

    public void MarkAsInteracted(GameObject obj)
    {
        if (!interactedObjects.Contains(obj))
        {
            interactedObjects.Add(obj);
            interactedCount++;

            Debug.Log($"Interacted with: {obj.name} | total: {interactedCount}/{requiredInteractions}");

        }
    }

  
    
}
