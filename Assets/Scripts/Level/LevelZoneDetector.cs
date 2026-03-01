using UnityEngine;

/// <summary>
/// Attached to the invisible zone collider GameObjects created by LevelEventProcessor.
/// When the player enters, it calls back into the processor to raise the event.
/// Kept intentionally minimal — all logic lives in LevelEventProcessor.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class LevelZoneDetector : MonoBehaviour
{
    private string _eventId;
    private LevelEventProcessor _processor;

    public void Setup(string eventId, LevelEventProcessor processor)
    {
        _eventId   = eventId;
        _processor = processor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        _processor.RaiseEvent(_eventId);
    }
}
