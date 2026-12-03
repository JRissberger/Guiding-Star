using UnityEngine;

/// <summary>
/// Event script to spawn a soft sound during Memory 1, Room 2,
/// and also open the door leading out of the room.
/// </summary>
public class SpawnSoftSound : MonoBehaviour
{
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;
    [SerializeField] private float soundRange = 10.0f;
    [SerializeField] private float soundDuration = 1.5f;

    [SerializeField] DoorInteractable room2Door;
    public void Fire() {
        FindAnyObjectByType<SoundManager>().SpawnSound(spawnPosition, SoundType.Soft, soundRange, soundDuration, false);
        room2Door.Interact();
    }
}
