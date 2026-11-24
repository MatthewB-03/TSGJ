using System.Collections;
using UnityEngine;

/// <summary>
/// Pop up mini game where the player must suck life samples
/// out of a terrarium
/// </summary>
public class PopUpMiniGameLifePreserver : PopUpMiniGameCompletionCondition
{
    [Header("Audio")]
    [SerializeField] AudioSource ambientSource;

    [Header("Tube")]
    [SerializeField] Collider2D tubeHead;
    [SerializeField] Collider2D suckCollider;
    [SerializeField] Animator tubeAnimator;
    [SerializeField] Transform tubeMax;
    [SerializeField] Transform tubeMin;
    Vector3 tubeRestPos;
    Vector3 clickOffset;
    bool tubeClicked;

    [Header("Terrarium")]
    [SerializeField] RectTransform suckablesParent;
    [SerializeField] RectTransform maxPoint;
    [SerializeField] RectTransform minPoint;
    [SerializeField] RectTransform[] randomisedSuckables;

    [Header("Critters")]
    [SerializeField] Rigidbody2D[] critters;
    [SerializeField] LayerMask groundLayers;
    float[] critterTargetPositions;
    bool[] critterCaught;
    Rigidbody2D[] suckables;

    int plantTotal;
    int critterTotal;
    int fungiTotal;
    int soilTotal;

    [Header("Preserver")]
    [SerializeField] RectTransform sampleParent;
    [SerializeField] Animator indicator;
    [SerializeField] Animator preserverAnimator;
    [SerializeField] Animator launchMenu;
    [SerializeField] Collider2D launchButton;
    [SerializeField] GameObject worldPreserver;
    bool onScreen;
    bool launched;
    int fillTarget = 75;
    float fill;

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public override void ShowPopUp()
    {
        // Move on screen
        transform.localPosition = Vector3.zero;
        onScreen = true;
        ambientSource.gameObject.SetActive(true);

        base.ShowPopUp();
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public override void HidePopUp()
    {
        // Move offscreen, but allow physics to continue executing
        transform.localPosition = Vector3.one * -9999;
        onScreen = false;
        tubeClicked = false;
        ambientSource.gameObject.SetActive(false);
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <returns> True if the life preserver has been launched</returns>
    protected override bool Completed()
    {
        return launched;
    }

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        // Get all suckables
        suckables = suckablesParent.GetComponentsInChildren<Rigidbody2D>();

        // Initialise suckables with random start positions
        foreach (RectTransform rectTransform in randomisedSuckables)
            rectTransform.localPosition = new Vector3(RandomTerrariumPos(), rectTransform.localPosition.y, rectTransform.localPosition.z);


        // Initialise critters
        critterTargetPositions = new float[critters.Length];
        critterCaught = new bool[critters.Length];

        // For each critter
        for (int i = 0; i < critters.Length; i++)
        {
            // Random chance to start stationary, or moving to a random position
            if (Random.Range(0, 2) == 0)
                critterTargetPositions[i] = critters[i].transform.localPosition.x;
            else
                critterTargetPositions[i] = RandomTerrariumPos();
        }

        // Get tube resting position
        tubeRestPos = tubeHead.transform.localPosition;

        base.Initialise();
    }

    // Gets a random position within the terrarium
    float RandomTerrariumPos()
    {
        return Random.Range(minPoint.localPosition.x, maxPoint.localPosition.x);
    }

    // Update is called once per frame
    protected override void Update()
    {
        UpdateSuckables();
        UpdateCritters();
        if (onScreen)
            UpdateClick();
        UpdateTube();
        UpdateFill();

        base.Update();
    }

    // Updates the clicking mechanic
    void UpdateClick()
    {
        // If mouse down
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            // If tube clicked
            if (tubeHead.OverlapPoint(Input.mousePosition))
            {
                // Get mouse offset
                clickOffset = tubeHead.transform.position - Input.mousePosition;

                // Click tube
                tubeClicked = true;
            }

            // Launch button
            if (fill >= 1)
            {
                if (launchButton.OverlapPoint(Input.mousePosition))
                {
                    launched = true;
                    launchMenu.SetBool("Clicked", true);
                    preserverAnimator.SetBool("Launched", true);
                    worldPreserver.SetActive(false);
                }
            }
        }
        // If mouse up
        else if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            // Release tube
            tubeClicked = false;
        }
        // If mouse held
        else if (Input.GetKey(KeyCode.Mouse0))
        {
            // If the tube is being held
            if (tubeClicked)
            {
                // Calculate offset position
                Vector3 position = Input.mousePosition + clickOffset;

                // Clamp position x
                if (position.x > tubeMax.position.x)
                    position.x = tubeMax.position.x;

                else if (position.x < tubeMin.position.x)
                    position.x = tubeMin.position.x;

                // Clamp position y
                if (position.y > tubeMax.position.y)
                    position.y = tubeMax.position.y;

                else if (position.y < tubeMin.position.y)
                    position.y = tubeMin.position.y;

                // Move tube head to position
                tubeHead.transform.position = position;
            }
        }
    }

    // Updates the tube animation
    void UpdateTube()
    {
        // If tube is not being held, move it back to its rest position
        if (!tubeClicked)
        {
            tubeHead.transform.localPosition = Vector3.Lerp(tubeHead.transform.localPosition, tubeRestPos, 0.1f);
        }

        // Animate tube
        tubeAnimator.SetFloat("X", (tubeHead.transform as RectTransform).anchoredPosition.x);
        tubeAnimator.SetFloat("Y", (tubeHead.transform as RectTransform).anchoredPosition.y);
    }

    // Updates the sucking mechanic
    void UpdateSuckables()
    {
        // If launched, halt sucktion logic
        if (launched)
            return;

        // Suck any suckables within the suck collider
        foreach (Rigidbody2D suckable in suckables)
            if (suckable.gameObject.activeSelf)
                if (suckCollider.OverlapPoint(suckable.transform.position))
                    Suck(suckable);
    }

    // Updates the fill value
    void UpdateFill()
    {
        // Add 1 for each soil, 10 for more complex samples
        fill = (soilTotal + 10 * plantTotal + 10 * fungiTotal + 10 * critterTotal);

        // Bonus if multiple critters caught
        if (critterTotal > 1)
            fill += 10;

        // Calculate ratio
        fill /= fillTarget;

        // Animate indicator
        indicator.SetFloat("Fill", fill);

        // Activate launch menu
        if (fill >= 1)
            launchMenu.SetBool("Ready", true);
    }

    // Sucks the suckable towards the tube head
    void Suck(Rigidbody2D suckable)
    {
        // Get distance from tube head
        Vector3 distance = tubeHead.transform.position - suckable.transform.position;

        // Suck towards the tube head, add more force when closer
        if (distance.sqrMagnitude > 200 * (Screen.height / 320))
            suckable.AddForce(distance * 700 * (1 - (distance.magnitude / 500f)) * (Screen.height / 320) * Time.deltaTime);

        // When inside the tube, catch the suckable
        else
            StartCoroutine(Catch(suckable));
    }

    // Logic for catching suckable objects in the tube head
    IEnumerator Catch(Rigidbody2D suckable)
    {
        // If suckable was a critter, flag it as caught
        for (int i = 0; i < critters.Length; i++)
            if (critters[i] == suckable)
                critterCaught[i] = true;

        // Wait a short delay before spitting out into a vial
        suckable.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        suckable.gameObject.SetActive(true);

        // Move suckable into preserver
        suckable.transform.parent = sampleParent;
        suckable.transform.localPosition = Vector3.zero;
        suckable.position = transform.position;
        suckable.gravityScale = 0;
        suckable.linearVelocity = new Vector2(Random.Range(-2, 2), -1) * 20;
        suckable.mass = 0.1f;

        // Increment suckable catergory count
        switch (suckable.name)
        {
            case "Plant":
                plantTotal++;
                break;

            case "Critter":
                critterTotal++;
                break;

            case "Fungi":
                fungiTotal++;
                break;

            case "Soil":
                soilTotal++;
                break;
        }
    }

    // Updates the behaviour of critters
    void UpdateCritters()
    {
        for (int i = 0; i < critters.Length; i++)
        {
            // Don't update critters which have already been caught
            if (!critterCaught[i])
                UpdateCritter(i);
        }
    }

    // Updates the behaviour of one critter
    void UpdateCritter(int critterIndex)
    {
        // If critter is at target position
        if (Mathf.Abs(critters[critterIndex].transform.localPosition.x - critterTargetPositions[critterIndex]) < 10f)
        {
            // Random chance to move to a new position
            if (Random.Range(0, 100) == 0)
                critterTargetPositions[critterIndex] = RandomTerrariumPos();
        }
        else
        {
            // If the critter is grounded
            if (Physics2D.Raycast(critters[critterIndex].position, Vector3.down, 5f, groundLayers))
            {
                // Move towards target position
                critters[critterIndex].linearVelocity = new Vector2(critterTargetPositions[critterIndex] - critters[critterIndex].transform.localPosition.x, 0) * 0.1f;

                // Face critter in movement direction
                Vector3 angle = critters[critterIndex].transform.localEulerAngles;

                if (critters[critterIndex].linearVelocity.x < 0)
                    angle.y = 180;
                else
                    angle.y = 0;

                critters[critterIndex].transform.localEulerAngles = angle;
            }
        }
    }
}
