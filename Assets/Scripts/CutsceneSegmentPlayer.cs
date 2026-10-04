using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Script that plays active cutscene segments in sequence
/// </summary>
public class CutsceneSegmentPlayer : MonoBehaviour
{
    [SerializeField] CutsceneSegment[] segments;
    [SerializeField] Material backdropImage;
    [SerializeField] AudioSource audioSource;
    [SerializeField] TextMeshPro textMeshPro;
    [SerializeField] float textDelay = 0.015f;
    [SerializeField] float punctuationDelay = 0.1f;
    GameObject currentAnimation;
    Coroutine currentTextCoroutine = null;
    
    // Start is called before the first frame update
    void Start()
    {
        CutsceneSegment.Reset();
        gameObject.SetActive(false);
        //Play();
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

        currentTextCoroutine = StartCoroutine(DrawText(segment.Text));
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
                    StopCoroutine(currentTextCoroutine);
                    DestroyImmediate(currentAnimation);
                }
            }
        }
    }

    // Adds text to the TMPro one character at a time
    IEnumerator DrawText(string text)
    {
        string tmpText = "";
        textMeshPro.text = "";

        for (int i = 0; i < text.Length; i++)
        {
            tmpText += text[i];
            textMeshPro.text = tmpText;
            if (text[i] == '.' || text[i] == ',')
                yield return new WaitForSeconds(punctuationDelay);
            else
                yield return new WaitForSeconds(textDelay);
        }
    }
}
