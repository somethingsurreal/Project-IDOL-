using UnityEngine;

[System.Serializable]
public class Note
{
    public float beatPostion;

    public bool isHit;
    public bool IsBeatHit()
    {
        return isHit;
    }
    public void BeatHit()
    {
        isHit = true;
    }

}


