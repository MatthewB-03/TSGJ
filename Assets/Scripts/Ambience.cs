using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// Ambient audio source that starts at a random clip 
/// position, and fades out over time
/// </summary>
public class Ambience : MonoBehaviour
{
    AudioSource source;
    [HideInInspector] public float volume;

    static float globalVolumeMultiplier;
    static float time;
    static bool timeUpdated;
    static bool timeInitialised;
    [SerializeField] bool randomStart = true;
    [SerializeField] bool playOnAwake;

    // Awake is called when the script instance is loaded
    void Awake()
    {
        // Initialise
        source = GetComponent<AudioSource>();
        volume = source.volume;
        source.volume = volume * globalVolumeMultiplier;

        if (!timeInitialised)
        {
            time = 15;
            timeInitialised = true;
        }

        // Random start time
        if (randomStart)
            source.time = Random.Range(0, source.clip.length);
    }

    // Called when the script becomes active and enabled
    void OnEnable()
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (playOnAwake)
            StartCoroutine(Play());
    }

    // Plays the sound after a frame has passed
    IEnumerator Play()
    {
        yield return new WaitForEndOfFrame();
        source.volume = volume * globalVolumeMultiplier;
        source.Play();
    }

    // Update is called once per frame
    void Update()
    {
        // Update time & global volume
        if (!timeUpdated)
        {
            time -= Time.deltaTime;
            globalVolumeMultiplier = Mathf.Clamp((time + 2) / 15, 0, 1);
            timeUpdated = true;
        }

        // Update local volume
        source.volume = volume * globalVolumeMultiplier;

        if (globalVolumeMultiplier == 0)
            source.enabled = false;
        else
            source.enabled = true;
    }

    // LateUpdate is called once per frame, after update
    private void LateUpdate()
    {
        timeUpdated = false;
    }
}
