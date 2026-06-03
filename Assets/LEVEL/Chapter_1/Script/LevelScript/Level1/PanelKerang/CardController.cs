using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Manager level 1
public class CardController : MonoBehaviour
{
    [Header("Card Settings")]
    [SerializeField] Sprite[] sprites;
    [SerializeField] Transform gridTransform;
    [SerializeField] Card cardPrefab;

    private List<Sprite> spritePairs;
    private Vector3 originalScale;

    private Card firstSelected;
    private Card secondSelected;
    private int matchCounts;

    [Header("Puzzle Reference")]
    public KerangPuzzle kerangPuzzle; // drag dari Inspector

    private void Start()
    {
        originalScale = gridTransform.localScale;
        PrepareSprites();
        CreateCards();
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

    private void CreateCards()
    {
        for (int i = 0; i < spritePairs.Count; i++)
        {
            Card card = Instantiate(cardPrefab, gridTransform);
            card.SetIconSprite(spritePairs[i]);
            card.controller = this;
        }
    }

    public void SetSelected(Card card)
    {
        if (!card.isSelected)
        {
            card.Show();

            if (firstSelected == null)
            {
                firstSelected = card;
                return;
            }

            if (secondSelected == null)
            {
                secondSelected = card;
                StartCoroutine(CheckMatching(firstSelected, secondSelected));
                firstSelected = null;
                secondSelected = null;
            }
        }
    }

    private IEnumerator CheckMatching(Card a, Card b)
    {
        yield return new WaitForSeconds(0.3f);

        if (a.iconSprite == b.iconSprite)
        {
            matchCounts++;

            if (matchCounts >= spritePairs.Count / 2)
            {
                // Semua kartu match → bounce dulu
                PrimeTween.Sequence.Create()
                    .Chain(PrimeTween.Tween.Scale(gridTransform, originalScale * 1.2f, 0.6f, ease: PrimeTween.Ease.OutBack))
                    .Chain(PrimeTween.Tween.Scale(gridTransform, originalScale, 0.5f, ease: PrimeTween.Ease.InBack))
                    .OnComplete(() =>
                    {
                        gridTransform.localScale = originalScale;

                        if (kerangPuzzle != null)
                        {
                            // listen event
                            kerangPuzzle.OnPuzzleClosed += () =>
                            {
                                kerangPuzzle.PlayKerangSequence();
                            };

                            kerangPuzzle.ClosePuzzleSmooth(0.6f); // smooth fade
                        }
                    });

            }
        }
        else
        {
            // ❌ not match
            a.Hide();
            b.Hide();
        }
    }

    private void ShuffleSprites(List<Sprite> spriteList)
    {
        for (int i = spriteList.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            // swap
            Sprite temp = spriteList[i];
            spriteList[i] = spriteList[randomIndex];
            spriteList[randomIndex] = temp;
        }
    }
}
