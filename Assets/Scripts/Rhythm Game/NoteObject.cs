using UnityEngine;

public class NoteObject : MonoBehaviour
{
    private Vector3 spawnPosition;
    private Vector3 playerPosition;

    private SongManager songManager;


    public void Init(Vector3 spawnPosition, Vector3 playerPosition,SongManager songManager)
    {
        this.spawnPosition = spawnPosition;
        this.playerPosition = playerPosition;
        this.songManager = songManager;
    }

    private void Update()
    {
        this.transform.position = Vector3.Lerp(spawnPosition, playerPosition, songManager.GetSongPositionInSeconds()/3f);
    }
}
