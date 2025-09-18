// Unity WebGL Communication Bridge
// This file should be included in your Unity WebGL build

var UnityWebGLBridge = {
    // Unity instance reference
    unityInstance: null,
    
    // Initialize the bridge
    init: function(unityInstance) {
        this.unityInstance = unityInstance;
        console.log('Unity WebGL Bridge initialized');
        
        // Listen for Unity messages via custom events
        window.addEventListener('UnityToReact', this.handleUnityMessage.bind(this));
    },
    
    // Send message to Unity
    sendToUnity: function(gameObject, method, value) {
        if (this.unityInstance) {
            this.unityInstance.SendMessage(gameObject, method, value);
        } else {
            console.error('Unity instance not available');
        }
    },
    
    // Handle Unity messages from custom events
    handleUnityMessage: function(event) {
        try {
            const message = event.detail;
            const data = JSON.parse(message);
            console.log('Received from Unity:', data);
            
            // Handle different message types
            switch (data.action) {
                case 'pong':
                    console.log('Ping-pong test successful!');
                    break;
                case 'teacherReady':
                    console.log('3D Teacher is ready!');
                    break;
                case 'sequenceComplete':
                    console.log(`Sequence ${data.sequenceId} completed`);
                    break;
                case 'speechComplete':
                    console.log('Speech completed');
                    break;
                case 'animationComplete':
                    console.log('Animation completed');
                    break;
                case 'boardWriteComplete':
                    console.log('Board writing completed');
                    break;
            }
            
            // Call global handler if it exists
            if (window.receiveFromUnity) {
                window.receiveFromUnity(message);
            }
        } catch (error) {
            console.error('Error parsing Unity message:', error);
        }
    },
    
    // Legacy method for backward compatibility
    receiveFromUnity: function(message) {
        this.handleUnityMessage({ detail: message });
    },
    
    // API communication helpers
    apiCall: async function(endpoint, data) {
        try {
            const response = await fetch(`http://localhost:9002/api/unity/${endpoint}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data)
            });
            
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            
            return await response.json();
        } catch (error) {
            console.error('API call failed:', error);
            return { success: false, error: error.message };
        }
    },
    
    // Teacher sequence management
    loadSequence: async function(sequenceId) {
        const result = await this.apiCall('teacher-sequence', {
            sequenceId: sequenceId,
            command: 'getSequence',
            data: { sequenceId: sequenceId }
        });
        
        if (result.success) {
            this.sendToUnity('CommunicationManager', 'ReceiveFromWeb', JSON.stringify({
                action: 'sequenceLoaded',
                data: result.sequence
            }));
        }
        
        return result;
    },
    
    // Generate TTS audio
    generateSpeech: async function(text, options = {}) {
        const result = await this.apiCall('teacher-sequence', {
            command: 'speak',
            data: {
                text: text,
                languageCode: options.languageCode || 'en-IN',
                voiceName: options.voiceName || 'anushka',
                speakingRate: options.speakingRate || 1.0,
                pitch: options.pitch || 0.0,
                loudness: options.loudness || 1.0
            }
        });
        
        if (result.success) {
            this.sendToUnity('CommunicationManager', 'ReceiveFromWeb', JSON.stringify({
                action: 'speechGenerated',
                data: {
                    audioData: result.audioData,
                    audioUrl: result.audioUrl,
                    duration: result.duration
                }
            }));
        }
        
        return result;
    },
    
    // Lecture control
    controlLecture: function(control, value) {
        this.sendToUnity('CommunicationManager', 'ReceiveFromWeb', JSON.stringify({
            action: 'lectureControl',
            data: { control: control, value: value }
        }));
    },
    
    // Ping-pong test
    ping: function() {
        this.sendToUnity('CommunicationManager', 'ReceiveFromWeb', JSON.stringify({
            action: 'ping',
            data: { message: 'Ping from JavaScript!' }
        }));
    }
};

// Global functions for Unity to call
window.SendMessage = function(gameObject, method, value) {
    UnityWebGLBridge.sendToUnity(gameObject, method, value);
};

// Make the bridge globally available
window.UnityWebGLBridge = UnityWebGLBridge;

// Auto-initialize when Unity is ready
window.addEventListener('load', function() {
    // This will be called when Unity WebGL loads
    console.log('Unity WebGL Bridge ready');
});

// Example usage in your Unity WebGL build:
/*
// In your Unity build's index.html, add:
<script src="unity-bridge.js"></script>
<script>
    // Initialize when Unity is ready
    createUnityInstance(canvas, config).then(function(unityInstance) {
        UnityWebGLBridge.init(unityInstance);
        // Test ping-pong
        setTimeout(() => {
            UnityWebGLBridge.ping();
        }, 1000);
    });
</script>
*/
