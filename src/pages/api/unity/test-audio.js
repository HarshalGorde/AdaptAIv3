export default async function handler(req, res) {
  if (req.method !== 'GET') {
    res.status(405).json({ error: 'Method not allowed' });
    return;
  }

  try {
    // Generate a simple test audio using TTS
    const testText = "Hello, this is a test audio for Unity WebGL communication.";
    
    // Call our TTS API to generate audio
    const ttsResponse = await fetch(`${process.env.NEXT_PUBLIC_BASE_URL || 'http://localhost:9002'}/api/tts`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        text: testText,
        languageCode: 'en-IN',
        voiceName: 'anushka',
        enablePreprocessing: true
      }),
    });

    if (!ttsResponse.ok) {
      throw new Error('TTS generation failed');
    }

    // Get the audio data
    const audioBuffer = await ttsResponse.arrayBuffer();
    
    // Set headers for audio response
    res.setHeader('Content-Type', 'audio/wav');
    res.setHeader('Content-Length', audioBuffer.byteLength);
    res.setHeader('Cache-Control', 'public, max-age=3600'); // Cache for 1 hour
    
    // Send the audio data
    res.send(Buffer.from(audioBuffer));

  } catch (error) {
    console.error('Error generating test audio:', error);
    res.status(500).json({
      success: false,
      error: error.message || 'Failed to generate test audio'
    });
  }
}
