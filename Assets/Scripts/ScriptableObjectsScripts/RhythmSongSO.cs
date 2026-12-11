using UnityEngine;

[CreateAssetMenu(fileName = "RhythmSongSO", menuName = "Scriptable Objects/RhythmSongSO")]
public class RhythmSongSO : ScriptableObject
{
    public AudioClip songFile;
    public float songBPM;
}
