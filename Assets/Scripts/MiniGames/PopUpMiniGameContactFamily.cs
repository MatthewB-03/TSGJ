using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Pop up mini game where the player runs through pre-scripted dialogue
/// </summary>
public class PopUpMiniGameContactFamily : PopUpMiniGameMultiCompletionCondition
{
    [SerializeField] int[] stageRequired;
    bool[] stageStarted;
    int currentStage = 0;
    int currentCharacter;
    float time;
    bool pickedUp;

    [Header("Audio")]
    [SerializeField] AudioSource callingSound;
    [SerializeField] AudioSource pickUpSound;


    [Header("Text")]
    [SerializeField] TextMeshProUGUI contactText;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] [TextArea(2, 4)] string[] textStages;
    [SerializeField] float[] textPauses;
    float[] timeStamps;
    float characterDelay = 0.05f;
    Coroutine dialogueCoroutine;


    [Header("UI")]
    [SerializeField] GameObject miniGameUI;
    [SerializeField] Animator contactScreen;

    DateTime start;

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <param name="i">Condition index</param>
    /// <returns> True if the frequency has been completed</returns>
    protected override bool Completed(int i)
    {
        return currentStage >= stageRequired[i];
    }

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public override void ShowPopUp()
    {
        Cursor.lockState = CursorLockMode.Locked;

        miniGameUI.SetActive(true);
        if (pickedUp)
        {
            contactScreen.SetBool("OnScreen", true);
            callingSound.enabled = false;
        }

        base.ShowPopUp();
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public override void HidePopUp()
    {
        // Hide the minigame without pausing the upload bar
        miniGameUI.SetActive(false);

        // Interrupt dialogue if minigame is closed
        if (dialogueCoroutine != null)
            StopCoroutine(dialogueCoroutine);
        dialogueText.text = "";
    }

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        stageStarted = new bool[textStages.Length];
        timeStamps = new float[textStages.Length];
        float time = 0;
        for (int i = 0; i < textStages.Length - 1; i++)
        {
            time += characterDelay * textStages[i].Length + textPauses[i];
            timeStamps[i + 1] = time;
        }

        start = System.DateTime.Now;
        base.Initialise();  
    }

    // Update is called once per frame
    protected override void Update()
    {
        // Update contacting until picked up
        if (!pickedUp)
            UpdateContacting();
        else
            UpdateDialogue();

        base.Update();
    }

    // Updates the contacting wait
    void UpdateContacting()
    {
        // Draw calling text over time
        time += Time.deltaTime;

        if (time < 0.5f)
            contactText.text = "CALLING. . .";

        else if (time < 1.5f)
            contactText.text = "CALLING.";

        else if (time < 2.5f)
            contactText.text = "CALLING. .";

        else if (time < 2.75)
            contactText.text = "CALLING. . .";

        else
        {
            // Pick up, reset timer
            pickedUp = true;
            contactScreen.SetBool("OnScreen", true);
            time = 0;

            // Stop call sound, play pickup sound
            callingSound.Stop();
            if (miniGameUI.activeSelf)
            {
                callingSound.Stop();
                pickUpSound.Play();
            }
        }
    }

    // Updates dialogue after contact picks up
    void UpdateDialogue()
    {
        // Increment time
        if (!PauseAtTimeStamp())
            time += Time.deltaTime;

        // Only update dialogue if minigame is on screen
        if (miniGameUI.activeSelf)
        {
            for (int i = 0; i < textStages.Length; i++)
            {
                if (!stageStarted[i])
                {
                    if (time >= timeStamps[i])
                    {
                        stageStarted[i] = true;
                        dialogueCoroutine = StartCoroutine(DrawDialogue(i));
                    }
                }
            }
        }
    }

    // True if the timer should pause at a timestamp
    bool PauseAtTimeStamp()
    {
        // If time has passed the next time stamp, & the minigame is not on screen, pause timer
        if (currentStage < timeStamps.Length - 1)
            if (time >= timeStamps[currentStage + 1] && !miniGameUI.activeSelf)
                return true;

        return false;
    }

    // Draws dialogue one character at a time
    IEnumerator DrawDialogue(int stage)
    {
        dialogueText.text = "";

        for (int i = 0; i < textStages[stage].Length; i++)
        {
            yield return new WaitForSeconds(0.05f);
            dialogueText.text += textStages[stage][i];
        }

        currentStage = stage;
    }
}
