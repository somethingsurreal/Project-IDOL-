using UnityEngine;
using UnityEngine.UIElements;

public class NoteScroller : MonoBehaviour
{
    [SerializeField] private SongManager songManager;
    [SerializeField] private RectTransform scrollerObject;
    [SerializeField] private float pixelsMovedPerBeat;

    private void Start()
    {
        songManager.OnBeat += OnNote;
    }

    private void FixedUpdate()
    {
        scrollerObject.anchoredPosition = new Vector2(-songManager.GetSongPositionInBeats() * pixelsMovedPerBeat, 0);
    }

    private void OnNote()
    {
        Debug.Log(scrollerObject.anchoredPosition);
    }

}
