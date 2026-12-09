using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleDropIn : MonoBehaviour
{
    [Header("Animation Settings")]
    public float dropHeight = 300f;        // How far above the resting spot letters start
    public float dropDuration = 0.4f;      // Time each letter takes to fall
    public float delayBetweenLetters = 0.08f; // Stagger delay between each letter

    private List<RectTransform> letters = new List<RectTransform>();
    private List<Vector2> targetPositions = new List<Vector2>();

    void Start()
    {
        // Grab all child letters in order (Letter_01 to Letter_09)
        foreach (Transform child in transform)
        {
            RectTransform rt = child.GetComponent<RectTransform>();
            if (rt != null)
            {
                letters.Add(rt);
                targetPositions.Add(rt.anchoredPosition);
            }
        }

        // Disable HorizontalLayoutGroup if present so it doesn't fight the animation
        HorizontalLayoutGroup layout = GetComponent<HorizontalLayoutGroup>();
        if (layout != null)
        {
            Canvas.ForceUpdateCanvases();
            // Re-capture positions after layout calculation
            for (int i = 0; i < letters.Count; i++)
                targetPositions[i] = letters[i].anchoredPosition;
            
            layout.enabled = false;
        }

        // Move all letters above the screen before starting
        for (int i = 0; i < letters.Count; i++)
        {
            letters[i].anchoredPosition = targetPositions[i] + new Vector2(0f, dropHeight);
        }

        StartCoroutine(AnimateLetters());
    }

    IEnumerator AnimateLetters()
    {
        for (int i = 0; i < letters.Count; i++)
        {
            StartCoroutine(DropSingleLetter(letters[i], targetPositions[i]));
            yield return new WaitForSeconds(delayBetweenLetters);
        }
    }

    IEnumerator DropSingleLetter(RectTransform letter, Vector2 targetPos)
    {
        Vector2 startPos = letter.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < dropDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dropDuration);
            
            // Smooth ease-out curve so it decelerates as it lands
            float easedT = 1f - Mathf.Pow(1f - t, 3f);
            
            letter.anchoredPosition = Vector2.Lerp(startPos, targetPos, easedT);
            yield return null;
        }

        letter.anchoredPosition = targetPos;
    }
}