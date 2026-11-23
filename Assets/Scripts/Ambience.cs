using UnityEngine;

/// <summary>
/// Ambient audio source that starts at a random clip 
/// position, and fades out over time
/// </summary>
public class Ambience : MonoBehaviour
{
    AudioSource source;
    float volume;

    static float globalVolumeMultiplier;
    static float time;
    static bool timeUpdated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialise
        source = GetComponent<AudioSource>();
        volume = source.volume;
        time = 15;

        // Random start time
        source.time = Random.Range(0, source.clip.length);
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
    }

    // LateUpdate is called once per frame, after update
    private void LateUpdate()
    {
        timeUpdated = false;
    }
}
