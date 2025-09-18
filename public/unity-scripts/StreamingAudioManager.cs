using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class StreamingAudioManager : MonoBehaviour
{
    [Header("Streaming Configuration")]
    public int batchSize = 3;
    public int preloadAhead = 2; // How many steps ahead to preload
    
    [Header("TTS Client")]
    public UnityTTSClient ttsClient; // Assign this in the inspector
    
    private UnityTTSClient _ttsClient;
    private Queue<AudioStep> audioSteps = new Queue<AudioStep>();
    private List<AudioStep> readySteps = new List<AudioStep>();
    private int currentStepIndex = 0;
    private bool isStreaming = false;
    
    [System.Serializable]
    public class AudioStep
    {
        public int stepId;
        public string text;
        public string languageCode;
        public string voiceName;
        public string command;
        public float duration;
        public AudioClip audioClip;
        public bool isReady = false;
        public bool isDownloading = false;
    }
    
    public Action<AudioStep> OnStepReady;
    public Action<AudioStep> OnStepComplete;
    public Action<string> OnError;
    
    private void Start()
    {
        // Use the public field first (assigned in inspector)
        _ttsClient = ttsClient;
        
        // If not assigned in inspector, try to find it automatically
        if (_ttsClient == null)
        {
            // Try to find UnityTTSClient on the same GameObject first
            _ttsClient = GetComponent<UnityTTSClient>();
            
            // If not found, try to find it in the scene
            if (_ttsClient == null)
            {
                _ttsClient = FindObjectOfType<UnityTTSClient>();
            }
            
            // If still not found, try to find it by name
            if (_ttsClient == null)
            {
                GameObject ttsClientObj = GameObject.Find("TTSClient");
                if (ttsClientObj != null)
                {
                    _ttsClient = ttsClientObj.GetComponent<UnityTTSClient>();
                }
            }
        }
        
        if (_ttsClient == null)
        {
            Debug.LogError("StreamingAudioManager: UnityTTSClient not found! Please ensure:");
            Debug.LogError("1. UnityTTSClient script is attached to a GameObject");
            Debug.LogError("2. The GameObject is named 'TTSClient' or is in the scene");
            Debug.LogError("3. The TTSClient field is properly assigned in the inspector");
        }
        else
        {
            Debug.Log("StreamingAudioManager: UnityTTSClient found successfully");
        }
    }
    
    public void StartStreaming(List<AudioStep> steps)
    {
        Debug.Log($"StreamingAudioManager: Starting streaming for {steps.Count} steps");
        
        // Check if TTS client is available
        if (_ttsClient == null)
        {
            Debug.LogError("StreamingAudioManager: Cannot start streaming - TTS client not available");
            OnError?.Invoke("TTS client not available");
            return;
        }
        
        // Clear previous data
        audioSteps.Clear();
        readySteps.Clear();
        currentStepIndex = 0;
        
        // Add all steps to queue
        foreach (var step in steps)
        {
            audioSteps.Enqueue(step);
        }
        
        isStreaming = true;
        
        // Start preloading first batch
        PreloadNextBatch();
    }
    
    public void StopStreaming()
    {
        isStreaming = false;
        StopAllCoroutines();
    }
    
    private void PreloadNextBatch()
    {
        if (!isStreaming) return;
        
        if (_ttsClient == null)
        {
            Debug.LogError("StreamingAudioManager: Cannot preload - TTS client not available");
            return;
        }
        
        int stepsToPreload = Mathf.Min(batchSize, audioSteps.Count);
        int preloadedCount = 0;
        
        foreach (var step in audioSteps)
        {
            if (preloadedCount >= stepsToPreload) break;
            if (step.isDownloading || step.isReady) continue;
            
            // Only preload speak commands
            if (step.command == "speak")
            {
                step.isDownloading = true;
                preloadedCount++;
                
                Debug.Log($"StreamingAudioManager: Preloading step {step.stepId}: {step.text.Substring(0, Mathf.Min(30, step.text.Length))}...");
                
                _ttsClient.RequestAudio(
                    step.text,
                    step.languageCode,
                    step.voiceName,
                    step.stepId,
                    (audioClip) => OnAudioReady(step, audioClip),
                    (error) => OnAudioError(step, error)
                );
            }
            else
            {
                // Non-audio steps are immediately ready
                step.isReady = true;
                readySteps.Add(step);
                OnStepReady?.Invoke(step);
            }
        }
    }
    
    private void OnAudioReady(AudioStep step, AudioClip audioClip)
    {
        step.audioClip = audioClip;
        step.isReady = true;
        step.isDownloading = false;
        
        readySteps.Add(step);
        OnStepReady?.Invoke(step);
        
        Debug.Log($"StreamingAudioManager: Audio ready for step {step.stepId}");
        
        // Preload next batch if we're running low
        if (readySteps.Count <= preloadAhead)
        {
            PreloadNextBatch();
        }
    }
    
    private void OnAudioError(AudioStep step, string error)
    {
        step.isDownloading = false;
        Debug.LogError($"StreamingAudioManager: Audio error for step {step.stepId}: {error}");
        OnError?.Invoke($"Step {step.stepId}: {error}");
        
        // Continue with next batch
        PreloadNextBatch();
    }
    
    public AudioStep GetNextReadyStep()
    {
        if (readySteps.Count == 0) return null;
        
        var step = readySteps[0];
        readySteps.RemoveAt(0);
        
        // Preload more if needed
        if (readySteps.Count <= preloadAhead)
        {
            PreloadNextBatch();
        }
        
        return step;
    }
    
    public bool HasReadySteps()
    {
        return readySteps.Count > 0;
    }
    
    public int GetReadyStepsCount()
    {
        return readySteps.Count;
    }
    
    public int GetTotalStepsCount()
    {
        return audioSteps.Count;
    }
    
    public void CompleteStep(AudioStep step)
    {
        OnStepComplete?.Invoke(step);
        
        // Clean up audio clip after use
        if (step.audioClip != null)
        {
            DestroyImmediate(step.audioClip);
        }
    }
}
