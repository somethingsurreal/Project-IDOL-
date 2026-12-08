using System;
using UnityEngine;

public class RhythmInput : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private SongManager songManager;

    [Header("Player Settings")]
    [SerializeField] private float perfectTimingWindow;
    [SerializeField] private float goodTimingWindow;
    [SerializeField] private float badTimingWindow;

    private BeatMapSO currentBeatMap;
    private Note currentNote;

    public Action<NoteTiming> OnNoteTimingHit;
    public Action<Note> OnNoteHit;

    private void Start()
    {
        currentBeatMap = songManager.GetBeatMapSO();
        
        inputManager.OnHitNotePressed += OnHitNotePressed;
    }
    private void Update()
    {
        currentNote = songManager.GetCurrentNote();

    }

    private void OnHitNotePressed()
    {
        float clickedTime = songManager.GetSongPositionInBeats();
        Debug.Log("Current Beat:" + clickedTime);

        if (clickedTime <= (currentNote.beatPostion + perfectTimingWindow) && clickedTime >= (currentNote.beatPostion - perfectTimingWindow)) 
        {
            OnNoteTimingHit?.Invoke(NoteTiming.Perfect);
            OnNoteHit?.Invoke(currentNote);

            Debug.Log("Perfect");
            currentNote.BeatHit();

            return;
        }
        if (clickedTime <= (currentNote.beatPostion + goodTimingWindow) && clickedTime >= (currentNote.beatPostion - goodTimingWindow))
        {
            OnNoteTimingHit?.Invoke(NoteTiming.Good);
            OnNoteHit?.Invoke(currentNote);

            Debug.Log("Good");
            currentNote.BeatHit();

            return;
        }
        if (clickedTime <= (currentNote.beatPostion + badTimingWindow) && clickedTime >= (currentNote.beatPostion - badTimingWindow))
        {
            OnNoteTimingHit?.Invoke(NoteTiming.Bad);
            OnNoteHit?.Invoke(currentNote);

            Debug.Log("Bad");
            currentNote.BeatHit();

            return;
        }
        else { Debug.Log("Miss!"); }

    }

}

public enum NoteTiming
{
    Perfect,
    Good,
    Bad,
    Miss
}
