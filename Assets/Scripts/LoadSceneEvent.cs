using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// An event which loads a new scene when called
/// </summary>
public class LoadSceneEvent : MonoBehaviour
{
    [SerializeField] int sceneIndex;
    [SerializeField] Animator fadeOutAnimator;
    [SerializeField] float maxDelay;
    [SerializeField] float minDelay;

    /// <summary>
    /// Loads the scene when called
    /// </summary>
    public void LoadScene()
    {
        fadeOutAnimator.SetTrigger("FadeOut");
        Cursor.lockState = CursorLockMode.Locked;

        StartCoroutine(LoadSceneAfterDelay());
    }

    // Waits a random delay, then loads the scene
    IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        SceneManager.LoadScene(sceneIndex);
    }
}
