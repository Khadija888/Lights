using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainButtonsPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private Button closeCrossButton;

    [Header("Sensitivity Settings")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text sensitivityText;
    [SerializeField] private float minSensitivity = 0.5f;
    [SerializeField] private float maxSensitivity = 10f;

    [Header("Brightness Settings")]
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TMP_Text brightnessText;

    [Header("Speed Settings")]
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float maxSpeed = 12f;

    // Keys for PlayerPrefs
    private const string SENS_KEY = "PlayerSensitivity";
    private const string BRIGHT_KEY = "PlayerBrightness";
    private const string SPEED_KEY = "PlayerSpeed";

    private void Awake()
    {
        // Set slider boundaries (0 to 1 normalized range for simple percentage math)
        SetupSliderDefaults(sensitivitySlider);
        SetupSliderDefaults(brightnessSlider);
        SetupSliderDefaults(speedSlider);
    }

    private void Start()
    {
        // Wire up close button
        if (closeCrossButton != null)
        {
            closeCrossButton.onClick.AddListener(CloseOptionsMenu);
        }

        // Wire slider events
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        brightnessSlider.onValueChanged.AddListener(OnBrightnessChanged);
        speedSlider.onValueChanged.AddListener(OnSpeedChanged);

        // Load saved values or apply defaults
        LoadSettings();
    }

    private void SetupSliderDefaults(Slider slider)
    {
        if (slider == null) return;
        slider.minValue = 0f;
        slider.maxValue = 1f;
    }

    // Convert 0..1 slider value to 10%..100% range
    private int CalculateDisplayPercentage(float rawValue)
    {
        return Mathf.RoundToInt(Mathf.Lerp(10f, 100f, rawValue));
    }

    public void OnSensitivityChanged(float value)
    {
        if (sensitivityText != null)
            sensitivityText.text = CalculateDisplayPercentage(value) + "%";

        PlayerPrefs.SetFloat(SENS_KEY, value);
    }

    public void OnBrightnessChanged(float value)
    {
        if (brightnessText != null)
            brightnessText.text = CalculateDisplayPercentage(value) + "%";

        PlayerPrefs.SetFloat(BRIGHT_KEY, value);
        RenderSettings.ambientLight = Color.white * Mathf.Lerp(0.05f, 1f, value);
    }

    public void OnSpeedChanged(float value)
    {
        if (speedText != null)
            speedText.text = CalculateDisplayPercentage(value) + "%";

        PlayerPrefs.SetFloat(SPEED_KEY, value);
    }

    private void LoadSettings()
    {
        float sensVal = PlayerPrefs.GetFloat(SENS_KEY, 0.5f);
        float brightVal = PlayerPrefs.GetFloat(BRIGHT_KEY, 0.5f);
        float speedVal = PlayerPrefs.GetFloat(SPEED_KEY, 0.5f);

        sensitivitySlider.value = sensVal;
        brightnessSlider.value = brightVal;
        speedSlider.value = speedVal;

        OnSensitivityChanged(sensVal);
        OnBrightnessChanged(brightVal);
        OnSpeedChanged(speedVal);
    }

    public void OpenOptionsMenu()
    {
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(false);
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    public void CloseOptionsMenu()
    {
        if (mainButtonsPanel != null) mainButtonsPanel.SetActive(true);
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }
}
