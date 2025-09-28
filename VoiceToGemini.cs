using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VoiceToGemini : MonoBehaviour
{
    [SerializeField] private VoiceRecorder recorder;
    [SerializeField] private GoogleSTT stt;
    [SerializeField] private GeminiManager geminiManager;
    [SerializeField] private Button recordButton;
    [SerializeField] private TMP_Text responseText;

    private bool isRecording = false;

    private void Start()
    {
        recordButton.onClick.AddListener(OnRecordButtonClick);
        responseText.text = "Press record to start.";
    }

    private void OnRecordButtonClick()
    {
        if (!isRecording)
        {
            recorder.StartRecording();
            responseText.text = "Listening...";
            isRecording = true;
        }
        else
        {
            AudioClip clip = recorder.StopRecording();
            responseText.text = "Transcribing...";
            isRecording = false;

            StartCoroutine(stt.RecognizeSpeech(clip, OnSTTResult));
        }
    }

    private async void OnSTTResult(string transcript)
    {
        if (string.IsNullOrEmpty(transcript))
        {
            responseText.text = "STT failed. Try again.";
            return;
        }

        responseText.text = $"You said: {transcript}\nThinking...";

        string aiResponse = await geminiManager.AskGemini(transcript);
        responseText.text = $"You said: {transcript}\nAI: {aiResponse}";
    }
}
