using UnityEngine;

/// <summary>
/// Abstract pop up minigame that can be shown or hidden
/// </summary>
public abstract class PopUpMiniGame : MonoBehaviour
{
    [SerializeField] GameObject popUpUI;
    bool initialised;

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public void ShowPopUp()
    {
        popUpUI.SetActive(true);

        if (!initialised)
        {
            Initialise();
            initialised = true;
        }
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public void HidePopUp()
    {
        popUpUI.SetActive(false);
    }

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public virtual void Initialise()
    {
    }
}
