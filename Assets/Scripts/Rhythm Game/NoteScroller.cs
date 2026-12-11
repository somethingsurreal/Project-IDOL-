using UnityEngine;
using UnityEngine.UIElements;

public class NoteScroller : MonoBehaviour
{
    [SerializeField] private SongManager songManager;
    [SerializeField] private NoteSpawner noteSpawner;
    [Header("Settings")]
    [SerializeField] private RectTransform scrollerObject;
    [SerializeField] private float pixelsMovedPerBeat;

    private void Start()
    {
    }

    private void FixedUpdate()
    {
        scrollerObject.anchoredPosition = new Vector2(-songManager.GetSongPositionInBeats() * pixelsMovedPerBeat, 0);
    }

}
