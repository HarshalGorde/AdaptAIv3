import 'dotenv/config';
import { ai } from '@/ai/genkit';
import { z } from 'genkit';

const GenerateLectureInputSchema = z.object({
  content: z.string().describe('The topic or content to generate a lecture about'),
  language: z.string().describe('The target language for the lecture'),
  duration: z.number().optional().describe('Duration in minutes (default: 5)'),
});

const GenerateLectureOutputSchema = z.object({
  sequence: z.object({
    id: z.number(),
    title: z.string(),
    steps: z.array(z.object({
      stepId: z.number(),
      command: z.string(),
      data: z.object({
        text: z.string().optional(),
        animationName: z.string().optional(),
        languageCode: z.string().optional(),
        voiceName: z.string().optional(),
        duration: z.number().optional(),
      }),
      duration: z.number(),
      sequenceId: z.number(),
    })),
    totalDuration: z.number(),
  }),
  audioFiles: z.array(z.object({
    stepId: z.number(),
    audioUrl: z.string(),
    duration: z.number(),
  })),
});

const lecturePrompt = ai.definePrompt({
  name: 'generateLecturePrompt',
  input: { schema: GenerateLectureInputSchema },
  output: { schema: GenerateLectureOutputSchema },
  prompt: `You are an AI Director that creates interactive 3D teacher lecture sequences.

Create a {{duration}}-minute lecture sequence about: {{content}}

The lecture should be in {{language}} and follow this structure:

1. Introduction (wave animation + speak)
2. Main concepts with explanations (speak + random animations)
3. Key points written on whiteboard (writeOnBoard + point animation)
4. Examples and demonstrations (speak + animations)
5. Conclusion (speak + wave animation)

**TEXT TYPES:**
- **Speaking Text**: Lengthy explanations, detailed content, full sentences, But engaging
- **Board Text**: Key points, bullet points, short phrases, important terms

**AVAILABLE ANIMATIONS:**
- **"yap"**: Mouth moving while speaking (use for all speak commands)
- **"write"**: Writing on whiteboard (use for writeOnBoard commands)
- **"wave"**: Waving hand (use for greetings, conclusions)
- **"point"**: Pointing to board (use when referencing board content)
- **"idel"**: Idle/neutral position (use for transitions, waiting)

**ANIMATION USAGE:**
- **Speaking**: Always use "yap" animation
- **Board Text**: Always use "write" animation
- **Gestures**: Use "wave" (greeting), "point" (pointing to board)
- **Transitions**: Use "idel" (return to neutral position)

**LECTURE STRUCTURE:**
1. **Introduction** (speak + wave animation)
2. **Main concepts** (speak with yap animation + board text with write animation)
3. **Key points** (board text with write animation + speak with yap animation)
4. **Examples** (speak with yap animation + gestures)
5. **Conclusion** (speak with yap animation + wave animation)

**COMMANDS:**
- "speak": For lengthy explanations (use yap animation)
- "writeOnBoard": For key points on whiteboard (use write animation)
- "playAnimation": For gestures (wave, point, idle)
- "wait": For pauses between sections

**DURATION GUIDELINES:**
- Speaking: 5-15 seconds per step
- Board writing: 2-5 seconds per step
- Gestures: 1-3 seconds per step
- Wait: 1-2 seconds for transitions

**IMPORTANT:** For each step with "speak" or "writeOnBoard" commands, include these data fields:
- languageCode: Use "hi-IN" for Hindi, "en-IN" for English, "bn-IN" for Bengali, etc.
- voiceName: Use "abhilash" for Hindi/other languages, "anushka" for English

Make it engaging and educational with natural pacing.`,
});

export default async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Method not allowed' });
    return;
  }

  try {
    const { content, language, duration = 5 } = req.body;

    if (!content) {
      res.status(400).json({ error: 'Content is required' });
      return;
    }

    // Limit content length to prevent HTTP 431 errors
    const maxContentLength = 2000;
    const truncatedContent = content.length > maxContentLength 
      ? content.substring(0, maxContentLength) + '...' 
      : content;

    console.log(`Generating ${duration}-minute lecture about: ${truncatedContent.substring(0, 100)}... in ${language}`);

    // Generate lecture sequence using AI
    const { output } = await lecturePrompt({
      content: truncatedContent,
      language: language || 'English',
      duration: duration || 5,
    });

    if (!output) {
      throw new Error('Failed to generate lecture sequence');
    }

    // Note: TTS generation is now handled by Unity for streaming
    console.log('Lecture sequence generated - Unity will handle TTS generation with streaming');

    // Store lecture data temporarily and return a reference ID
    const lectureId = `lecture_${Date.now()}_${Math.random().toString(36).substr(2, 9)}`;
    
    // Store in memory (in production, use Redis or database)
    if (!global.lectureCache) {
      global.lectureCache = new Map();
    }
    
    global.lectureCache.set(lectureId, {
      sequence: output.sequence,
      totalDuration: output.sequence.totalDuration,
      createdAt: Date.now(),
      streamingMode: true
    });
    
    // Clean up old lectures (older than 1 hour)
    for (const [id, data] of global.lectureCache.entries()) {
      if (Date.now() - data.createdAt > 3600000) { // 1 hour
        global.lectureCache.delete(id);
      }
    }

    res.json({
      success: true,
      lectureId,
      redirectTo: `/unity-teacher?lectureId=${lectureId}`,
      totalDuration: output.sequence.totalDuration,
      streamingMode: true
    });

  } catch (error) {
    console.error('Error generating lecture:', error);
    res.status(500).json({
      success: false,
      error: error.message || 'Failed to generate lecture',
    });
  }
}
