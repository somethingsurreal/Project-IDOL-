using UnityEngine;

[CreateAssetMenu(fileName = "BeatmapSO", menuName = "Scriptable Objects/BeatmapSO")]
public class BeatMapSO : ScriptableObject
{
    public RhythmSongSO rhythmSong;
    public Note[] notes;
}
