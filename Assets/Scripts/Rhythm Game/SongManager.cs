using JetBrains.Annotations;
using System;
using UnityEngine;

public class SongManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private BeatMapSO beatMapSO;
    [SerializeField] private float offset;


    private float songPositionSec;
    private float songPositionBeats;
    private float secondsPerBeat;
    //dsp Time is the time elapsed since the song began
    private float songDspTime;

    private int currentNoteIndex;
    private float lastBeat = 0;
    private bool isPlaying;

    public Action OnBeat;

    private void Start()
    {
        secondsPerBeat = 60f / beatMapSO.rhythmSong.songBPM;
        currentNoteIndex = 0;

        Invoke("StartSong", 0.2f);
    }

    private void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        songPositionSec = (float)(AudioSettings.dspTime - songDspTime) * audioSource.pitch - offset;

        songPositionBeats = songPositionSec / secondsPerBeat;

        float hitWindow = 0.2f;
        while (songPositionBeats > beatMapSO.notes[currentNoteIndex].beatPostion + hitWindow && currentNoteIndex < beatMapSO.notes.Length - 1)
        {
            currentNoteIndex++;

            Debug.Log(GetCurrentNote().beatPostion);
        }

        if (songPositionSec > lastBeat + secondsPerBeat)
        {
            OnBeat?.Invoke();

            lastBeat += secondsPerBeat;
        }
    }

    private void StartSong()
    {
        audioSource.clip = beatMapSO.rhythmSong.songFile;
        audioSource.Play();

        songDspTime = (float)AudioSettings.dspTime;

        isPlaying = true;
    }

    public BeatMapSO GetBeatMapSO()
    {
        return beatMapSO;
    }
    public Note GetCurrentNote()
    {
        return beatMapSO.notes[currentNoteIndex];
    }
    public float GetSongPositionInSeconds()
    {
        return songPositionSec;
    }
    public float GetSongPositionInBeats()
    {
        return songPositionBeats;
    }

}



