using UnityEngine;

public class MenuParallaxCamera : MonoBehaviour
{
    [Header("Sensitivity Settings")]
    [Tooltip("How much the camera moves horizontally.")]
    [SerializeField] private float xAmount = 0.4f;

    [Tooltip("How much the camera moves vertically.")]
    [SerializeField] private float yAmount = 0.2f;

    [Header("Smoothing")]
    [Tooltip("How smoothly the camera transitions (higher = heavier/smoother).")]
    [SerializeField] private float smoothTime = 5f;

    private Vector3 _startPosition;

    private void Start()
    {
        _startPosition = transform.position;
    }

    private void Update()
    {
        // Get normalized mouse position relative to screen center (-1 to 1)
        float mouseX = (Input.mousePosition.x / Screen.width - 0.5f) * 2f;
        float mouseY = (Input.mousePosition.y / Screen.height - 0.5f) * 2f;

        // Calculate target position offset
        Vector3 targetPosition = _startPosition + new Vector3(mouseX * xAmount, mouseY * yAmount, 0f);

        // Smoothly move towards the target position
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothTime);
    }
}
