using UnityEngine;
using Cinemachine;

public class CrabHoleCameraFocus : MonoBehaviour
{
    public CinemachineVirtualCamera vcamMain;
    public CinemachineVirtualCamera vcamZoom;
    

    [Header("Player")]
    public PlayerMove player; // drag di Inspector
    public float zoomDuration = 1f;

    void Start()
    {
        CrabManager.Instance.OnAllCrabsEntered += SwitchToZoomCamera;
    }

    void SwitchToZoomCamera()
    {
        vcamZoom.Priority = 20;
        vcamMain.Priority = 0;

        if (player != null)
        {
            player.FreezePlayer();
            player.Fade(1f, 0f, 1.5f);   // MC menghilang
           
        }

        StartCoroutine(StartCrabSequenceDelayed());
    }



    System.Collections.IEnumerator StartCrabSequenceDelayed()
    {
        yield return new WaitForSeconds(1f);

        var delivery = FindObjectOfType<CrabDeliveryController>();
        if (delivery != null)
        {
            delivery.BeginSequenceFromCamera();
        }

        LevelProgressManager.Instance.MarkLevelComplete(4);

    }

    public void ReturnToMainCamera()
    {
        vcamMain.Priority = 20;
        vcamZoom.Priority = 0;

        if (player != null)
        {
           
            player.Fade(0f, 1f, 1f);   // MC muncul lagi
            player.UnfreezePlayer();
        }
    }



}
