using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class NoteObject : MonoBehaviour
{
    private Vector3 spawnPosition;
    private Vector3 playerPosition;
    
    private SongManager songManager;
    private Note note;
    private float spawnedTime;


    public void Init(Vector3 spawnPosition, Vector3 playerPosition, SongManager songManager, Note note, float spawnedTime)
    {
        this.spawnPosition = spawnPosition;
        this.playerPosition = playerPosition;
        this.songManager = songManager;
        this.note = note;
        this.spawnedTime = spawnedTime;
    }
}
