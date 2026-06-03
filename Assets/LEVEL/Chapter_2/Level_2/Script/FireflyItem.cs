using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FireflyItem : MonoBehaviour
{
    [Header("Images")]
    public Image imageOff;
    public Image imageOn;

    [Header("Transition")]
    public float fadeDuration = 0.15f;

    [HideInInspector] public int index;
    private FireflyPuzzleManager manager;
    private Coroutine fadeRoutine;

    public void Init(FireflyPuzzleManager puzzleManager, int i)
    {
        manager = puzzleManager;
        index = i;

        SetImmediateOff();
    }

    void SetImmediateOff()
    {
        SetAlpha(imageOff, 1f);
        SetAlpha(imageOn, 0f);
    }

    public void SetOn()
    {
        StartFade(1f, 0f);
    }

    public void SetOff()
    {
        StartFade(0f, 1f);
    }

    void StartFade(float onTarget, float offTarget)
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeRoutine(onTarget, offTarget));
    }

    IEnumerator FadeRoutine(float onTarget, float offTarget)
    {
        float t = 0f;

        float onStart = imageOn.color.a;
        float offStart = imageOff.color.a;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float lerp = t / fadeDuration;

            SetAlpha(imageOn, Mathf.Lerp(onStart, onTarget, lerp));
            SetAlpha(imageOff, Mathf.Lerp(offStart, offTarget, lerp));

            yield return null;
        }

        SetAlpha(imageOn, onTarget);
        SetAlpha(imageOff, offTarget);
    }

    void SetAlpha(Image img, float a)
    {
        Color c = img.color;
        c.a = a;
        img.color = c;
    }

    public void Blink(float duration)
    {
        StartCoroutine(BlinkRoutine(duration));
    }

    IEnumerator BlinkRoutine(float duration)
    {
        SetOn();
        yield return new WaitForSeconds(duration);
        SetOff();
    }

    public void FireflyOnClick()
    {
        manager.OnFireflyClicked(this);
    }


}
