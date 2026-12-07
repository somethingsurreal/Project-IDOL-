using UnityEngine;

public interface IGameState
{
    public void OnGameStateEnter();
    public void OnGameStateCurrent();
    public void OnGameStateExit();
}
