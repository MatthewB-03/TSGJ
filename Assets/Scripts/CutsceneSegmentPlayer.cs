using System.Collections;
using UnityEngine;

/// <summary>
/// Script that plays active cutscene segments in sequence
/// </summary>
public class CutsceneSegmentPlayer : MonoBehaviour
{
    [SerializeField] CutsceneSegment[] segments;
    [SerializeField] Material backdropImage;
    [SerializeField] AudioSource audioSource;
    GameObject currentAnimation;
    
    // Start is called before the first frame update
    void Start()
    {
        CutsceneSegment.Reset();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Plays the cutscene
    /// </summary>
    public void Play()
    {
        StartCoroutine(PlayAllSegments());  
    }

    // Plays a specific segment
    void PlaySegment(CutsceneSegment segment)
    {
        if (segment.Backdrop != null)
            backdropImage.mainTexture = segment.Backdrop;
        if (segment.Sound != null)
        {
            audioSource.clip = segment.Sound;
            audioSource.Play();
        }
        if (segment.AnimationPrefab != null)
            currentAnimation = Instantiate(segment.AnimationPrefab, transform.position, transform.rotation);
    }

    // Plays each active segment in sequence
    IEnumerator PlayAllSegments()
    {
        foreach (CutsceneSegment segment in segments)
        {
            if (segment != null)
            {
                if (segment.Active)
                {
                    PlaySegment(segment);
                    yield return new WaitForSeconds(segment.Length);
                    DestroyImmediate(currentAnimation);
                }
            }
        }
    }
}
