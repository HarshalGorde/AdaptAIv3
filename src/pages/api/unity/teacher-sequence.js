import 'dotenv/config';

export default async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Method not allowed' });
    return;
  }

  console.log('Received request body:', JSON.stringify(req.body, null, 2));
  
  const { sequenceId, command, data } = req.body;
  
  console.log('Parsed values:', { sequenceId, command, data });

  try {
    // Handle different teacher commands
    switch (command) {
      case 'speak':
        // Generate TTS audio for the text
        const ttsResponse = await fetch(`${process.env.NEXT_PUBLIC_BASE_URL || 'http://localhost:9002'}/api/tts`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
          },
          body: JSON.stringify({
            text: data.text,
            languageCode: data.languageCode || 'en-IN',
            voiceName: data.voiceName || 'anushka',
            speakingRate: data.speakingRate || 1.0,
            pitch: data.pitch || 0.0,
            loudness: data.loudness || 1.0,
          }),
        });

        if (!ttsResponse.ok) {
          throw new Error('Failed to generate TTS audio');
        }

        const audioBuffer = await ttsResponse.arrayBuffer();
        const audioBase64 = Buffer.from(audioBuffer).toString('base64');

        res.json({
          success: true,
          sequenceId,
          command,
          audioData: audioBase64,
          audioUrl: `data:audio/wav;base64,${audioBase64}`,
          duration: data.estimatedDuration || 5, // Default 5 seconds
        });
        break;

      case 'writeOnBoard':
        res.json({
          success: true,
          sequenceId,
          command,
          text: data.text,
          position: data.position || { x: 0, y: 0 },
          fontSize: data.fontSize || 24,
          color: data.color || '#000000',
        });
        break;

      case 'playAnimation':
        res.json({
          success: true,
          sequenceId,
          command,
          animationName: data.animationName,
          duration: data.duration || 3,
          loop: data.loop || false,
        });
        break;

      case 'getSequence':
        // Return a complete sequence for the teacher
        const sequence = {
          id: sequenceId || data?.sequenceId || 1,
          title: data?.title || 'Lecture Sequence',
          steps: data?.steps || [
            {
              stepId: 1,
              command: 'speak',
              data: {
                text: 'Welcome to the lecture!',
                languageCode: 'en-IN',
                voiceName: 'abhilash'
              },
              duration: 3,
              sequenceId: sequenceId || data?.sequenceId || 1
            },
            {
              stepId: 2,
              command: 'writeOnBoard',
              data: {
                text: 'Introduction to AI',
                position: { x: 0, y: 0 },
                fontSize: 24,
                color: '#000000'
              },
              duration: 2,
              sequenceId: sequenceId || data?.sequenceId || 1
            },
            {
              stepId: 3,
              command: 'playAnimation',
              data: {
                animationName: 'wave',
                duration: 2,
                loop: false
              },
              duration: 2,
              sequenceId: sequenceId || data?.sequenceId || 1
            }
          ],
          totalDuration: data?.totalDuration || 60,
        };
        res.json({
          success: true,
          sequence,
        });
        break;

      default:
        res.status(400).json({
          success: false,
          error: `Unknown command: ${command}`,
        });
    }
  } catch (error) {
    console.error('Error handling teacher sequence:', error);
    console.error('Request body was:', JSON.stringify(req.body, null, 2));
    res.status(500).json({
      success: false,
      error: error.message,
    });
  }
}
