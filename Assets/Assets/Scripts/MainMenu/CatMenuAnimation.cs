
using UnityEngine;
using System.Collections;

public class CatMenuAnimation : MonoBehaviour
{
    [Header("Fade In")]
    [SerializeField] private float fadeDuration = 2f;

    [Header("Floating Animation")]
    [SerializeField] private float floatAmplitude = 40f;
    [SerializeField] private float floatSpeed = 2f;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    private Vector2 startPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;

        startPosition = rectTransform.anchoredPosition;
    }

    private void Start()
    {
        StartCoroutine(AnimateCat());
    }

    private IEnumerator AnimateCat()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);

            float offset = Mathf.Sin(elapsed * floatSpeed) * floatAmplitude;
            rectTransform.anchoredPosition = startPosition + Vector2.up * offset;

            yield return null;
        }

        canvasGroup.alpha = 1f;

        while (true)
        {
            float offset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
            rectTransform.anchoredPosition = startPosition + Vector2.up * offset;

            yield return null;
        }
    }
}
