using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class TutorialDialogue : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tutorialBox;       // Drag your TutorialBox Panel here
    public TextMeshProUGUI dialogueText; // Drag your DialogueText (TMP) here

    [Header("Tutorial Lines")]
    [TextArea(2, 5)]
    public List<string> lines = new List<string>()
    {
        "Welcome to the tutorial! Left-click to continue.",
        "Use WASD or Arrow keys to move around. Left-click to close."
    };

    private int currentIndex = 0;
    private bool isActive = false;

    void Start()
    {
        if (lines.Count > 0)
        {
            currentIndex = 0;
            isActive = true;
            tutorialBox.SetActive(true);
            dialogueText.text = lines[currentIndex];
        }
        else
        {
            tutorialBox.SetActive(false);
        }
    }

    void Update()
    {
        if (!isActive) return;

        // Detect Left Mouse Click using the New Input System
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            AdvanceDialogue();
        }
    }

    void AdvanceDialogue()
    {
        currentIndex++;

        if (currentIndex < lines.Count)
        {
            // Show the next message
            dialogueText.text = lines[currentIndex];
        }
        else
        {
            // No more messages left—close the box
            isActive = false;
            tutorialBox.SetActive(false);
        }
    }
}