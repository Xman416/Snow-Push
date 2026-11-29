using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Canvas winCanvas;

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

        if (winCanvas != null)
        {
            winCanvas.gameObject.SetActive(newState == GameState.Victory);
        }
        else if (newState == GameState.Victory)
        {
            Debug.LogWarning("LevelManager could not find a Canvas named 'Canvas' to show on victory.", this);
        }

        OnGameStateChanged?.Invoke(newState);

    }

    public static LevelManager Instance;

    private void Awake()
    {
        Instance = this;

        if (winCanvas == null)
        {
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (canvas.gameObject.name == "Canvas")
                {
                    winCanvas = canvas;
                    break;
                }
            }
        }

        if (winCanvas != null)
        {
            winCanvas.gameObject.SetActive(false);
        }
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