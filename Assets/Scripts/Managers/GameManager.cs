using UnityEngine;

public class GameManager : MonoBehaviour
{
    private IGameState currentGameState;

    private void Update()
    {
        currentGameState.OnGameStateCurrent();
    }

    public void ChangeGameState(IGameState newState)
    {
        currentGameState.OnGameStateExit();

        currentGameState = newState;

        currentGameState.OnGameStateEnter();
    }

}


