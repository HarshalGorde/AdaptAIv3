# Unity Setup Guide for Streaming Audio System

## Quick Setup Steps

### 1. Create GameObjects
Create these empty GameObjects in your Unity scene:

1. **TTSClient** (name it exactly "TTSClient")
   - Add `UnityTTSClient.cs` script
   - Set your Sarvam AI API key in the inspector

2. **StreamingAudioManager** 
   - Add `StreamingAudioManager.cs` script
   - In the inspector, drag the TTSClient GameObject to the "TTS Client" field

3. **CommunicationManager**
   - Add `CommunicationManager.cs` script
   - In the inspector, drag the StreamingAudioManager GameObject to the "Streaming Audio" field

### 2. Configure API Key
In the UnityTTSClient component:
- Set `apiKey` to your Sarvam AI API key
- Or set it via code: `ttsClient.apiKey = "your-api-key-here"`

### 3. Test the Setup
1. Play the scene
2. Check the Unity Console for these messages:
   - ✅ "StreamingAudioManager: UnityTTSClient found successfully"
   - ✅ "UnityTTSClient: Ready for TTS requests"

If you see errors, check the troubleshooting section below.

## Troubleshooting

### Error: "UnityTTSClient not found!"

**Solution 1: Check GameObject Names**
- Make sure the TTSClient GameObject is named exactly "TTSClient"
- Check that the StreamingAudioManager can find it

**Solution 2: Manual Assignment**
- In StreamingAudioManager inspector, drag the TTSClient GameObject to the "TTS Client" field
- This overrides the automatic search

**Solution 3: Check Scripts**
- Ensure UnityTTSClient.cs is attached to the TTSClient GameObject
- Ensure StreamingAudioManager.cs is attached to the StreamingAudioManager GameObject

### Error: "TTS client not available"

**Solution:**
- Check that the TTSClient GameObject is active in the scene
- Verify the UnityTTSClient script is enabled
- Check the Unity Console for any initialization errors

### Error: "API Key not set"

**Solution:**
- Set the API key in the UnityTTSClient inspector
- Or set it via code in the Start() method

## Testing

### 1. Test TTS Client
- Use the "Test Audio Playback" button in Next.js
- Check Unity Console for TTS generation logs

### 2. Test Streaming
- Generate a lecture with multiple steps
- Watch Unity Console for batch download logs
- Verify smooth playback without delays

## Configuration Options

### StreamingAudioManager Settings
- **Batch Size**: Number of audio files to download at once (default: 3)
- **Preload Ahead**: How many steps ahead to preload (default: 2)
- **Max Concurrent Downloads**: Maximum simultaneous downloads (default: 3)

### UnityTTSClient Settings
- **API Key**: Your Sarvam AI API key
- **Base URL**: Sarvam AI endpoint (default: https://api.sarvam.ai/v1/tts/convert)
- **Batch Size**: Files per batch (default: 3)

## Common Issues

### 1. Scripts Not Found
- Make sure all .cs files are in the correct folder
- Check that scripts are properly attached to GameObjects

### 2. References Not Working
- Use the inspector to manually assign references
- Check that GameObject names are correct

### 3. API Errors
- Verify your Sarvam AI API key is correct
- Check that the API endpoint is accessible
- Ensure you have sufficient API credits

### 4. Audio Not Playing
- Check that AudioSource components are properly configured
- Verify that audio clips are being generated successfully
- Check Unity Console for audio-related errors

## Next Steps

1. **Build Unity WebGL** with these scripts
2. **Test with a real lecture** - Generate a lecture and test streaming
3. **Fine-tune settings** - Adjust batch size and preload settings
4. **Add error recovery** - Implement retry logic for failed downloads

## Support

If you're still having issues:
1. Check the Unity Console for detailed error messages
2. Verify all GameObjects are properly configured
3. Test each component individually
4. Check the README_StreamingAudio.md for more details
