using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class Puzzle2Manager : MonoBehaviour
{
    [Header("All Ropes in Scene")]
    public List<Rope2_UIManual> ropes = new List<Rope2_UIManual>();

    [Header("Center Image to Change Color")]
    public Image centerImage;
    public Image centerImage2;

    [Header("Color Settings")]
    public Color safeColor = Color.green;
    public Color dangerColor = Color.red;
    public Color normalColor = Color.white;
    public float colorFadeSpeed = 5f;

    [Header("Transition Objects (fade setelah puzzle solved)")]
    public GameObject puzzlePanel;  
    public GameObject resultImage;  
    public float objectFadeDuration = 1f;
    public float delayBeforeFade = 0.5f;

    private bool puzzleStarted = false;
    private bool transitionTriggered = false;
    private RectTransform centerRect;

    [Header("Trigger Reference")]
    public Level2Trigger level2Trigger;
    public PlayerMove player;
    [Header("Objects to Disable On Close")]
    public List<GameObject> objectsToDisable = new List<GameObject>();

    [Header("Permanent Disable After Clear")]
    public List<GameObject> permanentDisableObjects = new List<GameObject>();

    private bool puzzleCleared = false;





    void Start()
    {
        if (centerImage != null)
            centerRect = centerImage.GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        puzzleStarted = true;
        transitionTriggered = false;

        //freeze gerak player
        


        if (puzzlePanel)
        {
            var cg = puzzlePanel.GetComponent<CanvasGroup>();
            if (!cg) cg = puzzlePanel.AddComponent<CanvasGroup>();
            cg.alpha = 1;
            puzzlePanel.SetActive(true);
        }

        if (resultImage)
        {
            var cg = resultImage.GetComponent<CanvasGroup>();
            if (!cg) cg = resultImage.AddComponent<CanvasGroup>();
            cg.alpha = 0;
            resultImage.SetActive(false);
        }
    }

    void Update()
    {
        bool touchingCenter = CheckAnyRopeTouchCenter();
        bool isDanger = touchingCenter;


        Color targetColor1 = isDanger ? dangerColor : normalColor;
        Color targetColor2 = isDanger ? dangerColor : safeColor;

        if (centerImage)
            centerImage.color = Color.Lerp(centerImage.color, targetColor1, Time.deltaTime * colorFadeSpeed);
        if (centerImage2)
            centerImage2.color = Color.Lerp(centerImage2.color, targetColor2, Time.deltaTime * colorFadeSpeed);

        if (puzzleStarted && !transitionTriggered &&
            !touchingCenter &&
            NearlyEqual(centerImage.color, normalColor) &&
            NearlyEqual(centerImage2.color, safeColor))
        {
            StartCoroutine(FadeTransition());
            transitionTriggered = true;
        }

    }

    IEnumerator FadeTransition()
    {
        yield return new WaitForSeconds(delayBeforeFade);

        CanvasGroup puzzleGroup = puzzlePanel ? puzzlePanel.GetComponent<CanvasGroup>() : null;
        CanvasGroup resultGroup = resultImage ? resultImage.GetComponent<CanvasGroup>() : null;

        if (resultImage)
        {
            if (!resultGroup) resultGroup = resultImage.AddComponent<CanvasGroup>();
            resultImage.SetActive(true);
            resultGroup.alpha = 0;
        }

        // STEP 1: Fade out puzzlePanel dulu
        float t = 0f;
        while (t < objectFadeDuration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / objectFadeDuration);

            if (puzzleGroup) puzzleGroup.alpha = Mathf.Lerp(1f, 0f, progress);

            yield return null;
        }

        // Pastikan fade out beres
        if (puzzleGroup) puzzleGroup.alpha = 0f;
        yield return new WaitForSeconds(0.2f); // beri sedikit jeda supaya kelihatan smooth

        // STEP 2: Fade in resultImage
        t = 0f;
        while (t < objectFadeDuration)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / objectFadeDuration);

            if (resultGroup) resultGroup.alpha = Mathf.Lerp(0f, 1f, progress);

            yield return null;
        }

        if (resultGroup) resultGroup.alpha = 1f;

        if (puzzleGroup)
        {
            puzzleGroup.alpha = 0f;
            puzzleGroup.interactable = false;
            puzzleGroup.blocksRaycasts = false;
        }

        LevelProgressManager.Instance.MarkLevelComplete(2);
        OnPuzzleSolved();

    }

    // ----------------- Rope Logic -----------------
    bool CheckAnyRopeIntersection()
    {
        for (int i = 0; i < ropes.Count; i++)
        {
            for (int j = i + 1; j < ropes.Count; j++)
            {
                if (AreRopesIntersecting(ropes[i], ropes[j]))
                    return true;
            }
        }
        return false;
    }

    bool AreRopesIntersecting(Rope2_UIManual ropeA, Rope2_UIManual ropeB)
    {
        if (ropeA == null || ropeB == null || ropeA.line == null || ropeB.line == null)
            return false;

        List<Vector2> aWorld = new List<Vector2>();
        foreach (var p in ropeA.line.points)
            aWorld.Add(ropeA.line.transform.TransformPoint(p));

        List<Vector2> bWorld = new List<Vector2>();
        foreach (var p in ropeB.line.points)
            bWorld.Add(ropeB.line.transform.TransformPoint(p));

        for (int i = 0; i < aWorld.Count - 1; i++)
        {
            for (int j = 0; j < bWorld.Count - 1; j++)
            {
                if (LinesIntersect(aWorld[i], aWorld[i + 1], bWorld[j], bWorld[j + 1]))
                    return true;
            }
        }
        return false;
    }

    bool LinesIntersect(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
    {
        float d = (p2.x - p1.x) * (p4.y - p3.y) -
                  (p2.y - p1.y) * (p4.x - p3.x);
        if (Mathf.Abs(d) < 0.001f) return false;

        float u = ((p3.x - p1.x) * (p4.y - p3.y) -
                   (p3.y - p1.y) * (p4.x - p3.x)) / d;
        float v = ((p3.x - p1.x) * (p2.y - p1.y) -
                   (p3.y - p1.y) * (p2.x - p1.x)) / d;

        return (u >= 0 && u <= 1 && v >= 0 && v <= 1);
    }

    bool CheckAnyRopeTouchCenter()
    {
        if (centerRect == null) return false;

        Vector3[] corners = new Vector3[4];
        centerRect.GetWorldCorners(corners);
        Rect rect = new Rect(corners[0], corners[2] - corners[0]);

        foreach (var rope in ropes)
        {
            if (rope == null || rope.line == null) continue;
            foreach (var p in rope.line.points)
            {
                Vector2 worldPos = rope.transform.TransformPoint(p);
                if (rect.Contains(worldPos))
                    return true;
            }
        }
        return false;
    }

    bool NearlyEqual(Color a, Color b, float tolerance = 0.05f)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
    }

    void OnPuzzleSolved()
    {
        puzzleCleared = true;

        if (level2Trigger != null)
            level2Trigger.DisablePermanently();
    }
    public void ClosePuzzleManual()
    {
        // Unfreeze player
        if (player != null)
            player.UnfreezePlayer();

        // Tutup dari trigger
        if (level2Trigger != null)
            level2Trigger.ForceCloseFromPuzzle();

        // Matikan object tambahan
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        // Tutup panel puzzle
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        // 🔒 BARU MATI PERMANEN SETELAH PLAYER NUTUP
        if (puzzleCleared)
        {
            puzzleStarted = false;
            transitionTriggered = false;

            // Matikan script puzzle
            this.enabled = false;

            // (opsional) matikan GameObject puzzle
            gameObject.SetActive(false);
        }
    }









}
