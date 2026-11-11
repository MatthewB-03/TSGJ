using System.Drawing;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Popup minigame where the player must navigate an explorer menu,
/// and drag files into an upload bin
/// </summary>
public class PopUpMiniGameCultureArchive : PopUpMiniGameCompletionCondition
{
    [Header("Explorer")]
    [SerializeField] Transform explorerParent;
    [SerializeField] float subMenuIndent = 28;
    [SerializeField] float fileSpacing = -26;
    Transform[] subMenus;

    // Update is called once per frame
    protected override void Update()
    {
        // Stop updating on minigame completion
        if (!Completed())
        {
            DisplayExplorerMenu(explorerParent, explorerParent.position.x, explorerParent.position.y, out float yPos);
            UpdateMouseInteraction();
        }
        base.Update();
    }

    /// <summary>
    /// True if the completion condition is met
    /// </summary>
    /// <returns> True if the crank has reached the target rotation</returns>
    protected override bool Completed()
    {
        return false;
    }

    // Updates mouse interactions with the menu
    void UpdateMouseInteraction()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            OnMouseClicked();
        }
    }

    // Called when the mouse clicks
    void OnMouseClicked()
    {
        // Toggle clicked submenus open/closed
        foreach (Transform subMenu in subMenus)
            if (subMenu.gameObject.activeInHierarchy)
                if (subMenu.GetComponent<Collider2D>().OverlapPoint(Input.mousePosition))
                    ToggleSubMenu(subMenu.GetComponent<TextMeshProUGUI>());
    }

    // Toggles the submenu between open and closed
    void ToggleSubMenu(TextMeshProUGUI menu)
    {
        if (menu.text[0] == '^')
            menu.text = '>' + menu.text.Substring(1);
        else if (menu.text[0] == '>')
            menu.text = '^' + menu.text.Substring(1);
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
