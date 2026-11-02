using UnityEngine;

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
        
        base.Update();
    }

    // Updates if the knob is clicked or not
    void CheckKnobClicked()
    {
        // If mouse released, unclick crank
        if (Input.GetMouseButtonUp(0))
            knobClicked = false;

        // If mouse clicked down on top of the knob, calculate angle offset, click knob
        else if (Input.GetMouseButtonDown(0) && knobCollider.OverlapPoint(Input.mousePosition) && !knobClicked)
        {
            // Calculate mouse direction offset
            Vector3 mouseDirection = Input.mousePosition - knobPivot.position;
            prevAngle = knobPivot.localEulerAngles.z;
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
}
