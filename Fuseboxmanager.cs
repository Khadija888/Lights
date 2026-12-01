using System.Collections;
using UnityEngine;

public class BlackoutManager : MonoBehaviour
{
    [Header("Timer & Test Settings")]
    [SerializeField] private float minInterval = 60f;  
    [SerializeField] private float maxInterval = 180f; 

    [Header("Environment Light Settings")]
    [SerializeField] private Color normalAmbientColor = new Color(0.2f, 0.2f, 0.2f, 1f);
    [SerializeField] private Color flashAmbientColor = Color.white;
    [SerializeField] private Color pitchBlackColor = Color.black;

    [SerializeField] private int flickerCount = 6;
    [SerializeField] private float flickerSpeed = 0.08f;

    [Header("Main Directional Light (Optional)")]
    [SerializeField] private Light mainSunLight;

    [Header("Game System References")]
    [SerializeField] private GameObject arissaObject;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float spawnDistanceBehind = 2.5f;

    private bool _isBlackoutActive = false;

    private void Start()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = normalAmbientColor;

        StartCoroutine(BlackoutRoutine());
    }

    private void Update()
    {
        // Press 'T' in the Game view to force trigger a blackout test anytime
        if (Input.GetKeyDown(KeyCode.T) && !_isBlackoutActive)
        {
            Debug.Log("T key pressed! Forcing blackout sequence...");
            StopAllCoroutines();
            StartCoroutine(TriggerBlackoutSequence());
        }
    }

    private IEnumerator BlackoutRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);

            if (!_isBlackoutActive)
            {
                yield return StartCoroutine(TriggerBlackoutSequence());
            }
        }
    }

    private IEnumerator TriggerBlackoutSequence()
    {
        _isBlackoutActive = true;
        Debug.Log("Blackout sequence started: Lights cutting out...");

        // 1. Rapid Light Flicker Effect
        for (int i = 0; i < flickerCount; i++)
        {
            SetEnvironmentBrightness(flashAmbientColor, true);
            yield return new WaitForSeconds(flickerSpeed);

            SetEnvironmentBrightness(pitchBlackColor, false);
            yield return new WaitForSeconds(flickerSpeed);
        }

        // 2. Lock in Pitch Black
        SetEnvironmentBrightness(pitchBlackColor, false);

        // 3. Spawn Arissa behind player and notify her
        SpawnArissaBehindPlayer();

        if (arissaObject != null)
        {
            ArissaController arissa = arissaObject.GetComponent<ArissaController>();
            if (arissa != null)
            {
                arissa.OnBlackoutStart();
            }
        }

        // 4. Activate the furthest safe room/fuse box in the dark and pass manager reference
        FuseBox activeFuseBox = null;
        if (SafeRoomSpawner.Instance != null && playerTransform != null)
        {
            activeFuseBox = SafeRoomSpawner.Instance.ActivateFurthestRoom(playerTransform, this);
        }

        // 5. The coroutine will now pause here safely. 
        // When the player repairs the fuse box, FuseBox.cs will call OnFuseBoxRepairedExternally() directly.
        if (activeFuseBox == null)
        {
            Debug.LogWarning("BlackoutManager: No active fuse box found! Waiting 10s fallback.");
            yield return new WaitForSeconds(10f); 
            RestorePower();
        }
        
        // Yield indefinitely until power is restored externally by the fuse box repair
        yield break;
    }

    public void OnFuseBoxRepairedExternally()
    {
        Debug.Log(">>> FUSE BOX REPAIRED EXTERNALLY! Triggering power restoration...");
        StopAllCoroutines();
        RestorePower();
    }

    private void SetEnvironmentBrightness(Color color, bool sunState)
    {
        RenderSettings.ambientLight = color;

        if (mainSunLight != null)
        {
            mainSunLight.enabled = sunState;
        }
    }

    private void SpawnArissaBehindPlayer()
    {
        if (arissaObject == null || playerTransform == null) return;

        Vector3 spawnPos = playerTransform.position - (playerTransform.forward * spawnDistanceBehind);

        arissaObject.SetActive(true);

        var agent = arissaObject.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.Warp(spawnPos);
        }
        else
        {
            arissaObject.transform.position = spawnPos;
        }

        arissaObject.transform.rotation = Quaternion.LookRotation(playerTransform.position - spawnPos);
        Debug.Log("Arissa spawned behind player at: " + spawnPos);
    }

    private void RestorePower()
    {
        Debug.Log(">>> RESTORE POWER EXECUTING: Turning lights back on...");

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = normalAmbientColor;

        if (mainSunLight != null)
        {
            mainSunLight.enabled = true;
        }

        _isBlackoutActive = false;

        // Hide all safe rooms again when power returns
        if (SafeRoomSpawner.Instance != null)
        {
            SafeRoomSpawner.Instance.HideAllRooms();
        }

        if (arissaObject != null)
        {
            ArissaController arissa = arissaObject.GetComponent<ArissaController>();
            if (arissa != null)
            {
                arissa.OnBlackoutEnd();
            }
        }

        StartCoroutine(BlackoutRoutine());
    }
}