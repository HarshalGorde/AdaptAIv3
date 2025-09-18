"use client";

import React, { useEffect, useRef, useState } from 'react';
import { useSearchParams } from 'next/navigation';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Play, Pause, Square, Volume2, Settings } from 'lucide-react';

declare global {
  interface Window {
    SendMessage: (gameObject: string, method: string, value: string) => void;
    unityInstance: any;
    createUnityInstance: (
      canvas: HTMLCanvasElement,
      config: {
        dataUrl: string;
        frameworkUrl: string;
        codeUrl: string;
        streamingAssetsUrl: string;
        companyName: string;
        productName: string;
        productVersion: string;
      },
      onProgress: (progress: number) => void
    ) => Promise<any>;
  }
}

export default function UnityTeacherPage() {
  const unityContainerRef = useRef<HTMLDivElement>(null);
  const [isUnityLoaded, setIsUnityLoaded] = useState(false);
  const [isPlaying, setIsPlaying] = useState(false);
  const [currentSequence, setCurrentSequence] = useState(1);
  const [lectureSpeed, setLectureSpeed] = useState(1.0);
  const [messages, setMessages] = useState<string[]>([]);
  const [lectureData, setLectureData] = useState<any>(null);
  const searchParams = useSearchParams();

  // Unity WebGL communication functions
  const sendToUnity = (action: string, data: any) => {
    if (window.unityInstance) {
      const message = JSON.stringify({ action, data });
      addMessage(`Sending to Unity: ${message}`);
      window.unityInstance.SendMessage('CommunicationManager', 'ReceiveFromWeb', message);
      addMessage(`Sent to Unity: ${action}`);
    } else {
      addMessage('Unity instance not available');
    }
  };

  const addMessage = (message: string) => {
    setMessages((prev: string[]) => [...prev.slice(-9), `${new Date().toLocaleTimeString()}: ${message}`]);
  };

  // Load lecture data by ID
  useEffect(() => {
    const lectureId = searchParams?.get('lectureId');
    if (lectureId) {
      loadLectureById(lectureId);
    }
  }, [searchParams]);

  const loadLectureById = async (lectureId: string) => {
    try {
      addMessage(`Loading lecture: ${lectureId}`);
      const response = await fetch(`/api/unity/get-lecture?lectureId=${lectureId}`);
      
      if (response.ok) {
        const data = await response.json();
        setLectureData(data);
        addMessage(`Loaded lecture: ${data.sequence?.title || 'Untitled'}`);
        
        // Send lecture data to Unity if it's loaded
        if (window.unityInstance) {
          sendToUnity('loadSequence', { sequence: data.sequence });
        }
      } else {
        const error = await response.json();
        addMessage(`Error loading lecture: ${error.error}`);
      }
    } catch (error) {
      addMessage(`Error loading lecture: ${error}`);
    }
  };

  // Unity WebGL loader
  useEffect(() => {
    const loadUnity = async () => {
      try {
        addMessage('Loading Unity WebGL...');
        
        // Load the Unity loader script
        const script = document.createElement('script');
        script.src = '/unity-teacher/AdaptAI1.loader.js';
        
        script.onload = async () => {
          addMessage('Unity loader script loaded');
          
          try {
            // Check if createUnityInstance is available
            if (typeof window.createUnityInstance === 'undefined') {
              addMessage('createUnityInstance not found, trying alternative...');
              // Try to access it from the global scope
              if (typeof (window as any).createUnityInstance !== 'undefined') {
                (window as any).createUnityInstance = (window as any).createUnityInstance;
              } else {
                addMessage('Unity loader not properly initialized');
                return;
              }
            }

            // Create Unity instance
            const canvas = document.getElementById('unity-canvas') as HTMLCanvasElement;
            if (!canvas) {
              addMessage('Unity canvas not found');
              return;
            }

            addMessage('Creating Unity instance...');
            const instance = await window.createUnityInstance(canvas, {
              dataUrl: '/unity-teacher/AdaptAI1.data',
              frameworkUrl: '/unity-teacher/AdaptAI1.framework.js',
              codeUrl: '/unity-teacher/AdaptAI1.wasm',
              streamingAssetsUrl: '/unity-teacher/StreamingAssets',
              companyName: 'AdaptAI',
              productName: '3D Teacher',
              productVersion: '1.0',
            }, (progress: number) => {
              addMessage(`Loading progress: ${Math.round(progress * 100)}%`);
            });

            // Store Unity instance globally
            window.unityInstance = instance;
            setIsUnityLoaded(true);
            addMessage('Unity WebGL loaded successfully!');
            
            // Hide the loading overlay
            const overlay = document.querySelector('.absolute.inset-0.flex.items-center.justify-center.bg-gray-100');
            if (overlay) {
              (overlay as HTMLElement).style.display = 'none';
            }
            
            // Send initial ping to Unity
            setTimeout(() => {
              sendToUnity('ping', { message: 'Hello from Next.js!' });
              
              // Send lecture data if available
              if (lectureData) {
                sendToUnity('loadSequence', { sequence: lectureData.sequence });
              }
            }, 1000);
            
          } catch (error) {
            addMessage(`Error creating Unity instance: ${error}`);
          }
        };
        
        script.onerror = () => {
          addMessage('Failed to load Unity loader script');
        };
        
        document.head.appendChild(script);
      } catch (error) {
        addMessage(`Error loading Unity: ${error}`);
      }
    };

    loadUnity();
  }, []);

  // Handle messages from Unity via custom events
  useEffect(() => {
    const handleUnityMessage = (event: CustomEvent) => {
      try {
        const message = event.detail;
        const data = JSON.parse(message);
        addMessage(`Received from Unity: ${data.action}`);
        
        switch (data.action) {
          case 'pong':
            addMessage('Ping-pong test successful!');
            break;
          case 'teacherReady':
            addMessage('3D Teacher is ready!');
            break;
          case 'sequenceComplete':
            addMessage(`Sequence ${data.sequenceId} completed`);
            break;
          case 'speechComplete':
            addMessage('Speech completed');
            break;
          case 'animationComplete':
            addMessage('Animation completed');
            break;
          case 'boardWriteComplete':
            addMessage('Board writing completed');
            break;
          case 'audioComplete':
            addMessage(`Audio completed: ${data.text || 'Unknown'}`);
            break;
          case 'audioStarted':
            addMessage(`Audio started: ${data.text || 'Unknown'}`);
            break;
          case 'audioError':
            addMessage(`Audio error: ${data.error || 'Unknown error'}`);
            break;
        }
      } catch (error) {
        addMessage(`Error parsing Unity message: ${error}`);
      }
    };

    // Listen for Unity messages via custom events
    window.addEventListener('UnityToReact', handleUnityMessage as EventListener);
    
    // Cleanup
    return () => {
      window.removeEventListener('UnityToReact', handleUnityMessage as EventListener);
    };
  }, []);

  const handlePlayPause = () => {
    if (isPlaying) {
      sendToUnity('lectureControl', { control: 'pause' });
      setIsPlaying(false);
    } else {
      sendToUnity('lectureControl', { control: 'play' });
      setIsPlaying(true);
    }
  };

  const handleStop = () => {
    sendToUnity('lectureControl', { control: 'stop' });
    setIsPlaying(false);
    setCurrentSequence(1);
  };

  const handleSpeedChange = (speed: number) => {
    setLectureSpeed(speed);
    sendToUnity('lectureControl', { control: 'speed', value: speed });
  };

  const loadLectureSequence = (sequenceId: number) => {
    setCurrentSequence(sequenceId);
    addMessage(`Requesting sequence ${sequenceId} from API directly...`);
    
    // Test direct API call
    fetch('/api/unity/teacher-sequence', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        sequenceId: sequenceId,
        command: 'getSequence',
        data: { sequenceId: sequenceId }
      })
    })
    .then(res => res.json())
    .then(data => {
      addMessage(`API Response: ${JSON.stringify(data)}`);
    })
    .catch(err => {
      addMessage(`API Error: ${err.message}`);
    });
    
    // Also try Unity communication
    sendToUnity('getSequence', { sequenceId });
  };

  const testAudioPlayback = () => {
    addMessage('Testing audio playback...');
    
    // Send test audio URL to Unity
    const audioUrl = '/api/unity/test-audio';
    const testId = Math.random().toString(36).substr(2, 8);
    
    const audioData = { 
      audioUrl: audioUrl,
      text: "Hello, this is a test audio for Unity WebGL communication.",
      testId: testId
    };
    
    addMessage(`Sending audio test ID: ${testId}`);
    addMessage(`Audio data: ${JSON.stringify(audioData)}`);
    
    sendToUnity('playAudio', audioData);
    
    addMessage(`Sent audio URL to Unity: ${audioUrl}`);
  };

  const testBoardText = () => {
    addMessage('Testing board text display...');
    
    // Send test board text to Unity
    sendToUnity('writeOnBoard', { 
      text: "This is a test message for the whiteboard!"
    });
    
    addMessage('Sent board text to Unity');
  };

  const testAudioAPI = async () => {
    addMessage('Testing audio API directly...');
    
    try {
      const response = await fetch('/api/unity/test-audio');
      if (response.ok) {
        addMessage('Audio API test successful!');
        const audioBlob = await response.blob();
        const audioUrl = URL.createObjectURL(audioBlob);
        
        // Play audio in browser
        const audio = new Audio(audioUrl);
        audio.play();
        addMessage('Playing audio in browser...');
      } else {
        addMessage(`Audio API test failed: ${response.status}`);
      }
    } catch (error) {
      addMessage(`Audio API test error: ${error}`);
    }
  };

  return (
    <div className="min-h-screen bg-background">
      <div className="container mx-auto p-6">
        <div className="mb-6">
          <h1 className="text-3xl font-bold mb-2">3D AI Teacher</h1>
          <p className="text-muted-foreground">
            Interactive 3D lecturer powered by Unity WebGL and AI
          </p>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Unity WebGL Container */}
          <div className="lg:col-span-2">
            <Card>
              <CardHeader>
                <CardTitle>3D Teacher View</CardTitle>
              </CardHeader>
              <CardContent>
                <div 
                  ref={unityContainerRef}
                  className="w-full h-96 bg-gray-100 rounded-lg flex items-center justify-center border-2 border-dashed border-gray-300 relative"
                >
                  {/* Unity Canvas - always present but hidden until loaded */}
                  <canvas
                    id="unity-canvas"
                    className={`w-full h-full ${isUnityLoaded ? 'block' : 'hidden'}`}
                    style={{ display: isUnityLoaded ? 'block' : 'none' }}
                  />
                  
                  {/* Loading/Ready overlay */}
                  {!isUnityLoaded ? (
                    <div className="absolute inset-0 flex items-center justify-center bg-gray-100">
                      <div className="text-center">
                        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary mx-auto mb-4"></div>
                        <p>Loading Unity WebGL...</p>
                        <p className="text-sm text-muted-foreground mt-2">
                          Place your Unity build in /public/unity-teacher/
                        </p>
                      </div>
                    </div>
                  ) : (
                    <div className="absolute inset-0 flex items-center justify-center bg-gray-100">
                      <div className="text-center">
                        <p className="text-green-600">Unity WebGL Ready!</p>
                        <p className="text-sm text-muted-foreground">
                          Your 3D teacher will appear here
                        </p>
                      </div>
                    </div>
                  )}
                </div>
              </CardContent>
            </Card>
          </div>

          {/* Control Panel */}
          <div className="space-y-6">
            {/* Lecture Controls */}
            <Card>
              <CardHeader>
                <CardTitle>Lecture Controls</CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="flex gap-2">
                  <Button 
                    onClick={handlePlayPause}
                    className="flex-1"
                    disabled={!isUnityLoaded}
                  >
                    {isPlaying ? <Pause className="w-4 h-4 mr-2" /> : <Play className="w-4 h-4 mr-2" />}
                    {isPlaying ? 'Pause' : 'Play'}
                  </Button>
                  <Button 
                    onClick={handleStop}
                    variant="outline"
                    disabled={!isUnityLoaded}
                  >
                    <Square className="w-4 h-4" />
                  </Button>
                </div>

                <div>
                  <label className="text-sm font-medium">Speed</label>
                  <div className="flex gap-2 mt-1">
                    {[0.5, 0.75, 1.0, 1.25, 1.5].map(speed => (
                      <Button
                        key={speed}
                        variant={lectureSpeed === speed ? "default" : "outline"}
                        size="sm"
                        onClick={() => handleSpeedChange(speed)}
                        disabled={!isUnityLoaded}
                      >
                        {speed}x
                      </Button>
                    ))}
                  </div>
                </div>

                <div>
                  <label className="text-sm font-medium">Sequence</label>
                  <div className="flex gap-2 mt-1">
                    {[1, 2, 3, 4, 5].map(seq => (
                      <Button
                        key={seq}
                        variant={currentSequence === seq ? "default" : "outline"}
                        size="sm"
                        onClick={() => loadLectureSequence(seq)}
                        disabled={!isUnityLoaded}
                      >
                        {seq}
                      </Button>
                    ))}
                  </div>
                </div>

                <div>
                  <label className="text-sm font-medium">Test Audio</label>
                  <div className="mt-1">
                    <Button
                      onClick={testAudioPlayback}
                      disabled={!isUnityLoaded}
                      variant="outline"
                      size="sm"
                      className="w-full"
                    >
                      🔊 Test Audio Playback
                    </Button>
                  </div>
                </div>

                <div>
                  <label className="text-sm font-medium">Test Board Text</label>
                  <div className="mt-1">
                    <Button
                      onClick={testBoardText}
                      disabled={!isUnityLoaded}
                      variant="outline"
                      size="sm"
                      className="w-full"
                    >
                      📝 Test Board Text
                    </Button>
                  </div>
                </div>

                <div>
                  <label className="text-sm font-medium">Test Audio API</label>
                  <div className="mt-1">
                    <Button
                      onClick={testAudioAPI}
                      variant="outline"
                      size="sm"
                      className="w-full"
                    >
                      🎵 Test Audio API
                    </Button>
                  </div>
                </div>
              </CardContent>
            </Card>

            {/* Communication Log */}
            <Card>
              <CardHeader>
                <CardTitle>Communication Log</CardTitle>
              </CardHeader>
              <CardContent>
                <div className="h-48 overflow-y-auto bg-gray-50 rounded p-3 text-xs font-mono">
                  {messages.length === 0 ? (
                    <p className="text-muted-foreground">No messages yet...</p>
                  ) : (
                    messages.map((msg: string, index: number) => (
                      <div key={index} className="mb-1">
                        {msg}
                      </div>
                    ))
                  )}
                </div>
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  );
}
