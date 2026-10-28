using UnityEngine;

/// <summary>
/// Script capable of activating and deactivating a minigame
/// </summary>
public class MiniGameActivator : MonoBehaviour
{
    [SerializeField] PopUpMiniGame miniGame;

    /// <summary>
    /// Activates the minigame
    /// </summary>
    public void ActivateMiniGame()
    {
        miniGame.ShowPopUp();
    }

    /// <summary>
    /// Deactivates the minigame
    /// </summary>
    public void DeactivateMiniGame()
    {
        miniGame.HidePopUp();
    }
}
