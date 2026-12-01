using UnityEngine;
using UnityEngine.UI;

public class FuseBox : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private float holdDuration = 3.0f;
    [SerializeField] private float interactRange = 3.0f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("UI References")]
    [SerializeField] private Image progressBar;
    [SerializeField] private GameObject promptUI;

    private Camera _mainCam;
    private float _currentHoldTime = 0f;
    private bool _isFixed = false;
    private BlackoutManager _assignedManager; // Stores reference to the active BlackoutManager

    private void Start()
    {
        _mainCam = Camera.main;

        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(false);
            progressBar.fillAmount = 0f;
        }

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (_isFixed) return;

        CheckRaycast();
    }

    private void CheckRaycast()
    {
        if (_mainCam == null) return;

        Ray ray = _mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableLayer))
        {
            if (hit.transform == transform)
            {
                if (promptUI != null && !_isFixed)
                {
                    promptUI.SetActive(true);
                }

                if (Input.GetKey(interactKey))
                {
                    if (progressBar != null && !progressBar.gameObject.activeSelf)
                    {
                        progressBar.gameObject.SetActive(true);
                    }

                    _currentHoldTime += Time.deltaTime;

                    if (progressBar != null)
                    {
                        progressBar.fillAmount = Mathf.Clamp01(_currentHoldTime / holdDuration);
                    }

                    if (_currentHoldTime >= holdDuration)
                    {
                        CompleteRepair();
                    }
                }
                else if (Input.GetKeyUp(interactKey))
                {
                    ResetHoldProgress();
                }

                return;
            }
        }

        ResetHoldProgress();
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    private void ResetHoldProgress()
    {
        _currentHoldTime = 0f;

        if (progressBar != null)
        {
            progressBar.fillAmount = 0f;
            progressBar.gameObject.SetActive(false);
        }
    }

    private void CompleteRepair()
    {
        _isFixed = true;

        if (progressBar != null)
        {
            progressBar.fillAmount = 1f;
            progressBar.gameObject.SetActive(false);
        }

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        Debug.Log("Fuse Box Repaired! Notifying assigned BlackoutManager.");

        // Tell the assigned manager directly to restore power
        if (_assignedManager != null)
        {
            _assignedManager.OnFuseBoxRepairedExternally();
        }
        else
        {
            Debug.LogWarning("FuseBox: No BlackoutManager assigned to this fuse box!");
        }
    }

    // Called by SafeRoomSpawner when the room is activated during a blackout
    public void SetManager(BlackoutManager manager)
    {
        _assignedManager = manager;
    }

    public void ResetFuseBox()
    {
        _isFixed = false;
        ResetHoldProgress();
    }

    public bool IsFixed() => _isFixed;
}