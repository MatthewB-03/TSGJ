using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// A cutscene segment that can be played or skipped
/// </summary>
[CreateAssetMenu(fileName = "CutsceneSegment", menuName = "ScriptableObjects/CutsceneSegment")]
public class CutsceneSegment : ScriptableObject
{
    [Header("Cutscene")]
    [SerializeField] GameObject animationPrefab;
    [SerializeField] Texture2D backdrop;
    [SerializeField] AudioClip sound;
    [SerializeField] [TextArea(2, 4)] string text;
    [SerializeField] float length;

    [Header("Requirements")]
    [SerializeField] bool activeByDefault;
    [SerializeField] CutsceneSegment[] requiredByThisSegment = new CutsceneSegment[0];
    bool overwritten;
    bool active;

    [Header("Affect Other Segments")]
    [SerializeField] CutsceneSegment[] overwrittenByThisSegment = new CutsceneSegment[0];
    [SerializeField] CutsceneSegment[] activatedByThisSegment = new CutsceneSegment[0];

    CutsceneSegment originalSegment;

    /// <summary>
    /// If true, this segment should be played
    /// </summary>
    public bool Active 
    { 
        get 
        { 
            // If required segments are not active, return false
            foreach (CutsceneSegment segment in requiredByThisSegment)
                if (!segment.Active)
                    return false;

            // Active if active at core, and not overwritten
            return active && !overwritten; 
        }
        set
        {
            // If changing active value
            if (active != value)
            {
                // If activating, activate subsequent segments
                if (value == true)
                    foreach (CutsceneSegment segment in activatedByThisSegment)
                        segment.Active = true;
            }
            active = value;
        }
    }
    public GameObject AnimationPrefab { get { return animationPrefab; } }
    public Texture2D Backdrop { get { return backdrop; } }
    public AudioClip Sound { get { return sound; } }
    public string Text { get { return text; } }
    public float Length { get { return length; } }

    /// <summary>
    /// Primes cutscene overwrites
    /// </summary>
    public static void PrimeOverwrites()
    {
        // Get all segments
        CutsceneSegment[] segments = Resources.LoadAll<CutsceneSegment>("ScriptableObjects/CutsceneSegments/");

        // Reset overwritten
        foreach (CutsceneSegment segment in segments)
            segment.overwritten = false;

        // Overwrite
        foreach (CutsceneSegment segment in segments)
            if (segment.Active)
                foreach (CutsceneSegment otherSegment in segment.overwrittenByThisSegment)
                    otherSegment.overwritten = true;
    }

    /// <summary>
    /// Resets all cutscene segments
    /// </summary>
    public static void Reset()
    {
        // Get all segments
        CutsceneSegment[] segments = Resources.LoadAll<CutsceneSegment>("ScriptableObjects/CutsceneSegments/");

        // Reset overwritten
        foreach (CutsceneSegment segment in segments)
            segment.overwritten = false;

        // Reset segmnets
        foreach (CutsceneSegment segment in segments)
        {
            // Set active via setter to increment overwritten counter
            if (segment.activeByDefault)
                segment.Active = true;

            // Set inactive directly using the variable, so zero'd counter's don't decrement
            else
                segment.active = false;
        }
    }
}
