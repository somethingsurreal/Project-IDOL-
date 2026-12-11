using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using UnityEngine;

public class NoteDestroyer : MonoBehaviour
{
    [SerializeField] private RhythmInput rhythmInput;
    [SerializeField] private NoteSpawner noteSpawner;

    private BeatMapSO mBeatMapSO;
 
    private void Start()
    {
        rhythmInput.OnNoteHit += FindNoteObject;
    }
    private void Update()
    {
    }

    private void FindNoteObject(Note note)
    {
        if (noteSpawner.GetNoteObjectList().ContainsKey(note)) {
            GameObject noteToDestroy = noteSpawner.GetNoteObjectList()[note];

            DestroyNote(noteToDestroy);
        }

       
    }

    private void DestroyNote(GameObject note)
    {
        Destroy(note);
    }   
    
}
