using System.Collections;
using UnityEngine;

public class LockedDoor : MonoBehaviour, IInteractable
{
    [Header("Key Reference")]
    [SerializeField] private DoorKey requiredKey; // Drag your key object from Hierarchy here

    [Header("Prompts & Messages")]
    [SerializeField] private string lockedPrompt = "Locked (Needs Key)";
    [SerializeField] private string openPrompt = "[E] Open Door";
    [SerializeField] private string closePrompt = "[E] Close Door";

    [Header("Door Settings")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 3f;

    [Header("Audio")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioClip doorLockedSFX; 
    [SerializeField] private AudioClip doorCreakOpenSFX;  // Creak SFX on open
    [SerializeField] private AudioClip doorCreakCloseSFX; // Creak SFX on close

    private bool _isOpen = false;
    private bool _isMoving = false;
    private Quaternion _closedRotation;
    private Quaternion _openRotation;

    private void Awake()
    {
        if (doorAudioSource == null)
        {
            doorAudioSource = GetComponent<AudioSource>();
        }
    }

    private void Start()
    {
        _closedRotation = transform.rotation;
        _openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0f, openAngle, 0f));
    }

    public string GetPromptText()
    {
        if (_isMoving) return "";

        // Door is open -> Prompt to close
        if (_isOpen) return closePrompt;

        // Door is closed & key hasn't been picked up -> Show locked prompt
        if (requiredKey != null && !requiredKey.HasBeenPickedUp)
        {
            return lockedPrompt;
        }

        // Door is closed & key is picked up -> Prompt to open
        return openPrompt;
    }

    public void Interact()
    {
        if (_isMoving) return;

        // Block if closed and key is missing
        if (!_isOpen && requiredKey != null && !requiredKey.HasBeenPickedUp)
        {
            PlaySFX(doorLockedSFX);
            return;
        }

        // Toggle open / close
        if (_isOpen)
        {
            StartCoroutine(MoveDoorRoutine(_closedRotation, doorCreakCloseSFX));
            _isOpen = false;
        }
        else
        {
            StartCoroutine(MoveDoorRoutine(_openRotation, doorCreakOpenSFX));
            _isOpen = true;
        }
    }

    private IEnumerator MoveDoorRoutine(Quaternion targetRot, AudioClip clip)
    {
        _isMoving = true;
        PlaySFX(clip);

        while (Quaternion.Angle(transform.rotation, targetRot) > 0.5f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * openSpeed);
            yield return null;
        }

        transform.rotation = targetRot;
        _isMoving = false;
    }

    private void PlaySFX(AudioClip clip)
    {
        if (doorAudioSource != null && clip != null)
        {
            doorAudioSource.PlayOneShot(clip);
        }
    }
}