using UnityEngine;

/// <summary>
/// After 20 seconds, ends the gameplay, 
/// and plays the end cutscene
/// </summary>
public class TwentySecondCountdown : MonoBehaviour
{
    float time;

    // Update is called once per frame
    void Update()
    {
        // 20 second timer
        time += Time.deltaTime;

        if (time >= 20)
            End();
    }

    // Called when the timer reaches 20s
    void End()
    {
        // Destroy pop up minigames
        PopUpMiniGame[] miniGames = FindObjectsByType<PopUpMiniGame>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (PopUpMiniGame miniGame in miniGames)
            DestroyImmediate(miniGame.gameObject);

        // Destroy player controls
        DestroyImmediate(FindAnyObjectByType<PlayerControls>());

        // Play cutscene
        FindAnyObjectByType<CutsceneSegmentPlayer>(FindObjectsInactive.Include).Play();

        // Hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Destroy this object
        DestroyImmediate(gameObject);
    }
}
