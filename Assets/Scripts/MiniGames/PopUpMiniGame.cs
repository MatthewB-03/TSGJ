using UnityEngine;

/// <summary>
/// Abstract pop up minigame that can be shown or hidden
/// </summary>
public abstract class PopUpMiniGame : MonoBehaviour
{
    bool initialised;

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public virtual void ShowPopUp()
    {
        gameObject.SetActive(true);

        if (!initialised)
        {
            Initialise();
            initialised = true;
        }
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public virtual void HidePopUp()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public virtual void Initialise()
    {
    }
}
