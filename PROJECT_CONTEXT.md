# 3D AI Teacher Project - Current Status & Context

## Project Overview
This is a 3D AI Teacher application that integrates Unity WebGL with Next.js to create an interactive educational experience. The teacher can speak using Sarvam AI TTS, write on a whiteboard with synchronized animations, and respond to user controls.

## Architecture
- **Frontend**: Next.js with React
- **3D Engine**: Unity WebGL build
- **TTS Service**: Sarvam AI API
- **Communication**: Custom event system between Unity and Next.js

## What We've Built So Far

### 1. ✅ Next.js Frontend
- Main landing page with content repurposing options
- Language selector (English, Hindi, Odia, etc.)
- "Generate Lecture" option in content dropdown
- Unity teacher page (`/unity-teacher`) for hosting WebGL build
- API endpoints for lecture generation and retrieval

### 2. ✅ Backend Director System
- **Location**: `src/pages/api/unity/generate-lecture.js`
- **Purpose**: AI-powered lecture sequence generation
- **Input**: User topic, language, duration (5-10 minutes)
- **Output**: JSON sequence with steps for speaking, writing, animations
- **Features**: 
  - Generates structured lecture content
  - Stores lecture data in memory cache
  - Returns `lectureId` for retrieval

### 3. ✅ Unity WebGL Integration
- **Communication Bridge**: `WebAppBridge.jslib` for Unity-React communication
- **Communication Manager**: `CommunicationManager.cs` handles web messages
- **Data Structures**: `WebMessageData.cs` defines shared data classes
- **Test System**: `UnityTestManager.cs` for basic communication testing

### 4. ✅ Unity Scripts (Created but needs setup)
- **SequenceDirector.cs**: Parses JSON sequences and executes commands
- **SequenceInterpreter.cs**: Interprets commands and triggers Unity actions
- **UnityTTSClient.cs**: Makes Sarvam AI TTS API calls directly from Unity
- **WavUtility.cs**: Converts WAV bytes to Unity AudioClips
- **StreamingAudioManager.cs**: Manages streaming audio queue and batch downloads

## Current Problem & Solution

### ❌ The Issue
We initially tried to generate all TTS audio files in the Next.js backend, but this caused:
- **Performance Issues**: Long generation times (60+ seconds for 5-minute lectures)
- **User Experience**: Users had to wait for all audio to be generated before starting
- **Memory Issues**: Large data transfer between backend and Unity

### ✅ The Solution
We shifted audio generation to Unity with a streaming approach:
- **Backend**: Only generates lecture sequence (no audio)
- **Unity**: Handles TTS generation and audio playback
- **Streaming**: Downloads 3 audio files at a time, starts playing while downloading next batch
- **Background Processing**: Continuous audio generation without blocking the UI

## Current Status

### ✅ Working
- Lecture generation and sequence creation
- Unity-React communication bridge
- Basic ping-pong communication
- Lecture data storage and retrieval
- Language selection and TTS configuration

### 🔧 Needs Setup
- Unity WebGL build with all scripts attached
- GameObject setup (TTSClient, StreamingAudioManager, CommunicationManager)
- API key configuration for Sarvam AI
- Testing of streaming audio system

### 🚧 In Progress
- Unity TTS client reference issues (partially fixed)
- Streaming audio system integration
- Animation system setup

## Key Files & Their Purpose

### Next.js Backend
- `src/pages/api/unity/generate-lecture.js` - AI Director for lecture generation
- `src/pages/api/unity/get-lecture.js` - Retrieves lecture data by ID
- `src/pages/api/tts.js` - TTS API endpoint (now used by Unity)

### Unity Scripts
- `CommunicationManager.cs` - Main communication handler
- `StreamingAudioManager.cs` - Audio streaming and queue management
- `UnityTTSClient.cs` - Direct TTS API calls from Unity
- `SequenceDirector.cs` - Sequence execution controller
- `SequenceInterpreter.cs` - Command interpreter and action trigger

### Frontend
- `src/app/unity-teacher/page.tsx` - Unity WebGL host page
- `src/components/content-repurposer.tsx` - Content generation interface
- `src/contexts/LanguageContext.tsx` - Language management

## Next Steps for New Developer

### 1. Unity Setup (Priority 1)
- Create GameObjects: TTSClient, StreamingAudioManager, CommunicationManager
- Attach scripts to appropriate GameObjects
- Set API key in UnityTTSClient
- Test basic communication

### 2. Test Streaming System (Priority 2)
- Generate a test lecture
- Verify audio streaming works
- Test batch downloading (3 files at a time)
- Ensure smooth playback

### 3. Animation System (Priority 3)
- Set up 3D teacher character
- Configure animation controller
- Test animation triggers from sequences
- Implement whiteboard text display

### 4. Error Handling (Priority 4)
- Add retry logic for failed audio downloads
- Implement error recovery
- Add user feedback for errors

## Technical Notes

### Communication Flow
1. User selects "Generate Lecture" → Next.js
2. Backend generates sequence → Stores in cache → Returns lectureId
3. Frontend redirects to `/unity-teacher?lectureId=xxx`
4. Unity loads lecture data → Starts streaming audio
5. Unity plays audio while downloading next batch

### Data Flow
- **Sequence**: JSON with steps for speak, write, animate
- **Audio**: Generated by Unity using Sarvam AI API
- **Streaming**: 3 files at a time, background processing
- **Caching**: Lecture data stored in memory (temporary)

### API Keys Required
- Sarvam AI API key for TTS generation
- Set in UnityTTSClient component or via code

## Troubleshooting

### Common Issues
1. **UnityTTSClient not found** - Check GameObject setup and references
2. **Audio not playing** - Verify API key and audio source configuration
3. **Communication errors** - Check WebAppBridge.jslib and message format
4. **Hydration errors** - Add `suppressHydrationWarning` to body tag

### Debug Tools
- Unity Console for detailed logging
- Browser DevTools for web communication
- Test buttons in Unity teacher page

## Project Goals
- Create interactive 3D teacher with synchronized audio and animations
- Implement streaming audio for better performance
- Support multiple languages and voices
- Provide smooth user experience with background processing

---

**Last Updated**: January 2025
**Status**: Backend complete, Unity integration in progress
**Next Milestone**: Working streaming audio system
