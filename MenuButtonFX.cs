using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Scaling FX")]
    [SerializeField] private Vector3 hoverScale = new Vector3(1.15f, 1.15f, 1.15f);
    [SerializeField] private float scaleSpeed = 15f;

    [Header("Color Highlight FX")]
    [SerializeField] private bool changeColorOnHover = true;
    [SerializeField] private Color hoverColorRGB = new Color(1f, 0.85f, 0.4f); // Tint color on hover
    [SerializeField] private Graphic targetGraphic; // Image or TMP_Text to tint

    [Header("Audio FX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    private Vector3 _originalScale;
    private Vector3 _targetScale;
    private Color _originalColor;

    private void Awake()
    {
        _originalScale = transform.localScale;
        _targetScale = _originalScale;

        // Auto-get target graphic if unassigned
        if (targetGraphic == null)
        {
            targetGraphic = GetComponent<Graphic>();
        }

        // Cache original color AND original alpha value so transparency isn't ruined!
        if (targetGraphic != null)
        {
            _originalColor = targetGraphic.color;
        }

        // Auto-get or add AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }
        }
    }

    private void Update()
    {
        // Smoothly scale over time (unscaledDeltaTime works even when paused!)
        transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.unscaledDeltaTime * scaleSpeed);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _targetScale = Vector3.Scale(_originalScale, hoverScale);

        if (changeColorOnHover && targetGraphic != null)
        {
            // Apply hover RGB while maintaining original Alpha transparency
            targetGraphic.color = new Color(hoverColorRGB.r, hoverColorRGB.g, hoverColorRGB.b, _originalColor.a);
        }

        if (audioSource != null && hoverSound != null)
        {
            audioSource.PlayOneShot(hoverSound);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _targetScale = _originalScale;

        if (changeColorOnHover && targetGraphic != null)
        {
            // Restore exact original color and alpha
            targetGraphic.color = _originalColor;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    private void OnDisable()
    {
        // Reset scale and color if panel closes while hovered
        transform.localScale = _originalScale;
        _targetScale = _originalScale;
        if (targetGraphic != null && changeColorOnHover)
        {
            targetGraphic.color = _originalColor;
        }
    }
}