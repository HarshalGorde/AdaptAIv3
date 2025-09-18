import 'dotenv/config';

export default async function handler(req, res) {
  if (req.method !== 'POST') {
    res.status(405).json({ error: 'Method not allowed' });
    return;
  }

  const { action, data } = req.body;

  try {
    switch (action) {
      case 'ping':
        // Simple ping-pong test
        res.json({
          success: true,
          message: 'Pong from Next.js!',
          timestamp: new Date().toISOString(),
          receivedData: data,
        });
        break;

      case 'teacherReady':
        // Unity teacher is ready to receive instructions
        res.json({
          success: true,
          message: 'Teacher ready acknowledged',
          teacherId: data.teacherId || 'default-teacher',
          capabilities: [
            'speak',
            'writeOnBoard', 
            'playAnimation',
            'gesture',
            'pointAtBoard',
            'walkToBoard',
            'turnToAudience'
          ],
        });
        break;

      case 'lectureControl':
        // Handle play/pause/resume/speed control
        const { control, value } = data;
        res.json({
          success: true,
          control,
          value,
          message: `Lecture ${control} set to ${value}`,
        });
        break;

      case 'studentQuestion':
        // Handle student interruption/question
        res.json({
          success: true,
          questionId: data.questionId,
          response: 'Question received, teacher will respond',
          priority: data.priority || 'normal',
        });
        break;

      case 'getLectureData':
        // Return lecture content and sequences
        const lectureData = {
          title: data.title || 'Sample Lecture',
          sequences: [
            {
              id: 1,
              title: 'Introduction',
              steps: [
                {
                  command: 'speak',
                  data: { text: 'Welcome to today\'s lecture on mathematics.' }
                },
                {
                  command: 'writeOnBoard',
                  data: { text: 'Mathematics', position: { x: 0, y: 0 } }
                },
                {
                  command: 'playAnimation',
                  data: { animationName: 'wave', duration: 2 }
                }
              ]
            }
          ]
        };
        res.json({
          success: true,
          lectureData,
        });
        break;

      default:
        res.status(400).json({
          success: false,
          error: `Unknown action: ${action}`,
        });
    }
  } catch (error) {
    console.error('Error handling Unity communication:', error);
    res.status(500).json({
      success: false,
      error: error.message,
    });
  }
}
