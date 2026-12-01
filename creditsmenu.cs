using UnityEngine;

public class CreditsMenu : MonoBehaviour
{
    [Header("UI Panel")]
    [SerializeField] private GameObject creditsPanel; // Drag your Credits Panel here

    private void Start()
    {
        // Ensure the credits panel is hidden when the game starts
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }
    }

    // Call this method from your Main Menu "Credits" Button (OnClick event)
    public void OpenCredits()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(true);
        }
    }

    // Call this method from your Credits Panel's cross (X) Button (OnClick event)
    public void CloseCredits()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false);
        }
    }
}
