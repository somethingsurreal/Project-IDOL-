using UnityEngine;

[System.Serializable]
public class Note
{
    public float beatPostion;

    private bool isHit;
    public bool IsBeatHit()
    {
        return isHit;
    }
    public void BeatHit()
    {
        isHit = true;
    }

}


