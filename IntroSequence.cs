using System.Collections;
using UnityEngine;
using TMPro;

public class IntroSequence : MonoBehaviour
{
    [Header("UI Canvas References")]
    [SerializeField] private GameObject introCanvas;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text storyText;

    [Header("Fade & Display Timings (Seconds)")]
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float holdDuration = 2.0f;
    [SerializeField] private float fadeOutDuration = 1.5f;

    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip ambientSFX;

    private void Start()
    {
        if (canvasGroup == null && introCanvas != null)
        {
            canvasGroup = introCanvas.GetComponent<CanvasGroup>();
        }

        StartCoroutine(PlayIntroSequenceRoutine());
    }

    private IEnumerator PlayIntroSequenceRoutine()
    {
        // 1. Lock gameplay and mouse cursor
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (introCanvas != null) introCanvas.SetActive(true);

        // Start fully transparent
        if (canvasGroup != null) canvasGroup.alpha = 0f;

        // Play ambient sound/cue if assigned
        if (audioSource != null && ambientSFX != null)
        {
            audioSource.PlayOneShot(ambientSFX);
        }

        // 2. FADE IN
        float timer = 0f;
        while (timer < fadeInDuration)
        {
            timer += Time.unscaledDeltaTime;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Clamp01(timer / fadeInDuration);
            }
            yield return null;
        }

        if (canvasGroup != null) canvasGroup.alpha = 1f;

        // 3. HOLD DISPLAY
        yield return new WaitForSecondsRealtime(holdDuration);

        // 4. FADE OUT
        timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Clamp01(1f - (timer / fadeOutDuration));
            }
            yield return null;
        }

        if (canvasGroup != null) canvasGroup.alpha = 0f;

        // 5. Hide panel completely and unfreeze gameplay
        if (introCanvas != null) introCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
}
