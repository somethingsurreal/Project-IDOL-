using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private SongManager songManager;
    [SerializeField] private GameObject notePrefab;
    [Header("Settings")]
    [SerializeField] private float beatsShownInAdvance;
    
    private BeatMapSO mBeatMapSO;
    private int nextNoteIndex;

    private void Start()
    {
        nextNoteIndex = 0;
        mBeatMapSO = songManager.GetBeatMapSO();
    }

    private void Update()
    {
        SpawnNote();
    }

    private void SpawnNote()
    {
        float spawningWindow = songManager.GetSongPositionInBeats() + beatsShownInAdvance;

        while(nextNoteIndex < mBeatMapSO.notes.Length && mBeatMapSO.notes[nextNoteIndex].beatPostion < spawningWindow) 
        {
            Note nextNote = mBeatMapSO.notes[nextNoteIndex];
            
            Debug.Log("Spawned Note of Beat:" + nextNote.beatPostion);

            nextNoteIndex++;
        }
    }

    
}
