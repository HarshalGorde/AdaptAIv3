export default async function handler(req, res) {
  if (req.method !== 'GET') {
    res.status(405).json({ error: 'Method not allowed' });
    return;
  }

  try {
    const { lectureId } = req.query;

    if (!lectureId) {
      res.status(400).json({ error: 'Lecture ID is required' });
      return;
    }

    // Check if lecture exists in cache
    if (!global.lectureCache || !global.lectureCache.has(lectureId)) {
      res.status(404).json({ error: 'Lecture not found or expired' });
      return;
    }

    const lectureData = global.lectureCache.get(lectureId);
    
    // Check if lecture is expired (older than 1 hour)
    if (Date.now() - lectureData.createdAt > 3600000) {
      global.lectureCache.delete(lectureId);
      res.status(404).json({ error: 'Lecture expired' });
      return;
    }

    res.json({
      success: true,
      ...lectureData
    });

  } catch (error) {
    console.error('Error retrieving lecture:', error);
    res.status(500).json({
      success: false,
      error: error.message || 'Failed to retrieve lecture'
    });
  }
}
