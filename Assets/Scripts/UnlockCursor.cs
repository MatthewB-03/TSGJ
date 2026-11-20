using UnityEngine;

/// <summary>
/// Unlocks the mouse cursor on Start()
/// </summary>
public class UnlockCursor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}
