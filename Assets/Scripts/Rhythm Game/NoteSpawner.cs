using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private SongManager songManager;
    [SerializeField] private Transform trackParentObject;
    [Header("Settings")]
    [SerializeField] private GameObject notePrefab;
    [SerializeField] private float beatsShownInAdvance;
    [SerializeField] private float pixelsPerBeat;
    [SerializeField] private float positionOffset;

    private BeatMapSO mBeatMapSO;
    private int nextNoteIndex;
    private Dictionary<Note,GameObject> noteObjectList;

    private void Start()
    {
        nextNoteIndex = 0;
        mBeatMapSO = songManager.GetBeatMapSO();
    }

    private void Update()
    {
        SpawnNote();
    }

    private float spawnY = -350f;
    private void SpawnNote()
    {
        float spawningWindow = songManager.GetSongPositionInBeats() + beatsShownInAdvance;

        while(nextNoteIndex < mBeatMapSO.notes.Length && mBeatMapSO.notes[nextNoteIndex].beatPostion < spawningWindow) 
        {
            Note nextNote = mBeatMapSO.notes[nextNoteIndex];
            
            GameObject newNote = Instantiate(notePrefab, trackParentObject);
            RectTransform newNoteTransform = newNote.GetComponent<RectTransform>();
            newNoteTransform.anchoredPosition = new Vector2(nextNote.beatPostion * pixelsPerBeat + positionOffset, spawnY);


            nextNoteIndex++;
        }
    }

    public Dictionary<Note,GameObject> GetNoteObjectList()
    {
        return noteObjectList;
    }

}
