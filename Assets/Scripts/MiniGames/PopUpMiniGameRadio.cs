using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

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
    bool[] freqDone;

    [Header("Responses")]
    [SerializeField] TextMeshProUGUI responseTMPro;

    string[] responses = { "got it",
                            "you got it",
                            "ok, got it",
                            "gotha",
                            "on it",
                            "I'm on it",
                            "ok...",
                            "ok, on it",
                            "that's affirmative",
                            "affirmative",
                            "understood",
                            "message recieved - and understood",
                            "reading you loud and clear",
                            "I read you",
                            "I copy",
                            "we read you",
                            "we're on it",
                            "thanks, I'm on it",
                            "thanks, we're on it",
                            "thanks for the heads up",
                            "thanks, you've done a good deed today",
                            "thanks, and good luck",
                            "really. . .",
                            "it can't be",
                            "God. . .",
                            "oh God",
                            "dear God",
                            "shit. . .",
                            "no. . .",
                            "...",
                            ". . .",
                            ".  .  .",
                            ".   .   ."};

    string[] alreadyContactedResponses = {"...",
                                            ". . .",
                                            ".  .  .",
                                            ".   .   ."};

    string[] emergencyBroadcast = {"This is an emergency broadcast",
                                    "meteor impact imminent",
                                    "take shelter immediately",
                                    "seek high ground when safe to do so" };

    float characterDelay = 0.1f;

    [SerializeField] CutsceneSegment emergencyBroadcastStarted;
    [SerializeField] CutsceneSegment emergencyBroadcastMeteorMentioned;
    [SerializeField] CutsceneSegment emergencyBroadcastInstructionsGiven;

    Coroutine currentContactCoroutine;
    RectTransform currentContact;

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        // Randomise random seed
        Random.seed *= System.DateTime.Now.Millisecond;

        // Intitialise knob at random angle
        currentAngle = Random.Range(maxAngle, minAngle);
        knobPivot.transform.localEulerAngles = new Vector3(knobPivot.localEulerAngles.x, knobPivot.localEulerAngles.y, currentAngle);
        prevAngle = currentAngle;
        UpdateFrequencyPosition();

        // Initialise contacts at random frequencies
        freqColliders = new Collider2D[contactFreqs.Length];
        freqDone = new bool[contactFreqs.Length];

        // Moves the contact to a random frequency position
        void RandomPos(RectTransform contact)
        {
            // Pick a random position
            Random.seed *= System.DateTime.Now.Millisecond;
            float pos = Random.Range(minFreqPos.anchoredPosition.y, maxFreqPos.anchoredPosition.y);

            // If too close to another frequency, move down until a more suitable position is found
            int terminator = 0;
            int maxMovement = (int)((maxFreqPos.anchoredPosition.y - minFreqPos.anchoredPosition.y));
            while (!PosValid(contact, pos) && terminator < maxMovement)
            {
                terminator++;
                pos--;

                // Wrap to top position
                if (pos < minFreqPos.anchoredPosition.y)
                    pos = maxFreqPos.anchoredPosition.y;
            }

            contact.anchoredPosition = new Vector2(contact.anchoredPosition.x, pos);
        }

        // Checks if a contact position is too close to another contact
        bool PosValid(RectTransform contact, float pos)
        {
            bool valid = true;
            for (int i = 0; i < contactFreqs.Length; i++)
                if (contactFreqs[i] != contact)
                    if (Mathf.Abs(contactFreqs[i].anchoredPosition.y - pos) < 10)
                        valid = false;
            return valid;
        }

        // List of indices for random selection
        List<int> indices = new List<int>();
        for (int i = 0; i < contactFreqs.Length; i++)
            indices.Add(i);

        for (int i = 0; i < contactFreqs.Length; i++)
        {
            // Random order
            int index = indices[Random.Range(0, indices.Count)];
            indices.Remove(index);

            // Get contact collider
            freqColliders[index] = contactFreqs[index].GetComponentInChildren<Collider2D>();

            // Move contact to random frequency
            RandomPos(contactFreqs[index]);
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
        UpdateContact();
        CheckKnobClicked();
        UpdateKnob();
        UpdateFrequencyPosition();

        base.Update();
    }

    // Updates the radio contacting mechanic
    void UpdateContact()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            // If not contacting a frequency, check for one
            if (currentContactCoroutine == null)
                CheckForContacts();

            // If out of range of current contact, cancel contact
            else if (Mathf.Abs(currentContact.anchoredPosition.y - displayedFreq.anchoredPosition.y) > 0.75f)
                CancelContact();

        }
        else if (currentContactCoroutine != null)
            CancelContact();
    }

    // Stops the current contact coroutine, and resets contact references
    void CancelContact()
    {
        StopCoroutine(currentContactCoroutine);
        responseTMPro.text = "";
        currentContactCoroutine = null;
        currentContact = null;
    }

    // Starts contacting any contacts the displayed frequency is at
    void CheckForContacts()
    {
        // For each frequency
        for (int i = 0; i < contactFreqs.Length; i++)
        {
            // If within an acceptable margin
            if (Mathf.Abs(contactFreqs[i].anchoredPosition.y - displayedFreq.anchoredPosition.y) < 0.75f)
                // Contact that frequency
                if (i == 0)
                    currentContactCoroutine = StartCoroutine(ContactEmergency());
                else if (!freqDone[i])
                    currentContactCoroutine = StartCoroutine(ContactFrequency(i));
                else
                    currentContactCoroutine = StartCoroutine(AlreadyDoneFrequency(i));
        }
    }

    // Couroutine for the emergency broadcast
    IEnumerator ContactEmergency()
    {
        currentContact = contactFreqs[0];

        responseTMPro.text = "\"";
        string message;

        // Activate broadcast started immediately
        emergencyBroadcastStarted.Active = true;

        // For each section
        for (int i = 0; i < emergencyBroadcast.Length; i++)
        {
            // Add this section of the broadcast to the TMPro
            message = emergencyBroadcast[i];

            // Add 1 character at a time
            for (int i2 = 0; i2 < message.Length; i2++)
            {
                responseTMPro.text += message[i2];
                yield return new WaitForSeconds(characterDelay);
            }

            // Activate meteor mentioned after 2nd section
            if (i == 1)
                emergencyBroadcastMeteorMentioned.Active = true;

            // Activate instructions given after 3rd section
            else if (i == 2)
                emergencyBroadcastInstructionsGiven.Active = true;

            // Pause before the next section
            yield return new WaitForSeconds(0.75f);

            // Gaps between sections
            if (i != emergencyBroadcast.Length - 1)
                responseTMPro.text += "\n\n";
        }

        responseTMPro.text += "\"";
    }

    // Coroutine for other frequencies
    IEnumerator ContactFrequency(int freq)
    {
        currentContact = contactFreqs[freq];

        // Wait random delay before recieving reply
        yield return new WaitForSeconds(Random.Range(1f, 1.5f));

        // Set this frequency as done
        freqDone[freq] = true;
        OnConditionMet(freq);

        // Display response message 1 character at a time
        string message = "\"" + responses[Random.Range(0, responses.Length)] + "\"";

        for (int i = 0; i < message.Length; i++)
        {
            responseTMPro.text += message[i];
            yield return new WaitForSeconds(characterDelay);
        }
        
    }

    // Coroutine for a previously contacted frequency
    IEnumerator AlreadyDoneFrequency(int freq)
    {
        currentContact = contactFreqs[freq];

        // Wait before displaying non response
        yield return new WaitForSeconds(1);

        // Display non response 1 character at a time
        string message = "\"" + alreadyContactedResponses[Random.Range(0, alreadyContactedResponses.Length)] + "\"";

        for (int i = 0; i < message.Length; i++)
        {
            responseTMPro.text += message[i];
            yield return new WaitForSeconds(characterDelay);
        }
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
