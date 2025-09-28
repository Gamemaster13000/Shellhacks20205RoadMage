using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GoogleSTT : MonoBehaviour
{
    [SerializeField] private string apiKey = "AIzaSyB-JXzBaz5MTvcmfSXvWZpSAGjUJdEdxY0";

    public IEnumerator RecognizeSpeech(AudioClip clip, System.Action<string> onResult)
    {
        if (clip == null)
        {
            Debug.LogError("Clip is null!");
            yield break;
        }

        string base64 = AudioUtils.ToBase64(clip);

        string json = $@"{{
            ""config"": {{
                ""encoding"": ""LINEAR16"",
                ""sampleRateHertz"": 16000,
                ""languageCode"": ""en-US""
            }},
            ""audio"": {{
                ""content"": ""{base64}""
            }}
        }}";

        string url = $"https://speech.googleapis.com/v1/speech:recognize?key={apiKey}";

        using (UnityWebRequest www = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            Debug.Log("STT Response: " + www.downloadHandler.text);


            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("STT Request failed: " + www.error);
                onResult?.Invoke(null);
            }
            else
            {
                Debug.Log("STT Raw Response: " + www.downloadHandler.text);
                string transcript = ParseTranscript(www.downloadHandler.text);
                onResult?.Invoke(transcript);
            }
        }
    }

    private string ParseTranscript(string json)
    {
        var wrapper = JsonUtility.FromJson<GoogleSTTResponseWrapper>(json);
        if (wrapper.results != null && wrapper.results.Length > 0 &&
            wrapper.results[0].alternatives != null && wrapper.results[0].alternatives.Length > 0)
        {
            return wrapper.results[0].alternatives[0].transcript;
        }
        return "No transcription found.";
    }


}

[System.Serializable]
public class GoogleSTTResponseWrapper
{
    public GoogleSTTResult[] results;
}

[System.Serializable]
public class GoogleSTTResult
{
    public GoogleSTTAlternative[] alternatives;
}

[System.Serializable]
public class GoogleSTTAlternative
{
    public string transcript;
    public float confidence;
}

