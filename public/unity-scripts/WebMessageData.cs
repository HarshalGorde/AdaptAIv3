using System;

[System.Serializable]
public class WebMessage
{
    public string action;
    public string message; // For ping/pong messages
    public object data;
    public int sequenceId;
    public string control;
    public float value;
    public string text;
    public string animationName;
}

[System.Serializable]
public class APIResponse
{
    public bool success;
    public SequenceData sequence;
}

[System.Serializable]
public class SequenceData
{
    public int id;
    public string title;
    public StepData[] steps;
    public float totalDuration;
}

[System.Serializable]
public class StepData
{
    public int stepId;
    public string command;
    public StepContentData data;
    public float duration;
    public int sequenceId;
}

[System.Serializable]
public class StepContentData
{
    public string text;
    public string animationName;
    public string languageCode;
    public string voiceName;
    public float pitch;
    public float pace;
    public float loudness;
    public int speechSampleRate;
    public bool enablePreprocessing;
    public string outputAudioCodec;
}

[System.Serializable]
public class SpeechResponse
{
    public bool success;
    public string audioData;
    public string audioUrl;
    public float duration;
}

[System.Serializable]
public class AudioData
{
    public string audioUrl;
    public string text;
    public string testId;
    
    public override string ToString()
    {
        return $"AudioData: audioUrl={audioUrl}, text={text}, testId={testId}";
    }
}