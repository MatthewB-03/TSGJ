using UnityEngine;
using UnityEngine.UI;
using static Unity.VisualScripting.Member;

/// <summary>
/// Popup minigame where the player must turn a crank around a pivot
/// a number of times to complete the minigame
/// </summary>
public class PopUpMiniGameTurnCrank : PopUpMiniGameCompletionCondition
{
    [Header("Crank")]
    [SerializeField] Collider2D crankCollider;
    [SerializeField] Transform crankPivot;
    [SerializeField] float targetRotation;
    float currentRotation;

    bool crankClicked;

    float prevAngle;

    [Header("Animation")]
    [SerializeField] Image image;
    [SerializeField] Sprite[] animation;
    [SerializeField] AudioSource crankSound;
    [SerializeField] AudioSource doneSound;
    bool doneSoundPlayed;

    // Update is called once per frame
    protected override void Update()
    {
        // Stop updating on minigame completion
        if (!Completed())
        {
            CheckCrankClicked();
            UpdateCrank();
            UpdateAnimationImage();
        }
        else if (!doneSoundPlayed)
        {
            doneSound.Play();
            doneSoundPlayed = true;
        }
        base.Update();
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <returns> True if the crank has reached the target rotation</returns>
    protected override bool Completed()
    {
        if (currentRotation/targetRotation >= 1)
            return true;
        else 
            return false;
    }

    // Updates if the crank is clicked or not
    void CheckCrankClicked()
    {
        // If mouse released, unclick crank
        if (Input.GetMouseButtonUp(0))
            crankClicked = false;

        // If mouse clicked down on top of the crank, click crank
        else if (Input.GetMouseButtonDown(0) && crankCollider.OverlapPoint(Input.mousePosition))
            crankClicked = true;
    }

    // Updates the cranking mechanic
    void UpdateCrank()
    {
        // Only update if crank has been clicked
        if (crankClicked)
        {
            // Calculate mouse direction
            Vector3 crankDirection = Input.mousePosition - crankPivot.position;
            float mouseAngle = Mathf.Atan2(crankDirection.y, crankDirection.x) * 180f / Mathf.PI;

            // Calculate change in angle
            float deltaAngle = mouseAngle - prevAngle;
            prevAngle = mouseAngle;

            // Check if clockwise/anticlockwise
            bool clockwise = false;
            if (deltaAngle < 0)
                clockwise = true;

            // Rotate crank to match mouse direction
            crankPivot.transform.localEulerAngles = new Vector3(crankPivot.localEulerAngles.x, crankPivot.localEulerAngles.y, mouseAngle);

            // Only update rotation progress if turning clockwise
            if (clockwise)
            {
                currentRotation -= deltaAngle;

                if (crankSound.time == 0 || crankSound.time >= crankSound.clip.length / 2)
                    crankSound.Play();
            }
        }
    }

    // Updates the animation image
    void UpdateAnimationImage()
    {
        // Lerp from rotation progress to animation position
        int index = (int)(currentRotation * animation.Length / targetRotation);

        // Clamp at last sprite
        if (index >= animation.Length)
            index = animation.Length - 1;

        // Set sprite
        image.sprite = animation[index];
    }
}
