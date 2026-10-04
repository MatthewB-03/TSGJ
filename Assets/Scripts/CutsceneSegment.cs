using UnityEngine;

/// <summary>
/// A cutscene segment that can be played or skipped
/// </summary>
[CreateAssetMenu(fileName = "CutsceneSegment", menuName = "ScriptableObjects/CutsceneSegment")]
public class CutsceneSegment : ScriptableObject
{
    [SerializeField] bool activeByDefault;
    [SerializeField] GameObject animationPrefab;
    [SerializeField] Texture2D backdrop;
    [SerializeField] AudioClip sound;
    [SerializeField] [TextArea(2, 4)] string text;
    [SerializeField] float length;
    [SerializeField] CutsceneSegment[] overwrittenByThisSegment;
    int overwrittenBy = 0;
    bool active;

    /// <summary>
    /// If true, this segment should be played
    /// </summary>
    public bool Active 
    { 
        get 
        { 
            // The segment is only truly active if not overwritten
            return active && overwrittenBy == 0; 
        }
        set
        {
            // If changing active value
            if (active != value)
            {
                // If activating, overwrite segments by incrementing their counters
                if (value == true)
                    foreach (CutsceneSegment segment in overwrittenByThisSegment)
                        segment.overwrittenBy++;
                
                // If deactivating, undo segment overwrites by decrementing their counters
                else
                    foreach (CutsceneSegment segment in overwrittenByThisSegment)
                        segment.overwrittenBy--;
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
    /// Resets all cutscene segments
    /// </summary>
    public static void Reset()
    {
        // Get all segments
        CutsceneSegment[] segments = Resources.LoadAll<CutsceneSegment>("ScriptableObjects/CutsceneSegments/");

        // Reset overwritten counters
        foreach (CutsceneSegment segment in segments)
            segment.overwrittenBy = 0;

        // Reset active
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
