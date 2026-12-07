using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    [SerializeField] private SongManager songManager;
    [SerializeField] private GameObject notePrefab;
    [SerializeField] private GameObject spawnPad;
    [SerializeField] private GameObject playerPad;

    private Vector3 spawnPosition;
    private Vector3 playerPosition;
    private void Start()
    {
        songManager.OnBeat += SpawnNote;

        spawnPosition = spawnPad.transform.position;
        playerPosition = playerPad.transform.position;
    }

    private void SpawnNote()
    {
        NoteObject note = Instantiate(notePrefab,spawnPosition,Quaternion.identity).GetComponent<NoteObject>();
        note.Init(spawnPosition, playerPosition, songManager);
    }
    
}
