using System;
using System.IO;
using UnityEngine;

public static class AudioUtils
{
    public static byte[] AudioClipToPCM16(AudioClip clip)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        Int16[] intData = new Int16[samples.Length];
        byte[] bytes = new byte[samples.Length * 2];

        const float rescaleFactor = 32767;
        for (int i = 0; i < samples.Length; i++)
        {
            intData[i] = (short)(samples[i] * rescaleFactor);
            BitConverter.GetBytes(intData[i]).CopyTo(bytes, i * 2);
        }

        return bytes;
    }

    public static string ToBase64(AudioClip clip)
    {
        byte[] pcm16 = AudioClipToPCM16(clip);
        return Convert.ToBase64String(pcm16);
    }
}
