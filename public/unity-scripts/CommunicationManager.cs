using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;

public class CommunicationManager : MonoBehaviour
{
    [Header("API Configuration")]
    public string baseURL = "http://localhost:9002";
    
    [Header("Teacher Configuration")]
    public string teacherId = "default-teacher";
    public bool isReady = false;
    
    [Header("Animation")]
    public Animator teacherAnimator;
    
    [Header("Director System")]
    public SequenceDirector director; // Drag the Director GameObject here
    
    [Header("Streaming Audio")]
    public StreamingAudioManager streamingAudioManager; // Drag the StreamingAudioManager GameObject here
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    
    // Unity WebGL communication using your existing WebAppBridge.jslib
    [DllImport("__Internal")]
    private static extern void SendMessageToReact(string message);
    
    // Events
    public System.Action<string> OnMessageReceived;
    public System.Action<bool> OnTeacherReady;
    public System.Action<int> OnSequenceComplete;
    
    private void Start()
    {
        // Initialize communication
        StartCoroutine(InitializeTeacher());
    }
    
    private IEnumerator InitializeTeacher()
    {
        // Wait a moment for Unity to fully load
        yield return new WaitForSeconds(1f);
        
        // Send ready signal to web
        SendToWeb("teacherReady", new { teacherId = teacherId });
        
        // Send ping test with unique ID
        string pingId = System.Guid.NewGuid().ToString().Substring(0, 8);
        SendToWeb("ping", new { 
            message = $"Hello from Unity! ID: {pingId}", 
            timestamp = System.DateTime.Now.ToString(),
            pingId = pingId
        });
        
        isReady = true;
        OnTeacherReady?.Invoke(true);
        
        if (enableDebugLogs)
            Debug.Log("Teacher initialized and ready!");
    }
    
    // Called from JavaScript
    public void ReceiveFromWeb(string message)
    {
        if (enableDebugLogs)
            Debug.Log($"Received from Web: {message}");
        
        try
        {
            var data = JsonUtility.FromJson<WebMessage>(message);
            OnMessageReceived?.Invoke(message);
            
            HandleWebMessage(data);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error parsing web message: {e.Message}");
        }
    }
    
    private void HandleWebMessage(WebMessage message)
    {
        if (enableDebugLogs) Debug.Log($"Unity: Handling action '{message.action}'");
        Debug.Log($"Unity: Message data: {message.data}");
        Debug.Log($"Unity: Message data type: {message.data?.GetType()}");
        
        switch (message.action)
        {
            case "ping":
                HandlePing(message.message);
                break;
                
            case "pong":
                if (enableDebugLogs)
                    Debug.Log("Ping-pong test successful!");
                break;
                
            case "getSequence":
                LoadSequence(message.sequenceId);
                break;
                
            case "lectureControl":
                HandleLectureControl(message.control, message.value);
                break;
                
            case "speak":
                PlaySpeech(message.text);
                break;
                
            case "writeOnBoard":
                WriteOnBoard(message.text);
                break;
                
            case "playAnimation":
                PlayAnimation(message.animationName);
                break;
                
            case "playAudio":
                Debug.Log($"Unity: Calling HandlePlayAudio with data: {message.data}");
                HandlePlayAudio(message.data);
                break;
                
            case "loadSequence":
                HandleLoadSequence(message.data);
                break;
        }
    }
    
    private void LoadSequence(int sequenceId)
    {
        if (enableDebugLogs)
            Debug.Log($"Loading sequence: {sequenceId}");
        
        // Load sequence from API
        StartCoroutine(LoadSequenceFromAPI(sequenceId));
    }
    
    private IEnumerator LoadSequenceFromAPI(int sequenceId)
    {
        string url = $"{baseURL}/api/unity/teacher-sequence";
        
        var requestData = new
        {
            sequenceId = sequenceId,
            command = "getSequence",
            data = new { sequenceId = sequenceId }
        };
        
        string jsonData = JsonUtility.ToJson(requestData);
        
        using (var request = new UnityEngine.Networking.UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            
            yield return request.SendWebRequest();
            
            if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                var response = JsonUtility.FromJson<APIResponse>(request.downloadHandler.text);
                if (response.success)
                {
                    // Load sequence into Director
                    if (director != null)
                    {
                        director.LoadSequence(response.sequence);
                        SendToWeb("sequenceLoaded", new { sequenceId = sequenceId, title = response.sequence.title });
                    }
                    else
                    {
                        Debug.LogError("CommunicationManager: No Director assigned!");
                    }
                }
            }
            else
            {
                Debug.LogError($"Failed to load sequence: {request.error}");
            }
        }
    }
    
    private void ExecuteSequence(SequenceData sequence)
    {
        if (enableDebugLogs)
            Debug.Log($"Executing sequence: {sequence.title}");
        
        StartCoroutine(ExecuteSequenceSteps(sequence));
    }
    
    private IEnumerator ExecuteSequenceSteps(SequenceData sequence)
    {
        foreach (var step in sequence.steps)
        {
            if (enableDebugLogs)
                Debug.Log($"Executing step: {step.command}");
            
            switch (step.command)
            {
                case "speak":
                    yield return StartCoroutine(PlaySpeechStep(step));
                    break;
                case "writeOnBoard":
                    WriteOnBoardStep(step);
                    break;
                case "playAnimation":
                    yield return StartCoroutine(PlayAnimationStep(step));
                    break;
            }
            
            // Wait for step duration
            yield return new WaitForSeconds(step.duration);
        }
        
        OnSequenceComplete?.Invoke(sequence.id);
    }
    
    private IEnumerator PlaySpeechStep(StepData step)
    {
        // Generate TTS audio
        string url = $"{baseURL}/api/unity/teacher-sequence";
        
        var requestData = new
        {
            sequenceId = step.sequenceId,
            command = "speak",
            data = step.data
        };
        
        string jsonData = JsonUtility.ToJson(requestData);
        
        using (var request = new UnityEngine.Networking.UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            
            yield return request.SendWebRequest();
            
            if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                var response = JsonUtility.FromJson<SpeechResponse>(request.downloadHandler.text);
                if (response.success)
                {
                    // Play the audio
                    yield return StartCoroutine(PlayAudioFromBase64(response.audioData));
                }
            }
        }
    }
    
    private IEnumerator PlayAudioFromBase64(string base64Audio)
    {
        // Convert base64 to audio clip and play
        byte[] audioData = System.Convert.FromBase64String(base64Audio);
        
        // Create audio clip and play
        // This is a simplified version - you'll need proper WAV parsing
        AudioClip clip = AudioClip.Create("TTS", audioData.Length / 4, 1, 22050, false);
        // ... audio processing code ...
        
        yield return new WaitForSeconds(clip.length);
    }
    
    private void WriteOnBoardStep(StepData step)
    {
        // Handle writing on board
        if (enableDebugLogs)
            Debug.Log($"Writing on board: {step.data.text}");
        
        // Trigger board writing animation and text display
        // This would interface with your board system
    }
    
    private IEnumerator PlayAnimationStep(StepData step)
    {
        // Play the specified animation
        if (enableDebugLogs)
            Debug.Log($"Playing animation: {step.data.animationName}");
        
        // Trigger animation on teacher character
        // This would interface with your animation system
        
        yield return new WaitForSeconds(step.duration);
    }
    
    private void HandleLectureControl(string control, float value)
    {
        if (director == null)
        {
            Debug.LogError("CommunicationManager: No Director assigned!");
            return;
        }
        
        switch (control)
        {
            case "play":
                director.PlaySequence();
                SendToWeb("lectureControl", new { control = "play", status = "playing" });
                break;
            case "pause":
                director.PauseSequence();
                SendToWeb("lectureControl", new { control = "pause", status = "paused" });
                break;
            case "stop":
                director.StopSequence();
                SendToWeb("lectureControl", new { control = "stop", status = "stopped" });
                break;
            case "speed":
                director.SetPlaybackSpeed(value);
                SendToWeb("lectureControl", new { control = "speed", value = value });
                break;
        }
    }
    
    private void PlaySpeech(string text)
    {
        // Handle direct speech command
        if (enableDebugLogs)
            Debug.Log($"Speaking: {text}");
        
        // Trigger speaking animation
        if (teacherAnimator != null)
        {
            teacherAnimator.SetBool("Yap", true);
            teacherAnimator.SetBool("idel", false);
        }
    }
    
    private void WriteOnBoard(string text)
    {
        // Handle direct board writing command
        if (enableDebugLogs)
            Debug.Log($"Writing on board: {text}");
        
        // Trigger writing animation
        if (teacherAnimator != null)
        {
            teacherAnimator.SetBool("WriteOnBoard", true);
            teacherAnimator.SetBool("idel", false);
        }
    }
    
    private void PlayAnimation(string animationName)
    {
        // Handle direct animation command
        if (enableDebugLogs)
            Debug.Log($"Playing animation: {animationName}");
        
        // Trigger specific animation based on name
        if (teacherAnimator != null)
        {
            switch (animationName.ToLower())
            {
                case "wave":
                    teacherAnimator.SetBool("Wave", true);
                    teacherAnimator.SetBool("idel", false);
                    break;
                case "point":
                case "pointtoboard":
                    teacherAnimator.SetBool("PointToBoard", true);
                    teacherAnimator.SetBool("idel", false);
                    break;
                case "write":
                case "writeonboard":
                    teacherAnimator.SetBool("WriteOnBoard", true);
                    teacherAnimator.SetBool("idel", false);
                    break;
                case "speak":
                case "yap":
                    teacherAnimator.SetBool("Yap", true);
                    teacherAnimator.SetBool("idel", false);
                    break;
                case "idle":
                case "idel":
                    teacherAnimator.SetBool("idel", true);
                    // Turn off all other animations
                    teacherAnimator.SetBool("Wave", false);
                    teacherAnimator.SetBool("PointToBoard", false);
                    teacherAnimator.SetBool("WriteOnBoard", false);
                    teacherAnimator.SetBool("Yap", false);
                    break;
            }
        }
    }
    
    // Method to return to idle state
    public void ReturnToIdle()
    {
        if (teacherAnimator != null)
        {
            teacherAnimator.SetBool("idel", true);
            teacherAnimator.SetBool("Wave", false);
            teacherAnimator.SetBool("PointToBoard", false);
            teacherAnimator.SetBool("WriteOnBoard", false);
            teacherAnimator.SetBool("Yap", false);
        }
    }
    
    private void HandlePlayAudio(object data)
    {
        Debug.Log($"Unity: HandlePlayAudio called with data: {data}");
        Debug.Log($"Unity: Data type: {data?.GetType()}");
        
        try
        {
            string dataJson = null;
            
            // Handle different data types
            if (data == null)
            {
                Debug.LogError("Unity: Data is null");
                return;
            }
            else if (data is string)
            {
                dataJson = data as string;
            }
            else
            {
                dataJson = data.ToString();
            }
            
            Debug.Log($"Unity: Raw data JSON: {dataJson}");
            
            if (string.IsNullOrEmpty(dataJson))
            {
                Debug.LogError("Unity: Data JSON is null or empty");
                return;
            }
            
            // Parse the JSON string to get the AudioData
            var audioData = JsonUtility.FromJson<AudioData>(dataJson);
            Debug.Log($"Unity: Parsed audioData: {audioData}");
            
            // If parsing failed, try to extract data manually
            if (audioData == null || string.IsNullOrEmpty(audioData.audioUrl))
            {
                Debug.Log("Unity: JsonUtility parsing failed, trying manual extraction...");
                
                // Try to extract audioUrl and text manually from the JSON string
                string audioUrl = ExtractJsonValue(dataJson, "audioUrl");
                string text = ExtractJsonValue(dataJson, "text");
                
                if (!string.IsNullOrEmpty(audioUrl))
                {
                    Debug.Log($"Unity: Manual extraction successful - audioUrl: {audioUrl}, text: {text}");
                    
                    // Start playing audio
                    StartCoroutine(PlayAudioFromURL(audioUrl, text ?? "Playing audio..."));
                    
                    // Send confirmation back to web
                    SendToWeb("audioStarted", new { 
                        audioUrl = audioUrl, 
                        text = text,
                        timestamp = System.DateTime.Now.ToString()
                    });
                    return;
                }
            }
            else if (!string.IsNullOrEmpty(audioData.audioUrl))
            {
                string audioUrl = audioData.audioUrl;
                string text = !string.IsNullOrEmpty(audioData.text) ? audioData.text : "Playing audio...";
                
                Debug.Log($"Unity: Starting audio playback from URL: {audioUrl}");
                Debug.Log($"Unity: Audio text: {text}");
                
                // Start playing audio
                StartCoroutine(PlayAudioFromURL(audioUrl, text));
                
                // Send confirmation back to web
                SendToWeb("audioStarted", new { 
                    audioUrl = audioUrl, 
                    text = text,
                    timestamp = System.DateTime.Now.ToString()
                });
                return;
            }
            
            Debug.LogError("Unity: No audioUrl found in playAudio data or parsing failed");
            Debug.LogError($"Unity: Parsed data: {audioData}");
            Debug.LogError($"Unity: audioUrl is null or empty: {audioData?.audioUrl}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Unity: Error handling playAudio: {e.Message}");
            Debug.LogError($"Unity: Stack trace: {e.StackTrace}");
            SendToWeb("audioError", new { 
                error = e.Message,
                timestamp = System.DateTime.Now.ToString()
            });
        }
    }
    
    private void HandleLoadSequence(object data)
    {
        if (enableDebugLogs) Debug.Log($"HandleLoadSequence: {data}");
        
        try
        {
            // Parse the sequence data
            string dataJson = data?.ToString();
            if (string.IsNullOrEmpty(dataJson))
            {
                Debug.LogError("Unity: No sequence data provided");
                return;
            }
            
            var sequenceData = JsonUtility.FromJson<SequenceData>(dataJson);
            if (sequenceData != null)
            {
                // Convert to streaming audio steps
                var audioSteps = ConvertSequenceToAudioSteps(sequenceData);
                
                // Start streaming audio generation
                if (streamingAudioManager != null)
                {
                    streamingAudioManager.StartStreaming(audioSteps);
                    SendToWeb("sequenceLoaded", new { 
                        sequenceId = sequenceData.id, 
                        title = sequenceData.title,
                        stepCount = sequenceData.steps.Length,
                        streamingMode = true
                    });
                }
                else
                {
                    Debug.LogError("CommunicationManager: No StreamingAudioManager assigned!");
                }
            }
            else
            {
                Debug.LogError("Unity: Failed to parse sequence data");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Unity: Error loading sequence: {e.Message}");
        }
    }
    
    private List<StreamingAudioManager.AudioStep> ConvertSequenceToAudioSteps(SequenceData sequence)
    {
        var audioSteps = new List<StreamingAudioManager.AudioStep>();
        
        foreach (var step in sequence.steps)
        {
            var audioStep = new StreamingAudioManager.AudioStep
            {
                stepId = step.stepId,
                text = step.data?.text ?? "",
                languageCode = step.data?.languageCode ?? "hi-IN",
                voiceName = step.data?.voiceName ?? "abhilash",
                command = step.command,
                duration = step.duration
            };
            
            audioSteps.Add(audioStep);
        }
        
        return audioSteps;
    }
    
    private IEnumerator PlayAudioFromURL(string audioUrl, string text)
    {
        if (enableDebugLogs) Debug.Log($"Loading audio from: {audioUrl}");
        
        using (var request = new UnityEngine.Networking.UnityWebRequest(audioUrl, "GET"))
        {
            request.downloadHandler = new UnityEngine.Networking.DownloadHandlerAudioClip(audioUrl, AudioType.WAV);
            
            yield return request.SendWebRequest();
            
            if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                AudioClip audioClip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(request);
                
                if (audioClip != null)
                {
                    // Play the audio
                    AudioSource audioSource = GetComponent<AudioSource>();
                    if (audioSource == null)
                    {
                        audioSource = gameObject.AddComponent<AudioSource>();
                    }
                    
                    audioSource.clip = audioClip;
                    audioSource.Play();
                    
                    if (enableDebugLogs) Debug.Log($"Playing audio: {text}");
                    
                    // Trigger speaking animation
                    if (teacherAnimator != null)
                    {
                        teacherAnimator.SetBool("Yap", true);
                        teacherAnimator.SetBool("idel", false);
                    }
                    
                    // Wait for audio to finish
                    yield return new WaitForSeconds(audioClip.length);
                    
                    // Return to idle
                    ReturnToIdle();
                    
                    // Send completion message back to web
                    SendToWeb("audioComplete", new { text = text, duration = audioClip.length });
                }
                else
                {
                    Debug.LogError("Failed to create audio clip from downloaded data");
                }
            }
            else
            {
                Debug.LogError($"Failed to load audio: {request.error}");
            }
        }
    }
    
    private void HandlePing(string message)
    {
        if (enableDebugLogs)
            Debug.Log($"Unity: Received ping from web: {message}");
        
        // Send pong back with unique ID
        string pingId = System.Guid.NewGuid().ToString().Substring(0, 8);
        SendToWeb("pong", new { 
            message = $"Pong from Unity! ID: {pingId}", 
            timestamp = System.DateTime.Now.ToString(),
            pingId = pingId
        });
    }
    
    private string ExtractJsonValue(string json, string key)
    {
        try
        {
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError($"Unity: JSON string is null or empty for key '{key}'");
                return null;
            }
            
            string pattern = $"\"{key}\"\\s*:\\s*\"([^\"]+)\"";
            var match = System.Text.RegularExpressions.Regex.Match(json, pattern);
            if (match.Success)
            {
                return match.Groups[1].Value;
            }
            else
            {
                Debug.LogWarning($"Unity: No match found for key '{key}' in JSON: {json}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Unity: Error extracting JSON value for key '{key}': {e.Message}");
        }
        return null;
    }
    
    private void SendToWeb(string action, object data)
    {
        var message = new WebMessage
        {
            action = action,
            data = data
        };
        
        string json = JsonUtility.ToJson(message);
        
        if (enableDebugLogs) Debug.Log($"Unity: Sending to web - {action}");
        
        #if UNITY_WEBGL && !UNITY_EDITOR
        SendMessageToReact(json);
        #else
        Debug.Log($"Would send to web: {json}");
        #endif
    }
}