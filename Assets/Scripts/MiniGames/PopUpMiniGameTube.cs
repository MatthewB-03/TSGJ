using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Popup minigame where the player must rotate tubes on a grid to connect inputs to an output destination
/// </summary>
public class PopUpMiniGameTube : PopUpMiniGameCompletionCondition
{
    [Header("Audio")]
    [SerializeField] AudioSource flipSound;
    [SerializeField] AudioSource waterSound;
    [SerializeField] Ambience waterSoundAmbience;

    [Header("MiniGameUI")]
    [SerializeField] GameObject miniGameUI;

    [Header("GridPositions")]
    [SerializeField] Image[] collumnIn;
    [SerializeField] Image[] collumn0;
    [SerializeField] Image[] collumn1;
    [SerializeField] Image[] collumn2;
    [SerializeField] Image[] collumn3;
    [SerializeField] Image[] collumnOut;
    Image[][] grid;

    [Header("Inputs and Outputs")]
    [SerializeField] RectTransform inputImageTransform;
    int[] inputPos;
    [SerializeField] RectTransform outputImageTransform;
    [SerializeField] Image outputImage;
    int[] outputPos;

    static int[] up = new int[] { 0, -1 };
    static int[] down = new int[] { 0, 1 };
    static int[] right = new int[] { 1, 0 };
    static List<int[]> allDirections = new List<int[]>() { up, down, right };

    [Header("Sprites")]
    [SerializeField] Sprite straightTube;
    [SerializeField] Sprite bendTube;
    [SerializeField] Sprite defaultSprite;
    [SerializeField] Animator outFillAnimator;
    Collider2D[] gridColliders = new Collider2D[16];
    Animator[] gridAnimators = new Animator[16];
    int[][] componentCoords = new int[16][];

    bool[][] solutionAnimParams;
    int[][] solutionCoords;
    float[] solutionAngles;
    float totalFill = 1.5f;
    float currentFill = 0;
    float targetFill = 0;

    [Header("Launch")]
    [SerializeField] Animator launchMenu;
    [SerializeField] Collider2D launchButtonCollider;
    bool launched;

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public override void ShowPopUp()
    {
        miniGameUI.SetActive(true);

        // Re-set launch animator param
        if (launched)
            launchMenu.SetBool("Clicked", true);

        // Re-set solution pipe animator params
        if (solutionAnimParams != null)
        {
            for (int i = 0; i < solutionAnimParams.Length - 1; i++)
            {
                GetGridAnimator(solutionCoords[i]).SetBool("Straight", solutionAnimParams[i][0]);
                GetGridAnimator(solutionCoords[i]).SetBool("Flip", solutionAnimParams[i][1]);
            }
        }

        base.ShowPopUp();
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public override void HidePopUp()
    {
        // Hide the minigame without pausing the tubes filling
        miniGameUI.SetActive(false);
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <returns> True if the pipe is complete</returns>
    protected override bool Completed()
    {
        return launched;
    }

    /// <summary>
    /// Called when the completion condition is met
    /// </summary>
    protected override void OnMinigameCompleted()
    {
        base.OnMinigameCompleted();
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (!Completed())
        {
            if (miniGameUI.activeInHierarchy)
            {
                if (currentFill < totalFill)
                    UpdateGridClick();

                else
                    UpdateLaunchMenu();
            }

            UpdateTubeFilling();
        }

        base.Update();
    }

    // Updates the launch menu
    void UpdateLaunchMenu()
    {
        if (!launched)
        {
            // Activate the menu
            launchMenu.gameObject.SetActive(true);

            // If the button is clicked
            if (Input.GetMouseButtonDown(0))
            {
                if (launchButtonCollider.OverlapPoint(Input.mousePosition))
                {
                    // Launch
                    launched = true;
                    launchMenu.SetBool("Clicked", true);
                }
            }
        }
    }

    // Updates clicking on grid sprites
    void UpdateGridClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            for (int i = 0; i < gridColliders.Length; i++)
            {
                if (gridColliders[i].OverlapPoint(Input.mousePosition))
                {
                    // Lock sprites which are filling/full
                    if (!(gridAnimators[i].GetFloat("Fill") > 0))
                    {
                        FlipGridSprite(componentCoords[i]);
                        flipSound.Play();
                    }
                }
            }
        }
    }

    // Updates the tube filling mechanic
    void UpdateTubeFilling()
    {
        // Find target fill
        targetFill = 0;

        // Add fill until a piece is out of place
        bool outOfPlace = false;
        for (int i = 0; i < solutionCoords.Length - 1 && !outOfPlace; i++)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(GetGridRotation(solutionCoords[i]), solutionAngles[i])) > 1f)
                outOfPlace = true;
            else
                targetFill += 1;
        }

        // If no pieces were out of place, add output fill
        if (!outOfPlace)
            targetFill += 2;

        // Lerp current fill to target fill
        float nextFill = Mathf.Lerp(currentFill, targetFill, 0.02f);

        // Adjust water sound to speed
        float speed = (nextFill - currentFill) / Time.deltaTime;
        waterSoundAmbience.volume = Mathf.Lerp(0, 0.8f, speed / 4);
        waterSound.pitch = Mathf.Lerp(0.5f, 1f, speed / 4);

        // Commit new fill
        currentFill = nextFill;

        // For each solution coordinate
        for (int i = 0; i < solutionCoords.Length - 1; i++)
        {
            // Set the animator to the remaining fill
            GetGridAnimator(solutionCoords[i]).SetFloat("Fill", currentFill - i);
        }
        outFillAnimator.SetFloat("Fill", currentFill - solutionCoords.Length + 1);
    }

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        Random.seed *= System.DateTime.Now.Millisecond;

        // Initialise grid
        grid = new Image[][] { collumnIn, collumn0, collumn1, collumn2, collumn3, collumnOut };

        // Get grid colliders for clicking
        int i = 0;
        for (int x = 1; x < 5; x++)
        {
            for (int y = 0; y < 4; y++)
            {
                componentCoords[i] = new int[] { x, y };
                gridColliders[i] = grid[x][y].GetComponent<Collider2D>();
                gridAnimators[i] = grid[x][y].GetComponent<Animator>();
                i++;
            }
        }

        // Output pos
        outputPos = new int[] { 5, Random.Range(0, 4) };
        outputImageTransform.transform.position = grid[outputPos[0]][outputPos[1]].transform.position;

        // Input position
        inputPos = new int[] { 0, Random.Range(0, 4) };
        inputImageTransform.transform.position = grid[inputPos[0]][inputPos[1]].transform.position;

        // Initialise the pipe puzzle
        InitialisePipes();
    }

    // Initialises the pipe puzzle
    void InitialisePipes()
    {
        Random.seed *= System.DateTime.Now.Millisecond;

        // Move to random detour coords before moving to the final output destination (encourages windier paths)
        int[] detour1 = new int[] { Random.Range(1, 3), Random.Range(0, 4) };
        int[] detour2 = new int[] { 3, Random.Range(0, 4) };
        int[][] path = AStarPath(inputPos, detour1);
        int[][] path2 = AStarPath(detour1, detour2, path);
        int[][] path3 = AStarPath(detour2, outputPos, path2);

        solutionCoords = new int[path.Length + path2.Length + path3.Length - 3][];
        solutionAngles = new float[solutionCoords.Length];
        solutionAnimParams = new bool[solutionCoords.Length][];

        PlotPipesOnPath(path, out int[] finalMovement, out int solutionIndex);
        PlotPipesOnPath(path2, finalMovement, solutionIndex, out finalMovement, out solutionIndex);
        PlotPipesOnPath(path3, finalMovement, solutionIndex, out finalMovement, out solutionIndex);
        

        // Pipe scrambling & filling empty space
        Sprite[] sprites = { straightTube, bendTube };
        int[] angles = { 0, 90, 180, 270 };
        List<int[]> pipeCoords = new List<int[]>();
        int[] coords;

        // For each coordinate on the grid
        for (int x = 1; x < 5; x++)
        {
            for (int y = 0; y < 4; y++)
            {
                coords = new int[2] { x, y };

                // Get pre-existing pipes from the intended path
                if (GetGridSprite(coords) != defaultSprite)
                    pipeCoords.Add(coords);
                else
                {
                    // Fill empty coordinates with random pipes
                    SetGridSprite(coords, sprites[Random.Range(0, 2)]);
                    SetGridRotation(coords, angles[Random.Range(0, 4)]);
                }
            }
        }

        // Flip half of the pipes on the intended path
        int randomFlips = pipeCoords.Count / 2;
        int index;
        for (int i = 0; i < randomFlips; i++)
        {
            index = Random.Range(0, pipeCoords.Count);
            FlipGridSprite(pipeCoords[index]);
            pipeCoords.RemoveAt(index);
        }
    }

    // Converts a coordinate path into tube sprites on the grid
    void PlotPipesOnPath(int[][] path, out int[] finalMovement, out int finalIndex)
    {
        PlotPipesOnPath(path, new int[] { -1, -1 }, 0, out finalMovement, out finalIndex);
    }

    // Converts a coordinate path into tube sprites on the grid
    void PlotPipesOnPath(int[][] path, int[] previousMovement, int solutionIndex, out int[] finalMovement, out int finalIndex)
    {
        int[] nextMovement = new int[2];
        Animator animator;
        for (int i = 0; i < path.Length - 1; i++)
        {
            // Calculate next movement
            nextMovement[0] = path[i + 1][0] - path[i][0];
            nextMovement[1] = path[i + 1][1] - path[i][1];

            if (previousMovement[0] != -1)
            {
                animator = GetGridAnimator(path[i]);
                solutionAnimParams[solutionIndex] = new bool[2];

                // If continuing in the same direction
                if (CoordEquals(previousMovement, nextMovement))
                {
                    // Set sprite as straight
                    SetGridSprite(path[i], straightTube);
                    solutionAnimParams[solutionIndex][0] = true;

                    // Face sprite right
                    if (CoordEquals(nextMovement, right))
                    {
                        SetGridRotation(path[i], 90);
                        solutionAnimParams[solutionIndex][1] = false;
                    }
                    // Face sprite up
                    else if (CoordEquals(nextMovement, up))
                    {
                        SetGridRotation(path[i], 0);
                        solutionAnimParams[solutionIndex][1] = true;
                    }
                    // Face sprite down
                    else if (CoordEquals(nextMovement, down))
                    {
                        SetGridRotation(path[i], 0);
                        solutionAnimParams[solutionIndex][1] = false;
                    }

                }
                else
                {
                    // Set sprite as a bend
                    SetGridSprite(path[i], bendTube);
                    solutionAnimParams[solutionIndex][0] = false;


                    // Face sprite as bending right from below
                    if (CoordEquals(previousMovement, up))
                    {
                        SetGridRotation(path[i], 0);
                        solutionAnimParams[solutionIndex][1] = true;
                    }
                    // Face sprite as bending right from above
                    else if (CoordEquals(previousMovement, down))
                    {
                        SetGridRotation(path[i], 90);
                        solutionAnimParams[solutionIndex][1] = false;
                    }
                    // Face sprite as bending up from the left
                    else if (CoordEquals(nextMovement, up))
                    {
                        SetGridRotation(path[i], 180);
                        solutionAnimParams[solutionIndex][1] = false;
                    }
                    // Face sprite as bending down from the left
                    else if (CoordEquals(nextMovement, down))
                    {
                        SetGridRotation(path[i], 270);
                        solutionAnimParams[solutionIndex][1] = true;
                    }

                }

                animator.SetBool("Straight", solutionAnimParams[solutionIndex][0]);
                animator.SetBool("Flip", solutionAnimParams[solutionIndex][1]);

                // Record solution
                solutionCoords[solutionIndex] = new int[2];
                solutionCoords[solutionIndex][0] = path[i][0];
                solutionCoords[solutionIndex][1] = path[i][1];
                solutionAngles[solutionIndex] = GetGridRotation(path[i]);
                solutionIndex++;
                totalFill += 1;
            }

            // Set previous movement to the next movement
            previousMovement[0] = nextMovement[0];
            previousMovement[1] = nextMovement[1];
        }

        // Output the final movement
        finalMovement = previousMovement;
        finalIndex = solutionIndex;
    }

    // Sets the sprite of the given grid coordinate
    void SetGridSprite(int[] coord, Sprite sprite)
    {
        grid[coord[0]][coord[1]].sprite = sprite;
    }

    // Sets the sprite rotation of the given grid coordinate
    void SetGridRotation(int[] coord, int angle)
    {
        grid[coord[0]][coord[1]].transform.localEulerAngles = new Vector3(0, 0, angle);
    }

    // Rotates the sprite of the given grid coordinate
    void RotateGridSprite(int[] coord, int angle)
    {
        grid[coord[0]][coord[1]].transform.localEulerAngles = new Vector3(0, 0, grid[coord[0]][coord[1]].transform.localEulerAngles.z + angle);
    }

    // Flips the direction of the sprite at the given grid coordinate
    void FlipGridSprite(int[] coord)
    {
        if (GetGridSprite(coord) == straightTube)
        {
            if (GetGridRotation(coord) == 0 || GetGridRotation(coord) == 180)
                SetGridRotation(coord, 90);
            else
                SetGridRotation(coord, 0);
        }
        else
            RotateGridSprite(coord, 180);
    }

    // Gets the sprite of the given grid coordinate
    Sprite GetGridSprite(int[] coord)
    {
        return grid[coord[0]][coord[1]].sprite;
    }

    // Gets the sprite rotation of the given grid coordinate
    float GetGridRotation(int[] coord)
    {
        return grid[coord[0]][coord[1]].transform.localEulerAngles.z;
    }

    // Returns the animator of the given coordinate
    Animator GetGridAnimator(int[] coord)
    {
        for (int i = 0; i < componentCoords.Length; i++)
            if (CoordEquals(coord, componentCoords[i]))
                return gridAnimators[i];
        return null;
    }

    // Finds the shortest path from start coordinates to target coordinates
    int[][] AStarPath(int[] startCoordinates, int[] targetCoordinates)
    {
        return AStarPath(startCoordinates, targetCoordinates, new int[0][]);
    }

    // Finds the shortest path from start coordinates to target coordinates
    int[][] AStarPath(int[] startCoordinates, int[] targetCoordinates, int[][] avoidCoordinates)
    {
        List<int[]> visitedCoords = new List<int[]>();
        List<int[]> visitedPrevCoords = new List<int[]>();

        List<int[]> discoveredCoords = new List<int[]>() { startCoordinates };
        List<int[]> discoveredPrevCoords = new List<int[]>() { null };
        List<int> discoveredDistances = new List<int>() { 0 };

        List<int[]> directions;
        int[] currentCoords;
        int[] newCoords;
        int distance;
        int distanceTravelled = 0;
        int insertAt;

        // Until target node is visited
        while (!CoordInList(targetCoordinates, visitedCoords)) 
        {
            // Visit first node in the sorted discovery list
            currentCoords = discoveredCoords[0];

            // Move visited node from discovered to visited
            visitedCoords.Add(discoveredCoords[0]);
            visitedPrevCoords.Add(discoveredPrevCoords[0]);

            discoveredCoords.RemoveAt(0);
            discoveredPrevCoords.RemoveAt(0);
            discoveredDistances.RemoveAt(0);

            // Exit right into target node (allows escaping into the output collumn)
            if (CoordEquals(targetCoordinates, new int[] { currentCoords[0] + right[0], currentCoords[1] }))
            {
                visitedCoords.Add(targetCoordinates);
                visitedPrevCoords.Add(currentCoords);
            }
            else 
            {
                // Get all possible directions
                directions = new List<int[]>(allDirections);

                // No up/down from input collumn
                if (currentCoords[0] == 0) 
                {
                    directions.Remove(up);
                    directions.Remove(down);
                }
                else
                {
                    // Right border
                    if (currentCoords[0] == 4)
                        directions.Remove(right);

                    // Top Border
                    if (currentCoords[1] == 0)
                        directions.Remove(up);

                    // Lower Border
                    if (currentCoords[1] == 3)
                        directions.Remove(down);
                }

                // For each possible direction
                foreach (int[] direction in directions)
                {
                    // Get coordinate in that direction
                    newCoords = new int[] { currentCoords[0] + direction[0], currentCoords[1] + direction[1] };

                    // If this node has not been discovered yet, and should not be avoided
                    if (!CoordInList(newCoords, discoveredCoords) && !CoordInList(newCoords, visitedCoords) && !CoordInArray(newCoords, avoidCoordinates))
                    {
                        // Distance = current travel distance + 1 + remaining distance to travel
                        distance = distanceTravelled + 1 + Mathf.Abs(newCoords[0] - targetCoordinates[0]) + Mathf.Abs(newCoords[1] - targetCoordinates[1]);

                        // Insert discovered nodes in order of ascending distance
                        insertAt = discoveredCoords.Count - 1;

                        // If list is empty, add new coords
                        if (insertAt == -1)
                        {
                            discoveredCoords.Add(newCoords);
                            discoveredDistances.Add(distance);
                            discoveredPrevCoords.Add(currentCoords);
                        }
                        // If distance is not smaller than the final distance, add new coords to the end
                        else if (discoveredDistances[insertAt] <= distance)
                        {
                            discoveredCoords.Add(newCoords);
                            discoveredDistances.Add(distance);
                            discoveredPrevCoords.Add(currentCoords);
                        }
                        else 
                        {
                            // Move down the list until index 0 is reached, or the indexed distance is larger than distance
                            while (insertAt != 0 && discoveredDistances[insertAt] > distance)
                                insertAt--;

                            // Insert new coords at the index
                            discoveredCoords.Insert(insertAt, newCoords);
                            discoveredDistances.Insert(insertAt, distance);
                            discoveredPrevCoords.Insert(insertAt, currentCoords);
                        }
                    }
                }
            }
        }


        // Reconstruct shortest path from previous coords, and return
        List<int[]> path = new List<int[]>() { targetCoordinates };

        while (!CoordEquals(path[0], startCoordinates))
        {
            path.Insert(0, visitedPrevCoords[CoordIndexInList(path[0], visitedCoords)]);
        }

        return path.ToArray();
    }

    // Returns true if the coordinates are equal to one another
    bool CoordEquals(int[] c1, int[] c2)
    {
        return c1[0] == c2[0] && c1[1] == c2[1];
    }

    // Returns true if the coordinates are present in the array
    bool CoordInArray(int[] coord, int[][] array)
    {
        foreach (int[] item in array)
            if (CoordEquals(coord, item))
                return true;

        return false;
    }

    // Returns true if the coordinates are present in the list
    bool CoordInList(int[] coord, List<int[]> list)
    {
        foreach (int[] item in list)
            if (CoordEquals(coord, item))
                return true;

        return false;
    }

    // Returns the index of coordinates in a list
    int CoordIndexInList(int[] coord, List<int[]> list)
    {
        for (int i = 0; i < list.Count; i++)
            if (CoordEquals(coord, list[i]))
                return i;
        return -1;
    }
}