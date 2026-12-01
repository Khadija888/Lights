using System.Collections;
using UnityEngine;

public class DrawerInteractable : MonoBehaviour, IInteractable
{
    [Header("Prompt Settings")]
    [SerializeField] private string openPrompt = "Open Drawer";
    [SerializeField] private string closePrompt = "Close Drawer";

    [Header("Position Offsets (Local Coordinates)")]
    [Tooltip("Leave as (0,0,0) so it always snaps back to its starting placed position.")]
    [SerializeField] private Vector3 closedOffset = Vector3.zero;

    [Tooltip("Local offset when opened. Adjust X, Y, or Z to slide outward.")]
    [SerializeField] private Vector3 openOffset = new Vector3(0.82f, -0.001f, 0.00092263f);

    [SerializeField] private float animationSpeed = 2f; // Distance units per second

    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSFX;
    [SerializeField] private AudioClip closeSFX;

    private bool _isOpen = false;
    private bool _isMoving = false;
    private Vector3 _startPosition;
    private Vector3 _closedTargetPos;
    private Vector3 _openTargetPos;

    private void Awake()
    {
        // Store exact editor placement before any physics/updates run
        _startPosition = transform.localPosition;
        _closedTargetPos = _startPosition + closedOffset;
        _openTargetPos = _startPosition + openOffset;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    #region IInteractable Implementation
    public string GetPromptText()
    {
        if (_isMoving) return "";
        return _isOpen ? $"[E] {closePrompt}" : $"[E] {openPrompt}";
    }

    public void Interact()
    {
        if (_isMoving) return;

        StopAllCoroutines();
        StartCoroutine(ToggleDrawerRoutine(!_isOpen));
    }
    #endregion

    private IEnumerator ToggleDrawerRoutine(bool open)
    {
        _isMoving = true;
        _isOpen = open;

        // Play Sound
        if (audioSource != null)
        {
            AudioClip clipToPlay = _isOpen ? openSFX : closeSFX;
            if (clipToPlay != null) audioSource.PlayOneShot(clipToPlay);
        }

        Vector3 targetPosition = _isOpen ? _openTargetPos : _closedTargetPos;

        // Move towards target at a linear speed
        while (Vector3.Distance(transform.localPosition, targetPosition) > 0.0001f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition, 
                targetPosition, 
                animationSpeed * Time.deltaTime
            );
            yield return null;
        }

        // Force exact snap to eliminate microscopic precision offsets
        transform.localPosition = targetPosition;
        _isMoving = false;
    }
}