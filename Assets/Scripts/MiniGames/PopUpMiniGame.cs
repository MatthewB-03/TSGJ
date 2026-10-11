using UnityEngine;

/// <summary>
/// Abstract pop up minigame that can be shown or hidden
/// </summary>
public abstract class PopUpMiniGame : MonoBehaviour
{
    [SerializeField] GameObject popUpUI;

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public virtual void ShowPopUp()
    {
        popUpUI.SetActive(false);
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public virtual void HidePopUp()
    {
        popUpUI.SetActive(true);
    }
}
