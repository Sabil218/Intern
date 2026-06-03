using UnityEngine;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class LenteraInteract : MonoBehaviour
{
    public GameObject promptUI;
    public GameObject ukiranPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI ukiranText;
    public Animator panelAnimator;

    [Header("Ukiran & Jurnal")]
    public LocalizedString journalTitle;
    public LocalizedString TitleLantern;
    public LocalizedString ukiranKalimat;
    public Sprite journalImage;

    [Header("Typing Effect")]
    public float typingSpeed = 0.03f; // kecepatan efek ketik

    private bool playerInRange = false;
    
    private Coroutine typingRoutine;

    public PlayerMove player; 

    void Start()
    {
        promptUI.SetActive(false);
        ukiranPanel.SetActive(false);

        // 🔄 Kalau bahasa diganti, update teks real-time
        ukiranKalimat.StringChanged += (val) =>
        {
            if (ukiranPanel.activeSelf)
            {
                if (typingRoutine != null)
                    StopCoroutine(typingRoutine);
                typingRoutine = StartCoroutine(TypeText(val));
            }
        };

        TitleLantern.StringChanged += (val) =>
        {
            if (ukiranPanel.activeSelf)
                titleText.text = val;
        };



    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            // Kalau pemain di dekat lentera dan panel BELUM terbuka → buka ukiran
            if(playerInRange && !ukiranPanel.activeSelf)
            {
                ShowUkiran();
            }


            else if (ukiranPanel.activeSelf)
            {
                CloseUkiran();
            }
        }
    }

    void ShowUkiran()
    {
        if(player != null)
            player.FreezePlayer();

        ItemCollectorManager.Instance.MarkAsInteracted(gameObject);
        ukiranPanel.SetActive(true);


        // Ambil string terlokalisasi dan mulai ketik
        var op = ukiranKalimat.GetLocalizedStringAsync();
        op.Completed += (result) =>
        {
            if (typingRoutine != null)
                StopCoroutine(typingRoutine);
            typingRoutine = StartCoroutine(TypeText(result.Result));
        };

        // Tambahkan ke jurnal
        JournalManager.Instance.AddEntry(journalTitle, ukiranKalimat, journalImage);

       

        var opTitle = TitleLantern.GetLocalizedStringAsync();
        opTitle.Completed += (result) =>
        {
            titleText.text = result.Result;
        };


    }



    IEnumerator TypeText(string fullText)
    {
        ukiranText.text = "";
        foreach (char c in fullText)
        {
            ukiranText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    public void CloseUkiran()
    {
        if(player != null)
            player.UnfreezePlayer();
        Invoke(nameof(DisablePanel), 0.2f);
                                                
    }                                                                                          
                                                                                               
    private void DisablePanel()                                                                
    {                                                                                          
        ukiranPanel.SetActive(false);                                                          
    }                                                                                          
                                                                                               
    private void OnTriggerEnter2D(Collider2D other)                                            
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            promptUI.SetActive(true);
           
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            promptUI.SetActive(false);
            ukiranPanel.SetActive(false);
        }
    }


}
