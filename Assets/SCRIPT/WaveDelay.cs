using UnityEngine;
using System.Collections;

public class WaveDelay : MonoBehaviour
{
    [Tooltip("Animator ombak (kalau kosong, otomatis cari di child)")]
    public Animator[] waveAnimators;

    [Tooltip("Delay antara tiap ombak mulai (acak sedikit biar natural)")]
    public float delayBetweenWaves = 0.3f;

    [Tooltip("Variasi acak per ombak")]
    public float randomOffset = 0.2f;

    void Start()
    {
        if (waveAnimators == null || waveAnimators.Length == 0)
            waveAnimators = GetComponentsInChildren<Animator>();

        // Pastikan semua animator dimatikan dulu
        foreach (var anim in waveAnimators)
        {
            if (anim != null)
                anim.enabled = false;
        }

        StartCoroutine(StartWaves());
    }

    IEnumerator StartWaves()
    {
        foreach (var anim in waveAnimators)
        {
            if (anim == null) continue;

            float delay = delayBetweenWaves + Random.Range(0f, randomOffset);
            yield return new WaitForSeconds(delay);

            anim.enabled = true;
            anim.Play(anim.GetCurrentAnimatorClipInfo(0)[0].clip.name, 0, Random.Range(0f, 1f));
        }
    }
}
