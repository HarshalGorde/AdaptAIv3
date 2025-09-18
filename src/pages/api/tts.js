import 'dotenv/config';
import { SarvamAIClient } from 'sarvamai';

export default async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Method not allowed' });
    return;
  }

  const { 
    text, 
    languageCode = 'hi-IN', 
    voiceName = 'abhilash', 
    speakingRate = 1.0,
    pitch = 0.0,
    loudness = 1.0,
    speechSampleRate = 22050,
    enablePreprocessing = true,
    outputAudioCodec = 'wav'
  } = req.body;

  if (!text) {
    res.status(400).json({ error: 'Text is required' });
    return;
  }

  const apiKey = process.env.SARVAM_API_KEY;
  if (!apiKey) {
    res.status(500).json({ 
      error: 'Sarvam API key is not configured. Please set SARVAM_API_KEY in your environment variables.' 
    });
    return;
  }

  try {
    const client = new SarvamAIClient({
      apiSubscriptionKey: apiKey
    });

    const response = await client.textToSpeech.convert({
      text,
      target_language_code: languageCode,
      speaker: voiceName,
      pitch,
      pace: speakingRate,
      loudness,
      speech_sample_rate: speechSampleRate,
      enable_preprocessing: enablePreprocessing,
      model: 'bulbul:v2'
    });

    // Sarvam API returns audios array, get the first audio
    const audioData = response.audios[0];
    if (!audioData) {
      throw new Error('No audio data received from Sarvam API');
    }
    
    res.setHeader('Content-Type', 'audio/wav');
    res.send(Buffer.from(audioData, 'base64'));
  } catch (error) {
    console.error('Error calling Sarvam TTS API:', error);
    res.status(500).json({ 
      error: error.message || 'Failed to generate speech with Sarvam AI' 
    });
  }
}
