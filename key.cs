using UnityEngine;

public class DoorKey : MonoBehaviour, IInteractable
{
    [Header("Key Info")]
    [SerializeField] private string keyName = "Key";
    [SerializeField] private AudioClip pickupSFX;

    public bool HasBeenPickedUp { get; private set; } = false;

    // Prompt shown when raycasting at the key
    public string GetPromptText()
    {
        return $"[E] Pick up {keyName}";
    }

    public void Interact()
    {
        if (HasBeenPickedUp) return;

        HasBeenPickedUp = true;
        Debug.Log($"Picked up {keyName}!");

        if (pickupSFX != null)
        {
            AudioSource.PlayClipAtPoint(pickupSFX, transform.position);
        }

        // Makes the key vanish from the world instantly
        gameObject.SetActive(false);
    }
}