using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Popup minigame where the player must rotate tubes on a grid to connect inputs to an output destination
/// </summary>
public class PopUpMiniGameTube : PopUpMiniGameMultiCompletionCondition
{
    [Header("GridPositions")]
    [SerializeField] Image[] collumnIn;
    [SerializeField] Image[] collumn0;
    [SerializeField] Image[] collumn1;
    [SerializeField] Image[] collumn2;
    [SerializeField] Image[] collumn3;
    [SerializeField] Image[] collumnOut;

    [Header("Inputs and Outputs")]
    [SerializeField] RectTransform[] inputImages;
    int[][] inputPos;
    [SerializeField] RectTransform outputImage;
    int[] outputPos;
    Image[][] grid;

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        Random.seed *= System.DateTime.Now.Millisecond;

        // Initialise grid
        grid = new Image[][] { collumnIn, collumn0, collumn1, collumn2, collumn3, collumnOut };

        // Initialise I/Os
        List<int> positions = new List<int>() { 0, 1, 2, 3 };

        // Output pos
        outputPos = new int[] { 5, positions[Random.Range(0, 4)] };
        outputImage.transform.position = grid[outputPos[0]][outputPos[1]].transform.position;

        // Input positions
        inputPos = new int[inputImages.Length][];
        for (int i = 0; i < inputImages.Length; i++)
        {
            int position = positions[Random.Range(0, positions.Count)];
            positions.Remove(position);
            inputPos[i] = new int[] { 0, position };
            inputImages[i].transform.position = grid[inputPos[i][0]][inputPos[i][1]].transform.position;
        }
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <param name="i">Condition index</param>
    /// <returns> True if the frequency has been completed</returns>
    protected override bool Completed(int i)
    {
        return false;
    }
}