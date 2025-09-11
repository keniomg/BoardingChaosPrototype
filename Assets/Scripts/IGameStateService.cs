using System;

public interface IGameStateService
{
    GameState CurrentState { get; }
    event Action<GameState, GameState> OnStateChanged;

    void ChangeState(GameState newState);
    bool IsState(GameState state);
    void PauseGame();
    void ResumeGame();
    void RestartLevel();
    void CompleteLevel();
    void FailLevel();
}
