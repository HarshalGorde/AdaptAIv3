using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SequenceDirector : MonoBehaviour
{
    [Header("Director Settings")]
    public bool enableDebugLogs = true;
    public float defaultStepDuration = 3f;
    
    [Header("References")]
    public SequenceInterpreter interpreter;
    
    private SequenceData currentSequence;
    private int currentStepIndex = 0;
    private bool isPlaying = false;
    private bool isPaused = false;
    private float playbackSpeed = 1f;
    
    // Events
    public System.Action<SequenceData> OnSequenceStarted;
    public System.Action<StepData> OnStepStarted;
    public System.Action<StepData> OnStepCompleted;
    public System.Action<SequenceData> OnSequenceCompleted;
    public System.Action<string> OnError;
    
    private void Start()
    {
        if (interpreter == null)
        {
            interpreter = GetComponent<SequenceInterpreter>();
            if (interpreter == null)
            {
                Debug.LogError("SequenceDirector: No SequenceInterpreter found!");
            }
        }
    }
    
    public void LoadSequence(SequenceData sequence)
    {
        if (enableDebugLogs)
            Debug.Log($"Director: Loading sequence {sequence.id} - {sequence.title}");
            
        currentSequence = sequence;
        currentStepIndex = 0;
        isPlaying = false;
        isPaused = false;
        
        OnSequenceStarted?.Invoke(sequence);
    }
    
    public void PlaySequence()
    {
        if (currentSequence == null)
        {
            OnError?.Invoke("No sequence loaded");
            return;
        }
        
        if (isPaused)
        {
            ResumeSequence();
            return;
        }
        
        if (enableDebugLogs)
            Debug.Log($"Director: Starting sequence {currentSequence.id}");
            
        isPlaying = true;
        isPaused = false;
        currentStepIndex = 0;
        
        StartCoroutine(ExecuteSequence());
    }
    
    public void PauseSequence()
    {
        if (enableDebugLogs)
            Debug.Log("Director: Pausing sequence");
            
        isPaused = true;
        isPlaying = false;
    }
    
    public void ResumeSequence()
    {
        if (enableDebugLogs)
            Debug.Log("Director: Resuming sequence");
            
        isPaused = false;
        isPlaying = true;
        
        if (currentSequence != null)
        {
            StartCoroutine(ExecuteSequence());
        }
    }
    
    public void StopSequence()
    {
        if (enableDebugLogs)
            Debug.Log("Director: Stopping sequence");
            
        isPlaying = false;
        isPaused = false;
        currentStepIndex = 0;
        
        StopAllCoroutines();
    }
    
    public void SetPlaybackSpeed(float speed)
    {
        playbackSpeed = Mathf.Clamp(speed, 0.1f, 3f);
        if (enableDebugLogs)
            Debug.Log($"Director: Playback speed set to {playbackSpeed}x");
    }
    
    public void JumpToStep(int stepIndex)
    {
        if (currentSequence == null)
        {
            OnError?.Invoke("No sequence loaded");
            return;
        }
        
        if (stepIndex < 0 || stepIndex >= currentSequence.steps.Length)
        {
            OnError?.Invoke($"Invalid step index: {stepIndex}");
            return;
        }
        
        if (enableDebugLogs)
            Debug.Log($"Director: Jumping to step {stepIndex}");
            
        currentStepIndex = stepIndex;
        
        if (isPlaying)
        {
            StopAllCoroutines();
            StartCoroutine(ExecuteSequence());
        }
    }
    
    private IEnumerator ExecuteSequence()
    {
        while (currentStepIndex < currentSequence.steps.Length && isPlaying)
        {
            if (isPaused)
            {
                yield return null;
                continue;
            }
            
            StepData currentStep = currentSequence.steps[currentStepIndex];
            
            if (enableDebugLogs)
                Debug.Log($"Director: Executing step {currentStepIndex}: {currentStep.command}");
                
            OnStepStarted?.Invoke(currentStep);
            
            // Execute the step
            bool stepSuccess = interpreter.ExecuteStep(currentStep);
            
            if (!stepSuccess)
            {
                OnError?.Invoke($"Failed to execute step {currentStepIndex}: {currentStep.command}");
                yield break;
            }
            
            // Wait for step duration (adjusted by playback speed)
            float stepDuration = currentStep.duration > 0 ? currentStep.duration : defaultStepDuration;
            float adjustedDuration = stepDuration / playbackSpeed;
            
            yield return new WaitForSeconds(adjustedDuration);
            
            OnStepCompleted?.Invoke(currentStep);
            currentStepIndex++;
        }
        
        // Sequence completed
        if (currentStepIndex >= currentSequence.steps.Length)
        {
            if (enableDebugLogs)
                Debug.Log("Director: Sequence completed");
                
            isPlaying = false;
            OnSequenceCompleted?.Invoke(currentSequence);
        }
    }
    
    // Public getters
    public bool IsPlaying => isPlaying;
    public bool IsPaused => isPaused;
    public float PlaybackSpeed => playbackSpeed;
    public int CurrentStepIndex => currentStepIndex;
    public int TotalSteps => currentSequence?.steps.Length ?? 0;
    public SequenceData CurrentSequence => currentSequence;
}
