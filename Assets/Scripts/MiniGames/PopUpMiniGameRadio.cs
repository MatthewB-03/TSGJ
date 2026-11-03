using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Popup minigame where the player must turn a knob to tune a radio into various frequencies
/// </summary>
public class PopUpMiniGameRadio : PopUpMiniGameMultiCompletionCondition
{
    [Header("Knob")]
    [SerializeField] Collider2D knobCollider;
    [SerializeField] Transform knobPivot;
    float currentAngle;
    float prevAngle;
    float minAngle = 90f;
    float maxAngle = -90f;
    bool knobClicked;
    float mouseAngleOffset;

    [Header("Frequency")]
    [SerializeField] RectTransform maxFreqPos;
    [SerializeField] RectTransform minFreqPos;
    [SerializeField] RectTransform displayedFreq;
    [SerializeField] RectTransform[] contactFreqs;
    Collider2D[] freqColliders;

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        // Randomise random seed
        Random.seed = System.DateTime.Now.Millisecond;

        // Intitialise knob at random angle
        currentAngle = Random.Range(maxAngle, minAngle);
        knobPivot.transform.localEulerAngles = new Vector3(knobPivot.localEulerAngles.x, knobPivot.localEulerAngles.y, currentAngle);
        prevAngle = currentAngle;
        UpdateFrequencyPosition();

        // Initialise contacts at random frequencies
        freqColliders = new Collider2D[contactFreqs.Length];

        // Moves the contact to a random frequency position
        void RandomPos(RectTransform contact)
        {
            contact.anchoredPosition = new Vector2(contact.anchoredPosition.x, Random.Range(minFreqPos.anchoredPosition.y, maxFreqPos.anchoredPosition.y));
        }

        // Checks if a contact position is too close to another contact
        bool PosValid(RectTransform contact)
        {
            bool valid = true;
            for (int i = 0; i < contactFreqs.Length; i++)
                if (contactFreqs[i] != contact)
                    if (Mathf.Abs(contactFreqs[i].anchoredPosition.y - contact.anchoredPosition.y) < 10)
                        valid = false;
            return valid;
        }
        for (int i = 0; i < contactFreqs.Length; i++)
        {
            // Get contact collider
            freqColliders[i] = contactFreqs[i].GetComponentInChildren<Collider2D>();

            // Move contact to random frequency, until it's not too close to another contact
            RandomPos(contactFreqs[i]);
            while (!PosValid(contactFreqs[i]))
                RandomPos(contactFreqs[i]);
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

    // Update is called once per frame
    protected override void Update()
    {
        CheckKnobClicked();
        UpdateKnob();
        UpdateFrequencyPosition();
        
        base.Update();
    }

    // Updates if the knob is clicked or not
    void CheckKnobClicked()
    {
        // If mouse released, unclick crank
        if (Input.GetMouseButtonUp(0))
        {
            prevAngle = currentAngle;
            knobClicked = false;
        }
        // If mouse clicked down on top of the knob, calculate angle offset, click knob
        else if (Input.GetMouseButtonDown(0) && knobCollider.OverlapPoint(Input.mousePosition) && !knobClicked)
        {
            // Calculate mouse direction offset
            Vector3 mouseDirection = Input.mousePosition - knobPivot.position;
            mouseAngleOffset = (Mathf.Atan2(mouseDirection.y, mouseDirection.x) * 180f / Mathf.PI) - prevAngle;
            knobClicked = true;
        }
    }

    // Updates the knob turning mechanic
    void UpdateKnob()
    {
        // Only update if the knob has been clicked
        if (knobClicked)
        {
            // Calculate mouse direction
            Vector3 mouseDirection = Input.mousePosition - knobPivot.position;

            // Angle = mouse angle - angle offset
            currentAngle = (Mathf.Atan2(mouseDirection.y, mouseDirection.x) * 180f / Mathf.PI) - mouseAngleOffset;

            // Clamp angle
            // If eigher of max/min are exeeded, use the closer of the two to the previous angle,
            // otherwise there is an unwanted circular jump from min to max before currentAngle has reached that point
            if (currentAngle > minAngle || currentAngle < maxAngle)
            {
                // Clamp to the closest max/min angle, based on the previous angle
                float toMin = Mathf.Abs(Mathf.DeltaAngle(minAngle, prevAngle));
                float toMax = Mathf.Abs(Mathf.DeltaAngle(maxAngle, prevAngle));

                if (toMin < toMax)
                    currentAngle = minAngle;
                else
                    currentAngle = maxAngle;
            }


            // Rotate the knob with the mouse rotation
            knobPivot.transform.localEulerAngles = new Vector3(knobPivot.localEulerAngles.x, knobPivot.localEulerAngles.y, currentAngle);
            prevAngle = currentAngle;
        }
    }

    // Updates the displayed frequency position
    void UpdateFrequencyPosition()
    {
        // Interpolate freq posion from angle
        displayedFreq.anchoredPosition = new Vector2(displayedFreq.anchoredPosition.x, 
            (currentAngle - minAngle) * (maxFreqPos.anchoredPosition.y - minFreqPos.anchoredPosition.y) / (maxAngle - minAngle) + minFreqPos.anchoredPosition.y);
    }
}
