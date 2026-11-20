using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Animates a TMPro by adding one character at a time
/// </summary>
public class TextAnimator : MonoBehaviour
{

    [SerializeField] string text;
    [SerializeField] float characterDelay = 0.01f;
    [SerializeField] TextMeshProUGUI textMeshPro;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        StartCoroutine(DrawText());
    }

    // Draws text one character at a time
    IEnumerator DrawText()
    {
        textMeshPro.text = "";
        for (int i = 0; i < text.Length; i++)
        {
            yield return new WaitForSeconds(characterDelay);
            textMeshPro.text += text[i];
        }
    }
}
