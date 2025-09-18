# Unity Streaming Audio System Setup

## Overview
This system implements streaming audio generation in Unity, where TTS audio files are generated and downloaded in batches of 3, providing a much faster and more responsive lecture experience.

## Components

### 1. UnityTTSClient.cs
- Handles TTS API calls to Sarvam AI
- Manages audio file downloads and caching
- Converts base64 audio data to Unity AudioClips

### 2. StreamingAudioManager.cs
- Manages the streaming audio queue
- Preloads audio files in batches of 3
- Handles background downloads while playing

### 3. WavUtility.cs
- Converts WAV audio bytes to Unity AudioClips
- Handles different audio formats (8-bit, 16-bit)

### 4. CommunicationManager.cs (Updated)
- Integrates with streaming audio system
- Converts lecture sequences to audio steps

## Setup Instructions

### 1. Add Scripts to Unity
1. Copy all `.cs` files to your Unity project's `Assets/Scripts/` folder
2. Create empty GameObjects for each component:
   - `TTSClient` (attach UnityTTSClient.cs)
   - `StreamingAudioManager` (attach StreamingAudioManager.cs)
   - `CommunicationManager` (attach CommunicationManager.cs)

### 2. Configure API Key
1. In the UnityTTSClient component, set your Sarvam AI API key
2. Or set it via code: `ttsClient.apiKey = "your-api-key-here"`

### 3. Connect Components
1. In CommunicationManager, drag the StreamingAudioManager to the "Streaming Audio" field
2. In StreamingAudioManager, drag the UnityTTSClient to the "TTS Client" field

### 4. Configure Streaming Settings
- **Batch Size**: Number of audio files to download at once (default: 3)
- **Preload Ahead**: How many steps ahead to preload (default: 2)
- **Max Concurrent Downloads**: Maximum simultaneous downloads (default: 3)

## How It Works

### 1. Lecture Loading
1. Next.js generates lecture sequence (text only, no audio)
2. Unity receives sequence data
3. StreamingAudioManager converts steps to AudioSteps
4. TTS generation starts immediately

### 2. Streaming Process
1. **First Batch**: Downloads first 3 audio files
2. **Playback**: Starts playing as soon as first audio is ready
3. **Background**: Continues downloading next batch while playing
4. **Continuous**: Maintains 2-3 ready audio files at all times

### 3. Memory Management
- Only 3 audio files in memory at a time
- Old audio files are destroyed after use
- Automatic cleanup prevents memory leaks

## Benefits

### Performance
- **Faster Startup**: No waiting for all audio files
- **Lower Memory**: Only 3 files in memory vs. entire lecture
- **Responsive**: Lecture starts immediately

### User Experience
- **Instant Playback**: Starts as soon as first audio is ready
- **Smooth Streaming**: Continuous playback with background downloads
- **No Loading Delays**: Users don't wait for audio generation

### Scalability
- **Long Lectures**: Works with lectures of any length
- **Multiple Languages**: Supports all Sarvam AI languages
- **Error Handling**: Continues even if some audio fails

## API Configuration

### Sarvam AI Settings
```csharp
public string apiKey = "YOUR_SARVAM_API_KEY";
public string baseURL = "https://api.sarvam.ai/v1/tts/convert";
```

### Streaming Settings
```csharp
public int batchSize = 3;           // Files per batch
public int preloadAhead = 2;        // Steps ahead to preload
public int maxConcurrentDownloads = 3; // Max simultaneous downloads
```

## Testing

### 1. Test TTS Client
- Use the "Test Audio Playback" button in Next.js
- Check Unity console for TTS generation logs

### 2. Test Streaming
- Generate a lecture with multiple steps
- Watch Unity console for batch download logs
- Verify smooth playback without delays

### 3. Monitor Performance
- Check memory usage during long lectures
- Verify audio files are cleaned up properly
- Test with different batch sizes

## Troubleshooting

### Common Issues
1. **API Key Not Set**: Check UnityTTSClient configuration
2. **Audio Not Playing**: Verify AudioSource component
3. **Memory Issues**: Check batch size and cleanup
4. **Network Errors**: Verify API endpoint and connectivity

### Debug Logs
- Enable debug logs in CommunicationManager
- Check Unity console for detailed information
- Monitor network requests and responses

## Next Steps
1. Build Unity WebGL with these scripts
2. Test with a real lecture
3. Fine-tune batch size and preload settings
4. Add error recovery and retry logic
