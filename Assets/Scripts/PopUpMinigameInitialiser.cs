using UnityEngine;

/// <summary>
/// Initialises pop up minigames
/// </summary>
public class PopUpMinigameInitialiser : MonoBehaviour
{
    [SerializeField] PopUpMiniGame[] initialiseMiniGames;

    // Awake is called when the script instance is loaded
    void Awake()
    {
        for (int i = 0; i < initialiseMiniGames.Length; i++)
        {
            initialiseMiniGames[i].ShowPopUp();
            initialiseMiniGames[i].HidePopUp();
        }

        DestroyImmediate(gameObject);
    }
}
