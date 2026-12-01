using System.Collections;
using UnityEngine;
using TMPro;

public class GetReadyOverlay : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject readyCanvasPanel;
    [SerializeField] private TMP_Text countdownText;

    [Header("Countdown Settings")]
    [SerializeField] private int countdownSeconds = 3;
    [SerializeField] private string startMessage = "GET READY!";
    [SerializeField] private string goMessage = "GO!";

    private void Start()
    {
        if (readyCanvasPanel != null)
        {
            StartCoroutine(CountdownRoutine());
        }
    }

    private IEnumerator CountdownRoutine()
    {
        // Freeze gameplay during countdown
        Time.timeScale = 0f;
        readyCanvasPanel.SetActive(true);

        // Initial prompt display
        if (countdownText != null)
            countdownText.text = startMessage;
        
        yield return new WaitForSecondsRealtime(1f);

        // Numeric countdown loop
        for (int i = countdownSeconds; i > 0; i--)
        {
            if (countdownText != null)
                countdownText.text = i.ToString();
            
            yield return new WaitForSecondsRealtime(1f);
        }

        // Show "GO!" briefly
        if (countdownText != null)
            countdownText.text = goMessage;

        yield return new WaitForSecondsRealtime(0.5f);

        // Hide overlay and unfreeze gameplay
        readyCanvasPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}