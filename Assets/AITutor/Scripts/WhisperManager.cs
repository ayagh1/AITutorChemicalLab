using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class WhisperManager : MonoBehaviour
{
    [Header("Settings")]
    public string apiKey = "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";
    public KeyCode recordKey = KeyCode.Space;
    public int maxRecordingSeconds = 10;
    [Header("References")]
    public AITutorManager tutorManager;
    private AudioClip _clip;
    private bool _recording = false;
    private string _device;

    void Start()
    {
        // List all available microphones
        foreach (string device in Microphone.devices)
        {
            Debug.Log($"Available mic: {device}");
        }

        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone found!");
            return;
        }

        // Use first available device
        _device = Microphone.devices[0];
        Debug.Log($"Using microphone: {_device}");
        Debug.Log("Hold SPACE to record, release to transcribe.");
    }

    void Update()
    {
        // Keyboard input (works on PC and Quest Link)
        if (Input.GetKeyDown(recordKey) && !_recording)
        {
            _recording = true;
            _clip = Microphone.Start(_device, false, maxRecordingSeconds, 44100);
            Debug.Log("Recording started... speak now");
        }

        if (Input.GetKeyUp(recordKey) && _recording)
        {
            _recording = false;
            int position = Microphone.GetPosition(_device);
            if (position < 8000)
            {
                Debug.Log("Too short — speak longer!");
                Microphone.End(_device);
                return;
            }
            Microphone.End(_device);
            Debug.Log("Recording stopped. Sending to Whisper...");
            StartCoroutine(SendToWhisper(_clip));
        }
    }

    IEnumerator SendToWhisper(AudioClip clip)
    {
        // Convert AudioClip to WAV bytes
        byte[] wavData = AudioClipToWav(clip);

        // Build multipart form
        WWWForm form = new WWWForm();
        form.AddBinaryData("file", wavData, "audio.wav", "audio/wav");
        form.AddField("model", "whisper-1");

        // Send to OpenAI
        using UnityWebRequest request = UnityWebRequest.Post(
            "https://api.openai.com/v1/audio/transcriptions", form);
        request.SetRequestHeader("Authorization", $"Bearer {apiKey}");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"Whisper error: {request.error}");
            Debug.LogError(request.downloadHandler.text);
        }
        else
        {
            // Parse the transcription
            string json = request.downloadHandler.text;
            WhisperResponse response = JsonUtility.FromJson<WhisperResponse>(json);
            Debug.Log($"Transcription: {response.text}");
            // Send to AI Tutor
            if (tutorManager != null)
                tutorManager.OnTranscriptionReceived(response.text);


        }
    }

    // ── WAV conversion ───────────────────────────────────────
    private static byte[] AudioClipToWav(AudioClip clip)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        using MemoryStream stream = new MemoryStream();
        using BinaryWriter writer = new BinaryWriter(stream);

        int sampleRate = clip.frequency;
        int channels = clip.channels;
        int sampleCount = samples.Length;
        int byteRate = sampleRate * channels * 2;
        int dataSize = sampleCount * 2;

        // WAV header
        writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        writer.Write(36 + dataSize);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)channels);
        writer.Write(sampleRate);
        writer.Write(byteRate);
        writer.Write((short)(channels * 2));
        writer.Write((short)16);
        writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        writer.Write(dataSize);

        // Audio data
        foreach (float s in samples)
        {
            short val = (short)Mathf.Clamp(s * 32767f, -32768f, 32767f);
            writer.Write(val);
        }

        return stream.ToArray();
    }

    [Serializable]
    private class WhisperResponse { public string text; }
}