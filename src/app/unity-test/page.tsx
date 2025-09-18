"use client";

import { useEffect, useState } from 'react';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';

export default function UnityTestPage() {
  const [messages, setMessages] = useState<string[]>([]);
  const [isUnityLoaded, setIsUnityLoaded] = useState(false);

  const addMessage = (message: string) => {
    setMessages(prev => [...prev.slice(-9), `${new Date().toLocaleTimeString()}: ${message}`]);
  };

  // Handle Unity messages via your custom event system
  useEffect(() => {
    const handleUnityMessage = (event: CustomEvent) => {
      try {
        const message = event.detail;
        const data = JSON.parse(message);
        addMessage(`Unity → Web: ${data.action}`);
        
        // Handle ping-pong test
        if (data.action === 'ping') {
          setTimeout(() => {
            sendToUnity('pong', { message: 'Pong from Next.js!' });
          }, 1000);
        }
      } catch (error) {
        addMessage(`Error parsing Unity message: ${error}`);
      }
    };

    // Listen for Unity messages
    window.addEventListener('UnityToReact', handleUnityMessage as EventListener);
    
    // Simulate Unity loading
    setTimeout(() => {
      setIsUnityLoaded(true);
      addMessage('Unity WebGL loaded (simulated)');
      
      // Simulate Unity sending a ping
      setTimeout(() => {
        const pingEvent = new CustomEvent('UnityToReact', {
          detail: JSON.stringify({
            action: 'ping',
            data: { message: 'Hello from Unity!' }
          })
        });
        window.dispatchEvent(pingEvent);
      }, 2000);
    }, 1000);
    
    // Cleanup
    return () => {
      window.removeEventListener('UnityToReact', handleUnityMessage as EventListener);
    };
  }, []);

  const sendToUnity = (action: string, data: any) => {
    addMessage(`Web → Unity: ${action}`);
    
    // In a real Unity WebGL build, this would call:
    // unityInstance.SendMessage('CommunicationManager', 'ReceiveFromWeb', JSON.stringify({ action, data }));
    
    // For testing, we'll simulate Unity responding
    setTimeout(() => {
      const responseEvent = new CustomEvent('UnityToReact', {
        detail: JSON.stringify({
          action: 'response',
          data: { received: action, timestamp: new Date().toISOString() }
        })
      });
      window.dispatchEvent(responseEvent);
    }, 500);
  };

  const testPingPong = () => {
    sendToUnity('ping', { message: 'Test ping from web!' });
  };

  const testTeacherReady = () => {
    sendToUnity('teacherReady', { teacherId: 'test-teacher' });
  };

  const testSequence = () => {
    sendToUnity('getSequence', { sequenceId: 1 });
  };

  return (
    <div className="min-h-screen bg-background p-6">
      <div className="max-w-4xl mx-auto">
        <h1 className="text-3xl font-bold mb-6">Unity WebGL Communication Test</h1>
        
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          {/* Test Controls */}
          <Card>
            <CardHeader>
              <CardTitle>Test Controls</CardTitle>
            </CardHeader>
            <CardContent className="space-y-4">
              <div className="space-y-2">
                <Button 
                  onClick={testPingPong}
                  disabled={!isUnityLoaded}
                  className="w-full"
                >
                  Test Ping-Pong
                </Button>
                <Button 
                  onClick={testTeacherReady}
                  disabled={!isUnityLoaded}
                  className="w-full"
                  variant="outline"
                >
                  Test Teacher Ready
                </Button>
                <Button 
                  onClick={testSequence}
                  disabled={!isUnityLoaded}
                  className="w-full"
                  variant="outline"
                >
                  Test Sequence Load
                </Button>
              </div>
              
              <div className="text-sm text-muted-foreground">
                <p>Status: {isUnityLoaded ? '✅ Unity Loaded' : '⏳ Loading...'}</p>
                <p>Communication: Custom Events (UnityToReact)</p>
                <p>Bridge: WebAppBridge.jslib</p>
              </div>
            </CardContent>
          </Card>

          {/* Communication Log */}
          <Card>
            <CardHeader>
              <CardTitle>Communication Log</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="h-64 overflow-y-auto bg-gray-50 rounded p-3 text-xs font-mono">
                {messages.length === 0 ? (
                  <p className="text-muted-foreground">No messages yet...</p>
                ) : (
                  messages.map((msg, index) => (
                    <div key={index} className="mb-1">
                      {msg}
                    </div>
                  ))
                )}
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Integration Instructions */}
        <Card className="mt-6">
          <CardHeader>
            <CardTitle>Integration Instructions</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-4 text-sm">
              <div>
                <h4 className="font-semibold">1. Unity Setup:</h4>
                <ul className="list-disc list-inside ml-4 space-y-1">
                  <li>Add <code>CommunicationManager.cs</code> to your Unity project</li>
                  <li>Ensure <code>WebAppBridge.jslib</code> is in <code>Assets/Plugins/WebGL/</code></li>
                  <li>Build for WebGL and place in <code>/public/unity-teacher/</code></li>
                </ul>
              </div>
              
              <div>
                <h4 className="font-semibold">2. Communication Flow:</h4>
                <ul className="list-disc list-inside ml-4 space-y-1">
                  <li>Unity calls <code>SendMessageToReact(json)</code></li>
                  <li>WebAppBridge.jslib dispatches <code>UnityToReact</code> event</li>
                  <li>Next.js listens for events and handles messages</li>
                  <li>Next.js calls <code>unityInstance.SendMessage()</code> to respond</li>
                </ul>
              </div>
              
              <div>
                <h4 className="font-semibold">3. Test Commands:</h4>
                <ul className="list-disc list-inside ml-4 space-y-1">
                  <li><code>ping</code> - Basic connectivity test</li>
                  <li><code>teacherReady</code> - Initialize 3D teacher</li>
                  <li><code>getSequence</code> - Load lecture sequence</li>
                </ul>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
