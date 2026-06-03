using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PrimeTween;

public class KerangController : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    [SerializeField] Transform gridTransform;
    [SerializeField] Kerang kerangPrefab;

    private List<Sprite> spritePairs;

    Kerang firstSelected;
    Kerang secondSelected;

    int matchCounts;

    private void Start()
    {
        PrepareSprites();
        CreateKerang();
    }

    private void PrepareSprites()
    {
        spritePairs = new List<Sprite>();
        for (int i = 0; i < sprites.Length; i++)
        {
            spritePairs.Add(sprites[i]);
            spritePairs.Add(sprites[i]);
        }
        ShuffleSprites(spritePairs);
    }

    void CreateKerang()
    {
        int columnCount = 4;
        float spacing = 0.5f;
        Vector3 startPos = gridTransform.position;

        List<Kerang> kerangList = new List<Kerang>();

        for (int i = 0; i < spritePairs.Count; i++)
        {
            Kerang kerang = Instantiate(kerangPrefab, gridTransform);
            kerang.SetIconSprite(spritePairs[i]);
            kerang.controller = this;

            int row = i / columnCount;
            int col = i % columnCount;

            Vector3 pos = startPos + new Vector3(col * spacing, 0, -row * spacing);
            kerang.transform.position = pos;

            kerangList.Add(kerang);
        }

        // 🎲 Pilih 2 kerang random untuk bisa spawn kepiting
        if (kerangList.Count >= 2)
        {
            List<int> chosen = new List<int>();
            while (chosen.Count < 2)
            {
                int idx = Random.Range(0, kerangList.Count);
                if (!chosen.Contains(idx))
                {
                    chosen.Add(idx);
                    kerangList[idx].canSpawnCrab = true; // flag khusus
                }
            }
        }
    }

    public void SetSelected(Kerang kerang)
    {
        if (kerang.isSelected == false)
        {
            kerang.Show();

            if (firstSelected == null)
            {
                firstSelected = kerang;
                return;
            }

            if (secondSelected == null)
            {
                secondSelected = kerang;
                StartCoroutine(CheckMatching(firstSelected, secondSelected));
                firstSelected = null;
                secondSelected = null;
            }
        }
    }

    IEnumerator CheckMatching(Kerang a, Kerang b)
    {
        yield return new WaitForSeconds(0.3f);
        if (a.iconSprite == b.iconSprite)
        {
            matchCounts++;
            a.Lock();
            b.Lock();

            if (matchCounts >= spritePairs.Count / 2)
            {
                PrimeTween.Sequence.Create()
                    .Chain(PrimeTween.Tween.Scale(gridTransform, Vector3.one * 1.05f, 1f, ease: PrimeTween.Ease.OutBack)) // kecilin overshoot
                    .Chain(PrimeTween.Tween.Scale(gridTransform, Vector3.one, 0.1f, ease: PrimeTween.Ease.OutSine)); // balik halus
            }

        }
        else
        {
            a.Hide();
            b.Hide();
        }

    }

    void ShuffleSprites(List<Sprite> spriteList)
    {
        for (int i = spriteList.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            // swap elements at i and randomIndex
            Sprite temp = spriteList[i];
            spriteList[i] = spriteList[randomIndex];
            spriteList[randomIndex] = temp;
        }
    }
}
