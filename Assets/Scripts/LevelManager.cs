using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameState state;
    public static event Action<GameState> OnGameStateChanged;
   public void UpdateLevelState(GameState newState)
    {
        state = newState;

        switch (newState)
        {
            case GameState.PlayerToMove:
                break;
            case GameState.GameResolvingMove:
                break;
            case GameState.Victory:
                break;
            default: 
                throw new System.ArgumentOutOfRangeException(nameof(newState), newState, null);
        }
        OnGameStateChanged?.Invoke(newState);

    }
    public static LevelManager Instance;
    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
    private void Start()
    {
        UpdateLevelState(GameState.PlayerToMove);
    }
}

public enum GameState
{
    PlayerToMove,
    GameResolvingMove,
    Victory
}