using System;
using UnityEngine;

public static class WavUtility
{
    public static AudioClip ToAudioClip(byte[] wavData, string name)
    {
        try
        {
            // Parse WAV header
            int headerSize = 44;
            if (wavData.Length < headerSize)
            {
                Debug.LogError("WavUtility: Invalid WAV data - too short");
                return null;
            }
            
            // Check for WAV signature
            string signature = System.Text.Encoding.ASCII.GetString(wavData, 0, 4);
            if (signature != "RIFF")
            {
                Debug.LogError("WavUtility: Invalid WAV signature");
                return null;
            }
            
            // Get audio format info
            int sampleRate = BitConverter.ToInt32(wavData, 24);
            int channels = BitConverter.ToInt16(wavData, 22);
            int bitsPerSample = BitConverter.ToInt16(wavData, 34);
            
            // Find data chunk
            int dataOffset = 44;
            int dataSize = wavData.Length - dataOffset;
            
            // Convert bytes to float samples
            float[] samples = ConvertBytesToFloatSamples(wavData, dataOffset, dataSize, bitsPerSample);
            
            // Create AudioClip
            AudioClip clip = AudioClip.Create(name, samples.Length / channels, channels, sampleRate, false);
            clip.SetData(samples, 0);
            
            return clip;
        }
        catch (Exception e)
        {
            Debug.LogError($"WavUtility: Error creating AudioClip: {e.Message}");
            return null;
        }
    }
    
    private static float[] ConvertBytesToFloatSamples(byte[] data, int offset, int length, int bitsPerSample)
    {
        int sampleCount = length / (bitsPerSample / 8);
        float[] samples = new float[sampleCount];
        
        if (bitsPerSample == 16)
        {
            for (int i = 0; i < sampleCount; i++)
            {
                int byteIndex = offset + (i * 2);
                if (byteIndex + 1 < data.Length)
                {
                    short sample = (short)((data[byteIndex + 1] << 8) | data[byteIndex]);
                    samples[i] = sample / 32768.0f;
                }
            }
        }
        else if (bitsPerSample == 8)
        {
            for (int i = 0; i < sampleCount; i++)
            {
                int byteIndex = offset + i;
                if (byteIndex < data.Length)
                {
                    samples[i] = (data[byteIndex] - 128) / 128.0f;
                }
            }
        }
        else
        {
            Debug.LogError($"WavUtility: Unsupported bits per sample: {bitsPerSample}");
            return new float[0];
        }
        
        return samples;
    }
}
