using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerMovement : MonoBehaviour {
  // Allows you to hold down a key for movement.
  [SerializeField] private bool isRepeatedMovement = false;
  // Time in seconds to move between one grid position and the next.
  [SerializeField] private float moveDuration = 0.1f;
  [SerializeField] private Grid grid;

  private bool isMoving = false;
  private bool victoryTriggered;
  private Vector3Int currentCell;

  public float MoveDuration => moveDuration;

  private void Awake() {
    if (grid == null) {
      grid = FindAnyObjectByType<Grid>();
    }

    if (grid == null) {
      Debug.LogError("PlayerMovement requires a Grid in the scene.", this);
      enabled = false;
      return;
    }

    currentCell = grid.WorldToCell(transform.position);
    transform.position = grid.GetCellCenterWorld(currentCell);
  }

  private IEnumerator Start() {
    yield return null;
    CheckForVictory();
  }

  private void Update() {
    // Only process on move at a time.
    if (!isMoving &&
        (LevelManager.Instance == null || LevelManager.Instance.state != GameState.Victory)) {
      Keyboard keyboard = Keyboard.current;
      if (keyboard == null) {
        return;
      }

      // Accomodate two different types of moving.
      System.Func<KeyControl, bool> inputFunction;
      if (isRepeatedMovement) {
        // GetKey repeatedly fires.
        inputFunction = key => key.isPressed;
      } else {
        // GetKeyDown fires once per keypress
        inputFunction = key => key.wasPressedThisFrame;
      }

      // If the input function is active, move in the appropriate direction.
      if (inputFunction(keyboard.upArrowKey) || inputFunction(keyboard.wKey)) {
        StartCoroutine(Move(Vector3Int.up));
      } else if (inputFunction(keyboard.downArrowKey) || inputFunction(keyboard.sKey)) {
        StartCoroutine(Move(Vector3Int.down));
      } else if (inputFunction(keyboard.leftArrowKey) || inputFunction(keyboard.aKey)) {
        StartCoroutine(Move(Vector3Int.left));
      } else if (inputFunction(keyboard.rightArrowKey) || inputFunction(keyboard.dKey)) {
        StartCoroutine(Move(Vector3Int.right));
      }
    }
  }

  // Smooth movement between grid positions.
  private IEnumerator Move(Vector3Int direction) {
    Vector3Int destinationCell = currentCell + direction;
    PresentsLogic pushedPresent = FindPresentAtCell(destinationCell);
    Vector3Int presentDestinationCell = destinationCell + direction;

    if (pushedPresent == null) {
      if (IsCellBlocked(destinationCell)) {
        yield break;
      }
    } else if (pushedPresent.IsMoving ||
               !pushedPresent.pushable() ||
               FindPresentAtCell(presentDestinationCell) != null ||
               IsCellBlocked(presentDestinationCell)) {
      yield break;
    }

    Vector3 startPosition = transform.position;
    Vector3 endPosition = grid.GetCellCenterWorld(destinationCell);

    isMoving = true;
    if (pushedPresent != null) {
      pushedPresent.isPushed(DirectionToCharacter(direction));
    }

    float elapsedTime = 0;
    while (elapsedTime < moveDuration) {
      elapsedTime += Time.deltaTime;
      float percent = elapsedTime / moveDuration;
      transform.position = Vector3.Lerp(startPosition, endPosition, percent);
      yield return null;
    }

    transform.position = endPosition;
    currentCell = destinationCell;
    if (pushedPresent != null) {
      while (pushedPresent.IsMoving) {
        yield return null;
      }
    }

    isMoving = false;
    CheckForVictory();
  }

  private static char DirectionToCharacter(Vector3Int direction) {
    if (direction == Vector3Int.up) {
      return 'u';
    }
    if (direction == Vector3Int.down) {
      return 'd';
    }
    if (direction == Vector3Int.left) {
      return 'l';
    }
    if (direction == Vector3Int.right) {
      return 'r';
    }

    throw new System.ArgumentOutOfRangeException(nameof(direction), direction, "Expected a cardinal direction.");
  }

  private PresentsLogic FindPresentAtCell(Vector3Int cell) {
    PresentsLogic[] presents = FindObjectsByType<PresentsLogic>();
    foreach (PresentsLogic present in presents) {
      if (grid.WorldToCell(present.transform.position) == cell) {
        return present;
      }
    }

    return null;
  }

  private bool IsCellBlocked(Vector3Int cell) {
    Vector3 position = grid.GetCellCenterWorld(cell);
    Vector3 cellWidth = grid.transform.TransformVector(new Vector3(grid.cellSize.x, 0f, 0f));
    Vector3 cellHeight = grid.transform.TransformVector(new Vector3(0f, grid.cellSize.y, 0f));
    Vector2 checkSize = new Vector2(cellWidth.magnitude, cellHeight.magnitude) * 0.9f;
    Collider2D[] colliders = Physics2D.OverlapBoxAll(
      position,
      checkSize,
      grid.transform.eulerAngles.z);
    foreach (Collider2D hit in colliders) {
      if (hit.transform == transform || hit.transform.IsChildOf(transform) ||
          hit.GetComponentInParent<PresentsLogic>() != null ||
          hit.GetComponentInParent<FlagLogic>() != null) {
        continue;
      }

      return true;
    }

    return false;
  }

  private void CheckForVictory() {
    PresentsLogic[] presents = FindObjectsByType<PresentsLogic>();
    if (presents.Length == 0) {
      return;
    }

    foreach (PresentsLogic present in presents) {
      if (!present.IsOnMatchingFlag(grid)) {
        victoryTriggered = false;
        return;
      }
    }

    if (victoryTriggered) {
      return;
    }

    victoryTriggered = true;
    if (LevelManager.Instance != null) {
      LevelManager.Instance.UpdateLevelState(GameState.Victory);
    } else {
      Debug.LogWarning("All presents are on matching flags, but this scene has no LevelManager.", this);
    }
  }
}