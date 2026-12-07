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

    public Action<NoteTiming> OnNoteHit;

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
        if (songManager.GetSongPositionInBeats() <= (currentNote.beatPostion + perfectTimingWindow) && songManager.GetSongPositionInBeats() >= (currentNote.beatPostion - perfectTimingWindow)) {
            OnNoteHit?.Invoke(NoteTiming.Perfect);
            return;
        }
        if (songManager.GetSongPositionInBeats() <= (currentNote.beatPostion + goodTimingWindow) && songManager.GetSongPositionInBeats() >= (currentNote.beatPostion - goodTimingWindow))
        {
            OnNoteHit?.Invoke(NoteTiming.Good);
            return;
        }
        if (songManager.GetSongPositionInBeats() <= (currentNote.beatPostion + badTimingWindow) && songManager.GetSongPositionInBeats() >= (currentNote.beatPostion - badTimingWindow))
        {
            OnNoteHit?.Invoke(NoteTiming.Bad);
            return;
        }
        else { Debug.Log("No Note In Range"); }

        Debug.Log("Current Beat:" + songManager.GetSongPositionInBeats());
    }

}

public enum NoteTiming
{
    Perfect,
    Good,
    Bad,
    Miss
}
