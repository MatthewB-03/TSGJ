using UnityEngine;

/// <summary>
/// Abstract pop up minigame that has a single completion condition
/// </summary>
public abstract class PopUpMiniGameCompletionCondition : PopUpMiniGame
{
    [SerializeField] CutsceneSegment[] segmentsActivatedOnCompletion;

    /// <summary>
    /// Update is called once per frame
    /// </summary>
    protected virtual void Update()
    {
        if (Completed())
            OnMinigameCompleted();
    }

    /// <summary>
    /// Called when the completion condition is met
    /// </summary>
    protected virtual void OnMinigameCompleted()
    {
        for (int i = 0; i < segmentsActivatedOnCompletion.Length; i++)
        {
            segmentsActivatedOnCompletion[i].Active = true;
        }
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <returns> True if minigame is completed</returns>
    protected abstract bool Completed();
}
