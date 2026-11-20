using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Script that plays active cutscene segments in sequence
/// </summary>
public class CutsceneSegmentPlayer : MonoBehaviour
{
    [Header("Main cutscene")]
    [SerializeField] CutsceneSegment[] segments;
    [SerializeField] CutsceneSegment[] requiredSegments;

    [Header("Fail cutscene")]
    [SerializeField] CutsceneSegment[] failSegments;

    CutsceneSegment[] playSegments;

    [Header("Cutscene")]
    [SerializeField] Material backdropImage;
    [SerializeField] AudioSource audioSource;
    [SerializeField] TextMeshPro textMeshPro;
    [SerializeField] float textDelay = 0.015f;
    [SerializeField] float punctuationDelay = 0.1f;
    [SerializeField] float segmentDelay = 1;
    GameObject currentAnimation;
    Coroutine currentTextCoroutine = null;

    [Header("After")]
    [SerializeField] LoadSceneEvent loadMainMenu;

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
        CutsceneSegment.PrimeOverwrites();
        gameObject.SetActive(true);

        bool fail = true;
        foreach (CutsceneSegment segment in requiredSegments)
            if (segment.Active)
                fail = false;

        if (fail)
            playSegments = failSegments;
        else
            playSegments = segments;

        StartCoroutine(PlaySegments());  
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
    IEnumerator PlaySegments()
    {
        foreach (CutsceneSegment segment in playSegments)
        {
            if (segment != null)
            {
                if (segment.Active)
                {
                    PlaySegment(segment);
                    yield return new WaitForSeconds(segment.Length + segmentDelay);
                    if (currentTextCoroutine != null)
                        StopCoroutine(currentTextCoroutine);
                    if (currentAnimation != null)
                        DestroyImmediate(currentAnimation);
                }
            }
        }

        OnCutsceneEnd();
    }

    // Adds text to the TMPro one character at a time
    IEnumerator DrawText(string text)
    {
        string tmpText = "";
        textMeshPro.text = "";

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] != '$')
                tmpText += text[i];
            textMeshPro.text = tmpText;
            if (text[i] == '.' || text[i] == ',' || text[i] == ';' || text[i] == '-' || text[i] == '?' || text[i] == '!' || text[i] == ':' || text[i] == '$')
                yield return new WaitForSeconds(punctuationDelay);
            else
                yield return new WaitForSeconds(textDelay);
        }
    }

    // Called when the cutscene is over
    void OnCutsceneEnd()
    {
        loadMainMenu.LoadScene();
    }
}
