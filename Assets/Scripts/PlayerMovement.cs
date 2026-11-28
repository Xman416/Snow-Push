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
  private Vector3Int currentCell;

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

  private void Update() {
    // Only process on move at a time.
    if (!isMoving) {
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
    Vector3 startPosition = transform.position;
    Vector3Int destinationCell = currentCell + direction;
    Vector3 endPosition = grid.GetCellCenterWorld(destinationCell);

    if (IsBlocked(endPosition)) {
      yield break;
    }

    // Record that we're moving so we don't accept more input.
    isMoving = true;

    // Smoothly move in the desired direction taking the required time.
    float elapsedTime = 0;
    while (elapsedTime < moveDuration) {
      elapsedTime += Time.deltaTime;
      float percent = elapsedTime / moveDuration;
      transform.position = Vector3.Lerp(startPosition, endPosition, percent);
      yield return null;
    }

    // Make sure we end up exactly where we want.
    transform.position = endPosition;
    currentCell = destinationCell;

    // We're no longer moving so we can accept another move input.
    isMoving = false;
  }

  private bool IsBlocked(Vector3 position) {
    Collider2D[] colliders = Physics2D.OverlapPointAll(position);
    foreach (Collider2D hit in colliders) {
      if (hit.transform != transform && !hit.transform.IsChildOf(transform)) {
        return true;
      }
    }

    return false;
  }
}