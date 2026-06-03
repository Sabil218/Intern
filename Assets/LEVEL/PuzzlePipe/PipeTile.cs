using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PipeTile : MonoBehaviour
{
    [Header("Pipe Settings")]
    public int correctRotation; // rotasi benar (0,90,180,270)
    public int currentRotation;
    public bool isActive;
    public bool isSource;
    public Image image;

    [Header("Connections (tetangga langsung)")]
    public List<PipeTile> connectedPipes = new List<PipeTile>();

    [Header("Sprites")]
    public Sprite inactiveSprite;
    public Sprite activeSprite;

    [Header("Rotation Settings")]
    public float rotationSpeed = 300f; // derajat per detik
    private bool isRotating = false;

    void Start()
    {
        if (image == null)
            image = GetComponent<Image>();

        currentRotation = Mathf.RoundToInt(transform.eulerAngles.z);
        UpdateSprite();

        if (isSource)
        {
            isActive = true;
            PropagateState();
        }
    }

    public void Rotate()
    {
        if (isRotating) return;
        StartCoroutine(SmoothRotate());
    }

    private IEnumerator SmoothRotate()
    {
        isRotating = true;
        float startZ = transform.eulerAngles.z;
        float endZ = startZ - 90f;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * (rotationSpeed / 90f);
            float z = Mathf.LerpAngle(startZ, endZ, t);
            transform.rotation = Quaternion.Euler(0, 0, z);
            yield return null;
        }

        transform.rotation = Quaternion.Euler(0, 0, Mathf.Round(endZ / 90f) * 90f);
        currentRotation = Mathf.RoundToInt(transform.eulerAngles.z);
        if (currentRotation < 0) currentRotation += 360;
        currentRotation %= 360;

        isRotating = false;

        // setelah rotasi, update sistem pipa
        foreach (var pipe in FindObjectsOfType<PipeTile>())
        {
            if (pipe.isSource)
                pipe.PropagateState();
        }
    }

    public void PropagateState()
    {
        // matikan semua dulu
        foreach (var pipe in FindObjectsOfType<PipeTile>())
        {
            pipe.isActive = false;
            pipe.UpdateSprite();
        }

        // nyalakan ulang dari sumber
        foreach (var pipe in FindObjectsOfType<PipeTile>())
        {
            if (pipe.isSource)
                pipe.ActivateConnected();
        }
    }

    private void ActivateConnected()
    {
        if (currentRotation != correctRotation)
            return;

        if (isActive)
            return;

        isActive = true;
        UpdateSprite();

        foreach (var neighbor in connectedPipes)
        {
            if (neighbor != null && neighbor.currentRotation == neighbor.correctRotation)
            {
                neighbor.ActivateConnected();
            }
        }
    }

    private void UpdateSprite()
    {
        if (image != null)
            image.sprite = isActive ? activeSprite : inactiveSprite;

        Debug.Log($"{name} => {(isActive ? "AKTIF" : "MATI")} (rot: {currentRotation})");
    }
}
