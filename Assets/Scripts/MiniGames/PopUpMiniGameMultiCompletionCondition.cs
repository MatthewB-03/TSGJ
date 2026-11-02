using UnityEngine;

/// <summary>
/// Abstract pop up minigame that has multiple completion conditions
/// </summary>
public abstract class PopUpMiniGameMultiCompletionCondition : PopUpMiniGame
{
    [SerializeField] CutsceneSegment[] segmentsActivatedOnCompletion;

    /// <summary>
    /// Update is called once per frame
    /// </summary>
    protected virtual void Update()
    {
        for (int i = 0; i < segmentsActivatedOnCompletion.Length; i++)
            if (Completed(i))
                OnConditionMet(i);
    }

    /// <summary>
    /// Called when the completion condition is met
    /// </summary>
    /// <param name="i">Condition index</param>
    protected void OnConditionMet(int i)
    {
        segmentsActivatedOnCompletion[i].Active = true;
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <param name="i">Condition index</param>
    /// <returns> True if minigame is completed</returns>
    protected abstract bool Completed(int i);
}
