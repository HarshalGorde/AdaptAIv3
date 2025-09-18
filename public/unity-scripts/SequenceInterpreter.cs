using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SequenceInterpreter : MonoBehaviour
{
    [Header("Interpreter Settings")]
    public bool enableDebugLogs = true;
    
    [Header("References")]
    public Animator teacherAnimator;
    public GameObject whiteboard;
    public AudioSource audioSource;
    
    [Header("Animation Parameters")]
    public string idleParam = "idel";
    public string waveParam = "Wave";
    public string pointParam = "PointToBoard";
    public string writeParam = "WriteOnBoard";
    public string yapParam = "Yap";
    
    private void Start()
    {
        if (teacherAnimator == null)
        {
            teacherAnimator = GetComponent<Animator>();
            if (teacherAnimator == null)
            {
                Debug.LogWarning("SequenceInterpreter: No Animator found on this GameObject");
            }
        }
        
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
    }
    
    public bool ExecuteStep(StepData step)
    {
        if (enableDebugLogs)
            Debug.Log($"Interpreter: Executing command '{step.command}' for step {step.stepId}");
        
        try
        {
            switch (step.command.ToLower())
            {
                case "speak":
                    return ExecuteSpeak(step);
                    
                case "writeonboard":
                case "write_on_board":
                    return ExecuteWriteOnBoard(step);
                    
                case "playanimation":
                case "play_animation":
                    return ExecutePlayAnimation(step);
                    
                case "wait":
                case "pause":
                    return ExecuteWait(step);
                    
                case "idle":
                    return ExecuteIdle(step);
                    
                default:
                    Debug.LogError($"Interpreter: Unknown command '{step.command}'");
                    return false;
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Interpreter: Error executing step {step.stepId}: {e.Message}");
            return false;
        }
    }
    
    private bool ExecuteSpeak(StepData step)
    {
        if (enableDebugLogs)
            Debug.Log($"Interpreter: Speaking - {step.data.text}");
        
        // Trigger speaking animation
        if (teacherAnimator != null)
        {
            teacherAnimator.SetBool(yapParam, true);
            teacherAnimator.SetBool(idleParam, false);
        }
        
        // TODO: Play TTS audio here
        // For now, just log the text
        Debug.Log($"SPEAKING: {step.data.text}");
        
        return true;
    }
    
    private bool ExecuteWriteOnBoard(StepData step)
    {
        if (enableDebugLogs)
            Debug.Log($"Interpreter: Writing on board - {step.data.text}");
        
        // Trigger writing animation
        if (teacherAnimator != null)
        {
            teacherAnimator.SetBool(writeParam, true);
            teacherAnimator.SetBool(idleParam, false);
        }
        
        // TODO: Display text on whiteboard
        // For now, just log the text
        Debug.Log($"WRITING ON BOARD: {step.data.text}");
        
        return true;
    }
    
    private bool ExecutePlayAnimation(StepData step)
    {
        string animationName = step.data.animationName?.ToLower();
        
        if (enableDebugLogs)
            Debug.Log($"Interpreter: Playing animation - {animationName}");
        
        if (teacherAnimator == null)
        {
            Debug.LogError("Interpreter: No Animator found for animation");
            return false;
        }
        
        // Reset all animation parameters
        ResetAnimationParameters();
        
        // Set the specific animation
        switch (animationName)
        {
            case "wave":
                teacherAnimator.SetBool(waveParam, true);
                break;
                
            case "point":
            case "pointtoboard":
                teacherAnimator.SetBool(pointParam, true);
                break;
                
            case "write":
            case "writeonboard":
                teacherAnimator.SetBool(writeParam, true);
                break;
                
            case "speak":
            case "yap":
                teacherAnimator.SetBool(yapParam, true);
                break;
                
            case "idle":
                teacherAnimator.SetBool(idleParam, true);
                break;
                
            default:
                Debug.LogWarning($"Interpreter: Unknown animation '{animationName}'");
                return false;
        }
        
        return true;
    }
    
    private bool ExecuteWait(StepData step)
    {
        if (enableDebugLogs)
            Debug.Log($"Interpreter: Waiting for {step.duration} seconds");
        
        // Just wait - the Director handles the timing
        return true;
    }
    
    private bool ExecuteIdle(StepData step)
    {
        if (enableDebugLogs)
            Debug.Log("Interpreter: Setting idle state");
        
        if (teacherAnimator != null)
        {
            ResetAnimationParameters();
            teacherAnimator.SetBool(idleParam, true);
        }
        
        return true;
    }
    
    private void ResetAnimationParameters()
    {
        if (teacherAnimator == null) return;
        
        teacherAnimator.SetBool(idleParam, false);
        teacherAnimator.SetBool(waveParam, false);
        teacherAnimator.SetBool(pointParam, false);
        teacherAnimator.SetBool(writeParam, false);
        teacherAnimator.SetBool(yapParam, false);
    }
    
    // Public methods for external control
    public void ReturnToIdle()
    {
        if (enableDebugLogs)
            Debug.Log("Interpreter: Returning to idle state");
            
        ResetAnimationParameters();
        if (teacherAnimator != null)
        {
            teacherAnimator.SetBool(idleParam, true);
        }
    }
    
    public void StopAudio()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
