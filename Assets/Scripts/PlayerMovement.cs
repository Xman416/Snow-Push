using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class GridMovement : MonoBehaviour {
  // Allows you to hold down a key for movement.
  [SerializeField] private bool isRepeatedMovement = false;
  // Time in seconds to move between one grid position and the next.
  [SerializeField] private float moveDuration = 0.1f;
  // The size of the grid
  [SerializeField] private float gridSize = 1f;

  private bool isMoving = false;

  // Update is called once per frame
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
        StartCoroutine(Move(Vector2.up));
      } else if (inputFunction(keyboard.downArrowKey) || inputFunction(keyboard.sKey)) {
        StartCoroutine(Move(Vector2.down));
      } else if (inputFunction(keyboard.leftArrowKey) || inputFunction(keyboard.aKey)) {
        StartCoroutine(Move(Vector2.left));
      } else if (inputFunction(keyboard.rightArrowKey) || inputFunction(keyboard.dKey)) {
        StartCoroutine(Move(Vector2.right));
      }
    }
  }

  // Smooth movement between grid positions.
  private IEnumerator Move(Vector2 direction) {
    // Record that we're moving so we don't accept more input.
    isMoving = true;

    // Make a note of where we are and where we are going.
    Vector2 startPosition = transform.position;
    Vector2 endPosition = startPosition + (direction * gridSize);

    // Smoothly move in the desired direction taking the required time.
    float elapsedTime = 0;
    while (elapsedTime < moveDuration) {
      elapsedTime += Time.deltaTime;
      float percent = elapsedTime / moveDuration;
      transform.position = Vector2.Lerp(startPosition, endPosition, percent);
      yield return null;
    }

    // Make sure we end up exactly where we want.
    transform.position = endPosition;

    // We're no longer moving so we can accept another move input.
    isMoving = false;
  }
}