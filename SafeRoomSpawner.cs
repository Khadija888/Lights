using UnityEngine;

public class SafeRoomSpawner : MonoBehaviour
{
    public static SafeRoomSpawner Instance { get; private set; }

    [Header("Pre-Placed Safe Rooms")]
    [SerializeField] private GameObject[] safeRooms; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        HideAllRooms();
    }

    public FuseBox ActivateFurthestRoom(Transform playerTransform, BlackoutManager manager)
    {
        if (safeRooms == null || safeRooms.Length == 0 || playerTransform == null)
        {
            Debug.LogWarning("SafeRoomSpawner: Missing safe rooms array or player reference!");
            return null;
        }

        GameObject furthestRoom = null;
        float maxDistance = -1f;

        foreach (GameObject room in safeRooms)
        {
            if (room == null) continue;

            float distanceToPlayer = Vector3.Distance(playerTransform.position, room.transform.position);
            if (distanceToPlayer > maxDistance)
            {
                maxDistance = distanceToPlayer;
                furthestRoom = room;
            }
        }

        HideAllRooms();

        if (furthestRoom != null)
        {
            furthestRoom.SetActive(true);
            
            FuseBox fuseBox = furthestRoom.GetComponentInChildren<FuseBox>(true);
            if (fuseBox != null)
            {
                fuseBox.gameObject.SetActive(true);
                fuseBox.ResetFuseBox();
                
                // LINK THE MANAGER DIRECTLY TO THIS FUSE BOX
                fuseBox.SetManager(manager);

                Debug.Log($"Activated furthest safe room: {furthestRoom.name} (Distance: {maxDistance:F1}m)");
                return fuseBox;
            }
        }

        return null;
    }

    public void HideAllRooms()
    {
        if (safeRooms == null) return;

        foreach (GameObject room in safeRooms)
        {
            if (room != null)
            {
                room.SetActive(false);
            }
        }
    }
}