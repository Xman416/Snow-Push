using System.Collections;
using System.Collections.Generic;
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
  private readonly Stack<BoardSnapshot> undoHistory = new Stack<BoardSnapshot>();
  Animator animator;

    public float MoveDuration => moveDuration;

  private sealed class BoardSnapshot {
    public Vector3 PlayerPosition;
    public Vector3Int PlayerCell;
    public bool VictoryTriggered;
    public GameState GameState;
    public readonly List<SnowBlockState> SnowBlocks = new List<SnowBlockState>();
    public readonly List<PresentState> Presents = new List<PresentState>();
    public readonly List<HoleState> Holes = new List<HoleState>();
  }

  private sealed class SnowBlockState {
    public SnowBlock SnowBlock;
    public Vector3 Position;
    public int Density;
    public bool Active;
  }

  private sealed class PresentState {
    public PresentsLogic Present;
    public Vector3 Position;
    public bool Active;
  }

  private sealed class HoleState {
    public HoleBehaviour Hole;
    public bool Full;
    public bool Active;
  }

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
    animator = GetComponent<Animator>();
  }

  private void Update() {
    // Only process on move at a time.
    if (isMoving) {
      return;
    }

    if (LevelManager.Instance != null && LevelManager.Instance.state == GameState.Victory) {
      return;
    }

    Keyboard keyboard = Keyboard.current;
    if (keyboard == null) {
      return;
    }

    if (keyboard.zKey.wasPressedThisFrame || keyboard.backspaceKey.wasPressedThisFrame) {
      UndoMove();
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

  private BoardSnapshot CaptureBoard() {
    BoardSnapshot snapshot = new BoardSnapshot {
      PlayerPosition = transform.position,
      PlayerCell = currentCell,
      VictoryTriggered = victoryTriggered,
      GameState = LevelManager.Instance != null
        ? LevelManager.Instance.state
        : GameState.PlayerToMove
    };

    foreach (SnowBlock snowBlock in FindObjectsByType<SnowBlock>(FindObjectsInactive.Include)) {
      snapshot.SnowBlocks.Add(new SnowBlockState {
        SnowBlock = snowBlock,
        Position = snowBlock.transform.position,
        Density = snowBlock.snowDensity,
        Active = snowBlock.gameObject.activeSelf
      });
    }

    foreach (PresentsLogic present in FindObjectsByType<PresentsLogic>(FindObjectsInactive.Include)) {
      snapshot.Presents.Add(new PresentState {
        Present = present,
        Position = present.transform.position,
        Active = present.gameObject.activeSelf
      });
    }

    foreach (HoleBehaviour hole in FindObjectsByType<HoleBehaviour>(FindObjectsInactive.Include)) {
      snapshot.Holes.Add(new HoleState {
        Hole = hole,
        Full = hole.full,
        Active = hole.gameObject.activeSelf
      });
    }

    return snapshot;
  }

  private void UndoMove() {
    if (undoHistory.Count == 0) {
      return;
    }

    BoardSnapshot snapshot = undoHistory.Pop();
    foreach (HoleState holeState in snapshot.Holes) {
      if (holeState.Hole.full && !holeState.Full) {
        holeState.Hole.UndoFill();
      }

      holeState.Hole.full = holeState.Full;
      holeState.Hole.gameObject.SetActive(holeState.Active);
    }

    foreach (SnowBlockState snowBlockState in snapshot.SnowBlocks) {
      SnowBlock snowBlock = snowBlockState.SnowBlock;
      snowBlock.transform.position = snowBlockState.Position;
      snowBlock.RestoreDensity(snowBlockState.Density);
      snowBlock.gameObject.SetActive(snowBlockState.Active);
    }

    foreach (PresentState presentState in snapshot.Presents) {
      presentState.Present.transform.position = presentState.Position;
      presentState.Present.gameObject.SetActive(presentState.Active);
    }

    transform.position = snapshot.PlayerPosition;
    currentCell = snapshot.PlayerCell;
    victoryTriggered = snapshot.VictoryTriggered;

    if (LevelManager.Instance != null) {
      LevelManager.Instance.UpdateLevelState(snapshot.GameState);
    }

    CheckForVictory();
  }

  // Smooth movement between grid positions.
  private IEnumerator Move(Vector3Int direction) {
    Vector3Int destinationCell = currentCell + direction;
    AboveTile pushedTile = FindTileAtCell(destinationCell);
    Vector3Int pushedDestinationCell = destinationCell + direction;
    SnowBlock pushedSnowBlock = pushedTile as SnowBlock;
    SnowBlock mergeTarget = null;
    SnowBlock holeSnowBlock = null;
    HoleBehaviour landingHole = null;
    List<SnowBlock> pushedSnowBlocks = null;

    if (pushedTile == null) {
            animator.SetBool("u", false);
            animator.SetBool("d", false);
            animator.SetBool("r", false);
            animator.SetBool("l", false);
            if (FindHoleAtCell(destinationCell) != null || IsCellBlocked(destinationCell)) {
        yield break;
      }
    } else {
            animator.SetBool(DirectionToCharacter(direction)+"", true);
      if (!pushedTile.pushable() || IsTileMoving(pushedTile)) {
        yield break;
      }

      AboveTile tileBeyond = FindTileAtCell(pushedDestinationCell);
      HoleBehaviour holeBeyond = FindHoleAtCell(pushedDestinationCell);
      if (pushedSnowBlock != null && tileBeyond is SnowBlock targetSnowBlock) {
        if (IsTileMoving(targetSnowBlock)) {
          yield break;
        }

        if (targetSnowBlock.CanMergeWith(pushedSnowBlock)) {
          mergeTarget = targetSnowBlock;
        } else {
          pushedSnowBlocks = new List<SnowBlock> { pushedSnowBlock };
          SnowBlock nextSnowBlock = targetSnowBlock;
          Vector3Int chainCell = pushedDestinationCell;

          while (nextSnowBlock != null) {
            if (IsTileMoving(nextSnowBlock)) {
              yield break;
            }

            pushedSnowBlocks.Add(nextSnowBlock);
            chainCell += direction;

            AboveTile nextTile = FindTileAtCell(chainCell);
            if (nextTile is SnowBlock nextBlock) {
              nextSnowBlock = nextBlock;
              continue;
            }

            if (nextTile != null) {
              yield break;
            }

            landingHole = FindHoleAtCell(chainCell);
            if (landingHole != null) {
              holeSnowBlock = pushedSnowBlocks[pushedSnowBlocks.Count - 1];
              if (!landingHole.CanAcceptSnowBlock(holeSnowBlock)) {
                yield break;
              }
            }

            if (IsCellBlocked(chainCell, ignoredHole: landingHole)) {
              yield break;
            }

            break;
          }
        }
      } else {
        if (tileBeyond != null) {
          yield break;
        }

        if (holeBeyond != null) {
          if (pushedSnowBlock == null || !holeBeyond.CanAcceptSnowBlock(pushedSnowBlock)) {
            yield break;
          }

          landingHole = holeBeyond;
          holeSnowBlock = pushedSnowBlock;
        }

        if (IsCellBlocked(pushedDestinationCell, pushedTile, landingHole)) {
          yield break;
        }
      }
    }

    BoardSnapshot previousBoard = CaptureBoard();
    Vector3 startPosition = transform.position;
    Vector3 endPosition = grid.GetCellCenterWorld(destinationCell);

    isMoving = true;
    if (pushedSnowBlocks != null) {
      foreach (SnowBlock snowBlock in pushedSnowBlocks) {
        snowBlock.isPushed(DirectionToCharacter(direction));
      }
    } else if (pushedTile != null && mergeTarget == null) {
      pushedTile.isPushed(DirectionToCharacter(direction));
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
    if (pushedSnowBlocks != null) {
      bool snowBlockIsMoving;
      do {
        snowBlockIsMoving = false;
        foreach (SnowBlock snowBlock in pushedSnowBlocks) {
          if (snowBlock.IsMoving) {
            snowBlockIsMoving = true;
            break;
          }
        }

        if (snowBlockIsMoving) {
          yield return null;
        }
      } while (snowBlockIsMoving);
    } else if (pushedTile != null && mergeTarget == null) {
      while (IsTileMoving(pushedTile)) {
        yield return null;
      }
    }

    if (mergeTarget != null && !mergeTarget.MergeFrom(pushedSnowBlock)) {
      Debug.LogError("Snow block merge failed after a valid push.", mergeTarget);
    }

    if (landingHole != null && !landingHole.FillWithSnow(holeSnowBlock)) {
      Debug.LogError("Snow block could not fill a hole after a valid push.", landingHole);
    }

    isMoving = false;
    undoHistory.Push(previousBoard);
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

  private AboveTile FindTileAtCell(Vector3Int cell) {
    PresentsLogic[] presents = FindObjectsByType<PresentsLogic>();
    foreach (PresentsLogic present in presents) {
      if (grid.WorldToCell(present.transform.position) == cell) {
        return present;
      }
    }

    SnowBlock[] snowBlocks = FindObjectsByType<SnowBlock>();
    foreach (SnowBlock snowBlock in snowBlocks) {
      if (grid.WorldToCell(snowBlock.transform.position) == cell) {
        return snowBlock;
      }
    }

    return null;
  }

  private HoleBehaviour FindHoleAtCell(Vector3Int cell) {
    HoleBehaviour[] holes = FindObjectsByType<HoleBehaviour>();
    foreach (HoleBehaviour hole in holes) {
      if (grid.WorldToCell(hole.transform.position) == cell) {
        return hole;
      }
    }

    return null;
  }

  private static bool IsTileMoving(AboveTile tile) {
    if (tile is PresentsLogic present) {
      return present.IsMoving;
    }

    if (tile is SnowBlock snowBlock) {
      return snowBlock.IsMoving;
    }

    return false;
  }

  private bool IsCellBlocked(
    Vector3Int cell,
    AboveTile ignoredTile = null,
    HoleBehaviour ignoredHole = null) {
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
          hit.GetComponentInParent<FlagLogic>() != null ||
          (ignoredTile != null && hit.GetComponentInParent<AboveTile>() == ignoredTile) ||
          (ignoredHole != null && hit.GetComponentInParent<HoleBehaviour>() == ignoredHole)) {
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