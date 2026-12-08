
using UnityEngine;
using TMPro;
using System;

public class WordPuzzleManager : MonoBehaviour
{
    [SerializeField] private GameObject KeyboardCanvas;
    [SerializeField] private GameObject puzzlePanel;
    [SerializeField] private GameObject congratulationsPanel;
    [SerializeField] private GameObject instructionCanvas;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float instructionDistance = 1.5f;

    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private string correctWord = "UNITY";

    [Header("Audio")]
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip popSound;
    [SerializeField] private AudioClip congrats;

    private void Start()
    {
        KeyboardCanvas.SetActive(false);
        puzzlePanel.SetActive(false);
        congratulationsPanel.SetActive(false);
        instructionCanvas.SetActive(false);
    }
    
    public void ShowInstructions()
    {
        // Calculate a position in front of the player
        instructionCanvas.transform.position =
            playerCamera.position + playerCamera.forward * instructionDistance;

        // Make the Canvas face the player
        instructionCanvas.transform.rotation =
            Quaternion.LookRotation(
                instructionCanvas.transform.position - playerCamera.position
            );
        
        audioSource.PlayOneShot(popSound, 4f);
        instructionCanvas.SetActive(true);
    }

    public void ShowPuzzle()
    {
        KeyboardCanvas.SetActive(true);
        puzzlePanel.SetActive(true);
        inputField.text = "";
    }

    public void CheckAnswer()
    {
        if (string.Equals(
            inputField.text.Trim(),
            correctWord,
            StringComparison.OrdinalIgnoreCase))
        {
            puzzlePanel.SetActive(false);
            congratulationsPanel.SetActive(true);
            backgroundMusic.Stop();
            audioSource.PlayOneShot(congrats, 2f);
        }
        else
        {
            Debug.Log("Incorrect word. Try again!");
        }
    }
}
