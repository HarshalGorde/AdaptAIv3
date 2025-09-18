using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text;

[System.Serializable]
public class TTSRequest
{
    public string text;
    public string target_language_code;
    public string speaker;
    public float pitch = 1.0f;
    public float pace = 1.0f;
    public float loudness = 1.0f;
    public int speech_sample_rate = 22050;
    public bool enable_preprocessing = true;
    public string model = "shakuntala-v2";
    public string output_audio_codec = "wav";
}

[System.Serializable]
public class TTSResponse
{
    public bool success;
    public string audioData;
    public string error;
}

public class UnityTTSClient : MonoBehaviour
{
    [Header("TTS Configuration")]
    public string apiKey = "YOUR_SARVAM_API_KEY";
    public string baseURL = "https://api.sarvam.ai/v1/tts/convert";
    
    [Header("Streaming Configuration")]
    public int batchSize = 3;
    public int maxConcurrentDownloads = 3;
    
    private Queue<AudioRequest> audioQueue = new Queue<AudioRequest>();
    private List<AudioRequest> downloadingAudio = new List<AudioRequest>();
    private Dictionary<string, AudioClip> audioCache = new Dictionary<string, AudioClip>();
    
    [System.Serializable]
    public class AudioRequest
    {
        public string text;
        public string languageCode;
        public string voiceName;
        public int stepId;
        public Action<AudioClip> onComplete;
        public Action<string> onError;
    }
    
    public void RequestAudio(string text, string languageCode, string voiceName, int stepId, Action<AudioClip> onComplete, Action<string> onError)
    {
        var request = new AudioRequest
        {
            text = text,
            languageCode = languageCode,
            voiceName = voiceName,
            stepId = stepId,
            onComplete = onComplete,
            onError = onError
        };
        
        audioQueue.Enqueue(request);
        ProcessAudioQueue();
    }
    
    private void ProcessAudioQueue()
    {
        // Start downloads if we have capacity and queued items
        while (downloadingAudio.Count < maxConcurrentDownloads && audioQueue.Count > 0)
        {
            var request = audioQueue.Dequeue();
            downloadingAudio.Add(request);
            StartCoroutine(DownloadAudio(request));
        }
    }
    
    private IEnumerator DownloadAudio(AudioRequest request)
    {
        Debug.Log($"Unity TTS: Starting download for step {request.stepId}: {request.text.Substring(0, Mathf.Min(50, request.text.Length))}...");
        
        // Create TTS request
        var ttsRequest = new TTSRequest
        {
            text = request.text,
            target_language_code = request.languageCode,
            speaker = request.voiceName,
            pitch = 1.0f,
            pace = 1.0f,
            loudness = 1.0f,
            speech_sample_rate = 22050,
            enable_preprocessing = true,
            model = "shakuntala-v2",
            output_audio_codec = "wav"
        };
        
        string jsonData = JsonUtility.ToJson(ttsRequest);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        
        using (var request_web = new UnityEngine.Networking.UnityWebRequest(baseURL, "POST"))
        {
            request_web.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(bodyRaw);
            request_web.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
            request_web.SetRequestHeader("Content-Type", "application/json");
            request_web.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            
            yield return request_web.SendWebRequest();
            
            if (request_web.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                try
                {
                    var response = JsonUtility.FromJson<TTSResponse>(request_web.downloadHandler.text);
                    
                    if (response.success && !string.IsNullOrEmpty(response.audioData))
                    {
                        // Convert base64 to audio clip
                        byte[] audioBytes = Convert.FromBase64String(response.audioData);
                        AudioClip audioClip = ConvertBytesToAudioClip(audioBytes, request.text);
                        
                        if (audioClip != null)
                        {
                            // Cache the audio clip
                            string cacheKey = $"{request.stepId}_{request.text.GetHashCode()}";
                            audioCache[cacheKey] = audioClip;
                            
                            Debug.Log($"Unity TTS: Successfully generated audio for step {request.stepId}");
                            request.onComplete?.Invoke(audioClip);
                        }
                        else
                        {
                            Debug.LogError($"Unity TTS: Failed to convert audio bytes for step {request.stepId}");
                            request.onError?.Invoke("Failed to convert audio bytes");
                        }
                    }
                    else
                    {
                        Debug.LogError($"Unity TTS: API error for step {request.stepId}: {response.error}");
                        request.onError?.Invoke(response.error ?? "Unknown API error");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Unity TTS: Error parsing response for step {request.stepId}: {e.Message}");
                    request.onError?.Invoke($"Error parsing response: {e.Message}");
                }
            }
            else
            {
                Debug.LogError($"Unity TTS: Network error for step {request.stepId}: {request_web.error}");
                request.onError?.Invoke($"Network error: {request_web.error}");
            }
        }
        
        // Remove from downloading list
        downloadingAudio.Remove(request);
        
        // Process next item in queue
        ProcessAudioQueue();
    }
    
    private AudioClip ConvertBytesToAudioClip(byte[] audioBytes, string name)
    {
        try
        {
            // Create a temporary WAV file and load it as AudioClip
            // This is a simplified version - you might need more robust WAV parsing
            return WavUtility.ToAudioClip(audioBytes, name);
        }
        catch (Exception e)
        {
            Debug.LogError($"Unity TTS: Error converting audio bytes: {e.Message}");
            return null;
        }
    }
    
    public AudioClip GetCachedAudio(string cacheKey)
    {
        return audioCache.ContainsKey(cacheKey) ? audioCache[cacheKey] : null;
    }
    
    public void ClearCache()
    {
        foreach (var clip in audioCache.Values)
        {
            if (clip != null)
            {
                DestroyImmediate(clip);
            }
        }
        audioCache.Clear();
    }
    
    public int GetQueueCount()
    {
        return audioQueue.Count;
    }
    
    public int GetDownloadingCount()
    {
        return downloadingAudio.Count;
    }
}
