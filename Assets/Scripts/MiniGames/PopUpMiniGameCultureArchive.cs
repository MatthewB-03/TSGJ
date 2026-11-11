using TMPro;
using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework.Interfaces;

/// <summary>
/// Popup minigame where the player must navigate an explorer menu,
/// and drag files into an upload bin
/// </summary>
public class PopUpMiniGameCultureArchive : PopUpMiniGameCompletionCondition
{
    [Header("MiniGameUI")]
    [SerializeField] GameObject miniGameUI;

    [Header("Explorer")]
    [SerializeField] Transform explorerParent;
    [SerializeField] float subMenuIndent = 28;
    [SerializeField] float fileSpacing = -26;
    Transform[] subMenus;

    Transform clickedSubmenu;
    Transform draggedCopy;

    Vector3 clickedPosition;
    Vector3 mouseOffset;


    [Header("Upload")]
    [SerializeField] Collider2D uploadCollider;
    [SerializeField] Animator progressBar;
    [SerializeField] Collider2D cancelButton;
    [SerializeField] TextMeshProUGUI estTimeTMPro;
    float totalTime;
    float timeRemaining;
    int pendingSize;
    int totalSize;

    [Header("Launch Menu")]
    [SerializeField] Animator launchMenu;
    [SerializeField] Collider2D launchButton;
    [SerializeField] TextMeshProUGUI uploadedSizeTMPro;

    bool launched;

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <returns> True if the archive has been launched</returns>
    protected override bool Completed()
    {
        return launched;
    }

    /// <summary>
    /// Shows the minigame UI
    /// </summary>
    public override void ShowPopUp()
    {
        miniGameUI.SetActive(true);

        // Re-set launch animator param
        if (launched)
            launchMenu.SetBool("Clicked", true);

        base.ShowPopUp();
    }

    /// <summary>
    /// Hides the minigame UI
    /// </summary>
    public override void HidePopUp()
    {
        // Hide the minigame without pausing the upload bar
        miniGameUI.SetActive(false);
    }

    // Update is called once per frame
    protected override void Update()
    {
        // Stop updating on minigame completion
        if (!Completed())
        {
            UpdateProgressBar();

            // Mechanics that should only be updated if this minigame is on screen
            if (miniGameUI.active)
            {
                DisplayExplorerMenu(explorerParent, explorerParent.position.x, explorerParent.position.y, out float yPos);
                UpdateMouseInteraction();
            }
        }
        base.Update();
    }

    // Updates mouse interactions with the menu
    void UpdateMouseInteraction()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            OnMouseClicked();
        }
        else if (Input.GetKey(KeyCode.Mouse0))
        {
            OnMouseHeld();
        }
        else if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            OnMouseReleased();
        }
    }

    // Called when the mouse clicks
    void OnMouseClicked()
    {
        // Get clicked position
        clickedPosition = Input.mousePosition;

        // Get clicked submenu
        foreach (Transform subMenu in subMenus)
        {
            if (subMenu.gameObject.activeInHierarchy)
            {
                if (subMenu.GetComponent<Collider2D>().OverlapPoint(Input.mousePosition))
                {
                    mouseOffset = subMenu.position - clickedPosition;
                    clickedSubmenu = subMenu;
                }
            }
        }

        // Launch button
        if (launchButton.gameObject.activeInHierarchy)
        {
            if (launchButton.OverlapPoint(clickedPosition))
            {
                clickedSubmenu = null;
                launched = true;
                launchMenu.SetBool("Clicked", true);
            }
        }

        // Cancel upload button
        if (cancelButton.gameObject.activeInHierarchy)
        {
            if (cancelButton.OverlapPoint(clickedPosition))
            {
                clickedSubmenu = null;
                ResetProgressBar();
                if (totalSize > 0)
                    launchMenu.gameObject.SetActive(true);
            }
        }
    }

    // Called when the mouse clicks down
    void OnMouseHeld()
    {
        // If a submenu was clicked
        if (clickedSubmenu != null)
        {
            // If not already dragging a copy
            if (draggedCopy == null)
            {
                // If mouse has been moved from the clicked position
                if ((Input.mousePosition - clickedPosition).magnitude > 0.5f)
                {
                    // Create a dragged copy of the subMenu
                    draggedCopy = Instantiate(clickedSubmenu.gameObject, transform).transform;
                }
            }
            else
            {
                // Move held submenu with the mouse
                draggedCopy.position = Input.mousePosition + mouseOffset;
            }
        }
    }

    // Called when the mouse is released
    void OnMouseReleased()
    {
        if (draggedCopy != null)
        {
            // If copy dragged into upload box
            if (uploadCollider.OverlapPoint(Input.mousePosition))
                UploadClickedSubMenu();

            // Destroy the dragged box
            Destroy(draggedCopy.gameObject);
        }

        // Toggle clicked submenu open/closed
        else if (clickedSubmenu != null)
            ToggleSubMenu(clickedSubmenu.GetComponent<TextMeshProUGUI>());
    }

    // Toggles the submenu between open and closed
    void ToggleSubMenu(TextMeshProUGUI menu)
    {
        if (menu.text[0] == '^')
            menu.text = '>' + menu.text.Substring(1);
        else if (menu.text[0] == '>')
            menu.text = '^' + menu.text.Substring(1);
    }

    // Adds time to the progress bar proportional to the file size
    void UploadClickedSubMenu()
    {
        pendingSize += int.Parse(clickedSubmenu.name.Split(",")[1]);
        float time = pendingSize * 0.02f;
        totalTime += time;
        timeRemaining += time;
    }

    // Updates the progress bar mechanic
    void UpdateProgressBar()
    {
        if (timeRemaining > 0)
        {
            // Activate progress bar, hide launch menu
            progressBar.gameObject.SetActive(true);
            launchMenu.gameObject.SetActive(false);

            // Reduce remaining time
            timeRemaining -= Time.deltaTime * Random.Range(0.4f, 1.6f);

            // Set progress bar blend
            progressBar.SetFloat("Progress", timeRemaining / totalTime);

            // Display estimated upload time
            if (timeRemaining >= 3600)
            {
                // Upload time is in hours
                estTimeTMPro.text = "EST:1H+";
            }
            else if (timeRemaining >= 60)
            {
                // Upload time is in minutes
                estTimeTMPro.text = "EST:" + (int)(timeRemaining / 60)+"M";
            }
            else if (timeRemaining >= 1)
            {
                // Upload time is in minutes
                estTimeTMPro.text = "EST:" + (int)(timeRemaining) + "S";
            }
            else
            {
                // Upload time is in fractions of a second
                estTimeTMPro.text = "EST:" + Mathf.Round(timeRemaining * 10) / 10 + "S";
            }

            // If time remaining is 0
            if (timeRemaining <= 0)
            {
                totalSize += pendingSize;
                uploadedSizeTMPro.text = totalSize + "MB";
                launchMenu.gameObject.SetActive(true);
                ResetProgressBar();
            }
        }
    }

    // Resets the progress bar
    void ResetProgressBar()
    {
        totalTime = 0;
        timeRemaining = 0;
        pendingSize = 0;
        progressBar.gameObject.SetActive(false);
    }

    /// <summary>
    /// Called the first time the pop up is shown
    /// </summary>
    public override void Initialise()
    {
        subMenus = explorerParent.GetComponentsInChildren<Transform>();
        InitaliseExplorerMenu(explorerParent, out int size);
        ToggleSubMenu(explorerParent.GetComponent<TextMeshProUGUI>());
    }

    // Initialises this submenu, and any child submenus
    void InitaliseExplorerMenu(Transform subMenu, out int totalSize)
    {
        // Initialise child subMenus
        int size = 0;
        for (int i = 0; i < subMenu.childCount; i++)
        {
            InitaliseExplorerMenu(subMenu.GetChild(i), out int subMenuSize);
            size += subMenuSize;
        }

        string[] data = subMenu.name.Split(',');
        string text;

        // If submenu has no children
        if (subMenu.childCount == 0)
        {
            // Get size from subMenu object name
            size = int.Parse(data[1]);

            // Add file character
            text = "*";
        }
        else
        {
            // Set size to sum of subMenu sizes
            subMenu.name = subMenu.name + "," + size;
            data = new string[] { data[0], "" + size };

            // Add subMenu character
            text = "^";
        }

        // Add name of file
        text += " " + data[0];

        Debug.Log(data[0] +" "+ data[0].Length);

        // Add indentation levels
        if (data[0].Length < 8)
            text += "\t\t\t";
        else if (data[0].Length < 18)
            text += "\t\t";
        else
            text += "\t";

        // Add size of file
        if (size < 1024)
            text += data[1]+"MB";
        else
            text += Mathf.Round(size/1024*100)/100 + "GB";

        // Set subMenu text
        subMenu.GetComponent<TextMeshProUGUI>().text = text;

        // Output size
        totalSize = size;
    }

    // Displays this subMenu, and any expanded child subMenus
    void DisplayExplorerMenu(Transform subMenu, float xPos, float yPos, out float newYPos)
    {
        subMenu.gameObject.SetActive(true);
        subMenu.position = new Vector3(xPos, yPos, 0);
        yPos += fileSpacing;

        // If submenu is open
        if (subMenu.GetComponent<TextMeshProUGUI>().text[0] == '>')
            for (int i = 0; i < subMenu.childCount; i++)
                DisplayExplorerMenu(subMenu.GetChild(i), xPos + subMenuIndent, yPos, out yPos);
        else
            for (int i = 0; i < subMenu.childCount; i++)
                subMenu.GetChild(i).gameObject.SetActive(false);

        newYPos = yPos;
    }
}
