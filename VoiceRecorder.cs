using UnityEngine;

public class VoiceRecorder : MonoBehaviour
{
    private AudioClip recording;
    private string micDevice;
    private int sampleRate = 16000; // required by Google STT

    public bool IsRecording { get; private set; }

    public void StartRecording(int durationSeconds = 5)
    {
        if (IsRecording) return;

        micDevice = Microphone.devices.Length > 0 ? Microphone.devices[0] : null;
        if (micDevice == null)
        {
            Debug.LogError("No microphone detected!");
            return;
        }

        recording = Microphone.Start(micDevice, false, durationSeconds, sampleRate);
        IsRecording = true;
        Debug.Log("Recording started...");
    }

    public AudioClip StopRecording()
    {
        if (!IsRecording) return null;

        Microphone.End(micDevice);
        IsRecording = false;
        Debug.Log("Recording stopped.");
        return recording;
    }
}
