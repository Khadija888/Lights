using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour
{
    private Light _lightComponent;

    [Header("Intensity Settings")]
    [SerializeField] private float minIntensity = 0.2f;
    [SerializeField] private float maxIntensity = 1.8f;

    [Header("Timing Settings")]
    [SerializeField] private float minFlickerSpeed = 0.03f;
    [SerializeField] private float maxFlickerSpeed = 0.15f;

    [Header("Spooky Glitch / Blackout")]
    [Range(0f, 1f)]
    [SerializeField] private float blackoutChance = 0.12f;
    [SerializeField] private float blackoutDuration = 0.4f;

    [Header("Audio SFX Settings")]
    [SerializeField] private AudioSource audioSource;
    [Tooltip("Electric buzzing, light click, or short spark sounds.")]
    [SerializeField] private AudioClip[] flickerSFX;
    [Tooltip("Volume range for organic sound variations.")]
    [Range(0f, 1f)] [SerializeField] private float minVolume = 0.2f;
    [Range(0f, 1f)] [SerializeField] private float maxVolume = 0.6f;

    private void Awake()
    {
        _lightComponent = GetComponent<Light>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // Random chance for a complete blackout
            if (Random.value < blackoutChance)
            {
                _lightComponent.intensity = 0f;
                PlayRandomFlickerSound();
                yield return new WaitForSeconds(Random.Range(0.1f, blackoutDuration));
            }
            else
            {
                // Rapid flicker
                float newIntensity = Random.Range(minIntensity, maxIntensity);
                _lightComponent.intensity = newIntensity;

                // Play sound if intensity spikes high
                if (newIntensity > (maxIntensity * 0.7f) && Random.value < 0.4f)
                {
                    PlayRandomFlickerSound();
                }

                yield return new WaitForSeconds(Random.Range(minFlickerSpeed, maxFlickerSpeed));
            }
        }
    }

    private void PlayRandomFlickerSound()
    {
        if (audioSource != null && flickerSFX != null && flickerSFX.Length > 0)
        {
            // Pick a random clip from the array to prevent repetition
            AudioClip clip = flickerSFX[Random.Range(0, flickerSFX.Length)];
            if (clip != null)
            {
                float randomVol = Random.Range(minVolume, maxVolume);
                audioSource.PlayOneShot(clip, randomVol);
            }
        }
    }
}