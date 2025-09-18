using System.Collections;
using UnityEngine;
using System.Runtime.InteropServices;

public class UnityTestManager : MonoBehaviour
{
    [Header("Test Configuration")]
    public float testInterval = 5f;
    public bool autoTest = true;
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    
    // Unity WebGL communication using your existing WebAppBridge.jslib
    [DllImport("__Internal")]
    private static extern void SendMessageToReact(string message);
    
    private int testCounter = 0;
    
    private void Start()
    {
        if (autoTest)
        {
            StartCoroutine(AutoTestLoop());
        }
    }
    
    private IEnumerator AutoTestLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(testInterval);
            SendPingTest();
        }
    }
    
    public void SendPingTest()
    {
        testCounter++;
        string message = $"Ping test #{testCounter} from Unity";
        
        if (enableDebugLogs)
            Debug.Log($"Sending: {message}");
        
        SendToWeb("ping", new { message = message, timestamp = System.DateTime.Now.ToString() });
    }
    
    public void SendTeacherReady()
    {
        if (enableDebugLogs)
            Debug.Log("Sending teacher ready signal");
        
        SendToWeb("teacherReady", new { 
            teacherId = "test-teacher", 
            status = "ready",
            timestamp = System.DateTime.Now.ToString()
        });
    }
    
    public void SendSequenceComplete(int sequenceId)
    {
        if (enableDebugLogs)
            Debug.Log($"Sending sequence complete: {sequenceId}");
        
        SendToWeb("sequenceComplete", new { 
            sequenceId = sequenceId,
            timestamp = System.DateTime.Now.ToString()
        });
    }
    
    public void SendSpeechComplete()
    {
        if (enableDebugLogs)
            Debug.Log("Sending speech complete");
        
        SendToWeb("speechComplete", new { 
            timestamp = System.DateTime.Now.ToString()
        });
    }
    
    public void SendAnimationComplete(string animationName)
    {
        if (enableDebugLogs)
            Debug.Log($"Sending animation complete: {animationName}");
        
        SendToWeb("animationComplete", new { 
            animationName = animationName,
            timestamp = System.DateTime.Now.ToString()
        });
    }
    
    public void SendBoardWriteComplete()
    {
        if (enableDebugLogs)
            Debug.Log("Sending board write complete");
        
        SendToWeb("boardWriteComplete", new { 
            timestamp = System.DateTime.Now.ToString()
        });
    }
    
    // Called from JavaScript
    public void ReceiveFromWeb(string message)
    {
        if (enableDebugLogs)
            Debug.Log($"Received from Web: {message}");
        
        try
        {
            var data = JsonUtility.FromJson<WebMessage>(message);
            HandleWebMessage(data);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error parsing web message: {e.Message}");
        }
    }
    
    private void HandleWebMessage(WebMessage message)
    {
        switch (message.action)
        {
            case "pong":
                if (enableDebugLogs)
                    Debug.Log("Ping-pong test successful!");
                break;
                
            case "getSequence":
                if (enableDebugLogs)
                    Debug.Log($"Received getSequence command for sequence: {message.sequenceId}");
                break;
                
            case "lectureControl":
                if (enableDebugLogs)
                    Debug.Log($"Received lecture control: {message.control} = {message.value}");
                break;
                
            case "speak":
                if (enableDebugLogs)
                    Debug.Log($"Received speak command: {message.text}");
                break;
                
            case "writeOnBoard":
                if (enableDebugLogs)
                    Debug.Log($"Received write on board command: {message.text}");
                break;
                
            case "playAnimation":
                if (enableDebugLogs)
                    Debug.Log($"Received play animation command: {message.animationName}");
                break;
        }
    }
    
    private void SendToWeb(string action, object data)
    {
        var message = new WebMessage
        {
            action = action,
            data = data
        };
        
        string json = JsonUtility.ToJson(message);
        
        #if UNITY_WEBGL && !UNITY_EDITOR
        SendMessageToReact(json);
        #else
        Debug.Log($"Would send to web: {json}");
        #endif
    }
    
    // Public methods for testing from Unity Inspector
    [ContextMenu("Send Ping Test")]
    public void TestPing()
    {
        SendPingTest();
    }
    
    [ContextMenu("Send Teacher Ready")]
    public void TestTeacherReady()
    {
        SendTeacherReady();
    }
    
    [ContextMenu("Send Sequence Complete")]
    public void TestSequenceComplete()
    {
        SendSequenceComplete(1);
    }
}