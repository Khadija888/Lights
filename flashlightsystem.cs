using UnityEngine;
using UnityEngine.UI;

public class FlashlightSystem : MonoBehaviour
{
    [Header("Flashlight References")]
    [SerializeField] private Light flashlightLight;      // Drag your camera/hand spotlight here
    [SerializeField] private KeyCode toggleKey = KeyCode.F;

    [Header("Battery Settings")]
    [SerializeField] private float maxBattery = 100f;
    [SerializeField] private float currentBattery = 100f;
    [SerializeField] private float drainRate = 5f;       // Battery lost per second when ON

    [Header("UI Reference")]
    [SerializeField] private Image batteryBarFill;       

    private bool _isOn = false;

    private void Start()
    {
        currentBattery = maxBattery;
        
        if (flashlightLight != null)
        {
            flashlightLight.enabled = false; 
        }

        UpdateBatteryUI();
    }

    private void Update()
    {
        // 1. Toggle with 'F' key
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleFlashlight();
        }

        // 2. Drain battery if active
        if (_isOn)
        {
            currentBattery -= drainRate * Time.deltaTime;
            currentBattery = Mathf.Clamp(currentBattery, 0f, maxBattery);

            UpdateBatteryUI();

            // Auto turn-off if battery hits zero
            if (currentBattery <= 0f)
            {
                TurnOffFlashlight();
            }
        }
    }

    private void ToggleFlashlight()
    {
        if (_isOn)
        {
            TurnOffFlashlight();
        }
        else
        {
            // Only turn on if there is battery charge left
            if (currentBattery > 0f)
            {
                TurnOnFlashlight();
            }
            else
            {
                Debug.Log("Battery is dead! Find a battery pickup.");
            }
        }
    }

    private void TurnOnFlashlight()
    {
        _isOn = true;
        if (flashlightLight != null) flashlightLight.enabled = true;
    }

    private void TurnOffFlashlight()
    {
        _isOn = false;
        if (flashlightLight != null) flashlightLight.enabled = false;
    }

    // Called when picking up a battery in the world
    public void AddBatteryCharge(float amount)
    {
        currentBattery += amount;
        currentBattery = Mathf.Clamp(currentBattery, 0f, maxBattery);
        UpdateBatteryUI();
        Debug.Log("Battery collected! Current charge: " + currentBattery);
    }

    private void UpdateBatteryUI()
    {
        if (batteryBarFill != null)
        {
            batteryBarFill.fillAmount = currentBattery / maxBattery;
        }
    }
}