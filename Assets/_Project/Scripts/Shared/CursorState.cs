using UnityEngine;

// The only place that locks or frees the cursor.
// It has no variables, so there is nothing to reset between plays.
public static class CursorState
{
  public static void ShowCursor()
  {
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
  }

  public static void HideCursor()
  {
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
  }
}