using UnityEngine;
using System;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using Firebase;
using Firebase.AI;
using Firebase.AI;

public class GeminiManager : MonoBehaviour
{
    private GenerativeModel generativeModel;
    private bool isInitialized = false;
    public AudioSource soundCue;
    
    // Lawyer persona prefix
    // private readonly string lawyerPersona = "You are a professional lawyer. Always respond in a formal legal tone and never break character.";
    private readonly string RRageAlert = "You are to response to what are considered swear words with the phrase Signs of Agression calm oneself. Please keep your answers short and calming as the user is driving and shouldn't be distracted.";

    async void Start()
    {
        Debug.Log("Initializing Firebase...");
        await InitializeFirebase();
        soundCue = GetComponent<AudioSource>();

        try
        {
            // Instantiate the model using SDK method
            generativeModel = FirebaseAI.GetInstance().GetGenerativeModel("gemini-2.0-flash");

            if (generativeModel != null)
            {
                isInitialized = true;
                Debug.Log("Gemini model ready.");
            }
            else
            {
                Debug.LogError("Gemini model is null after initialization.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Error initializing Gemini model: " + ex);
        }
    }

    private async Task InitializeFirebase()
    {
        var depStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        Debug.Log("Firebase dependency status: " + depStatus);

        if (depStatus != DependencyStatus.Available)
        {
            throw new Exception("Firebase initialization failed: " + depStatus);
        }
    }

    public bool IsInitialized => isInitialized;

    public async Task<string> AskGemini(string userPrompt)
    {
        if (!isInitialized || generativeModel == null)
        {
            Debug.LogError("Generative model not ready.");
            return "Error: AI not initialized.";
        }

        try
        {
            // Prepend lawyer persona
            //string prompt = lawyerPersona + "\n\n" + userPrompt;
             string prompt = RRageAlert + "\n\n" + userPrompt;


            // Generate content
            
            soundCue.Play();
            var response = await generativeModel.GenerateContentAsync(prompt);


            // Check the text property instead of null
            if (string.IsNullOrEmpty(response.Text))
            {
                Debug.LogError("Response text is empty.");
                return "Error: no response from AI.";
            }

            Debug.Log("AI response: " + response.Text);
            return response.Text;
        }
        catch (Exception ex)
        {
            Debug.LogError("Error calling Gemini: " + ex);
            return "Error: failed to get response.";
        }
    }
}
