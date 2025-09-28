using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GeminiUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField promptInputField;
    public Button submitButton;
    public TMP_Text responseText;

    [Header("AI Service")]
    public GeminiManager geminiManager; // assign in Inspector

    void Start()
    {
        if (submitButton != null)
            submitButton.onClick.AddListener(OnSubmitPrompt);
        else
            Debug.LogError("Submit button not assigned in Inspector.");
    }

    private async void OnSubmitPrompt()
    {
        if (geminiManager == null)
        {
            Debug.LogError("GeminiManager not assigned in Inspector.");
            responseText.text = "AI service not available.";
            return;
        }

        if (!geminiManager.IsInitialized)
        {
            responseText.text = "AI is initializing, please wait...";
            return;
        }

        string userPrompt = promptInputField.text;

        if (string.IsNullOrWhiteSpace(userPrompt))
        {
            responseText.text = "Please enter a prompt first.";
            return;
        }

        responseText.text = "Thinking...";

        string aiResponse = await geminiManager.AskGemini(userPrompt);

        responseText.text = string.IsNullOrEmpty(aiResponse)
            ? "No response from AI or an error occurred."
            : aiResponse;

        // Optionally, clear input field
        promptInputField.text = "";
    }
}
