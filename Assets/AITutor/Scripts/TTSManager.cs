using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[RequireComponent(typeof(AudioSource))]
public class TTSManager : MonoBehaviour
{
    [Header("Server Settings")]
    public string ttsUrl = "http://localhost:5000/speak";

    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Avatar")]
    public AvatarController avatarController;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Speak(string text)
    {
        if (string.IsNullOrEmpty(text)) return;
        StartCoroutine(RequestSpeech(text));
    }

    IEnumerator RequestSpeech(string text)
    {
        Debug.Log($"[TTS] Requesting speech for: {text.Substring(0, Mathf.Min(50, text.Length))}...");

        // Start talking animation
        if (avatarController != null)
            avatarController.OnStartSpeaking();

        string json = JsonUtility.ToJson(new TTSRequest { text = text });

        using UnityWebRequest request = new UnityWebRequest(ttsUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[TTS] Error: {request.error}");
            if (avatarController != null)
                avatarController.OnStopSpeaking();
            yield break;
        }

        TTSResponse response = JsonUtility.FromJson<TTSResponse>(
            request.downloadHandler.text);

        byte[] audioBytes = Convert.FromBase64String(response.audio);
        BytesToAudioClip(audioBytes);
    }

    void BytesToAudioClip(byte[] mp3Bytes)
    {
        string tempPath = System.IO.Path.Combine(
            Application.temporaryCachePath, "tts_response.mp3");
        System.IO.File.WriteAllBytes(tempPath, mp3Bytes);
        StartCoroutine(LoadAudioFromFile(tempPath));
    }

    IEnumerator LoadAudioFromFile(string path)
    {
        string url = "file://" + path;
        using UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(
            url, AudioType.MPEG);

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
            audioSource.volume = 1f;
            audioSource.spatialBlend = 0f;
            audioSource.clip = clip;
            audioSource.Play();
            Debug.Log("[TTS] ✅ Tutor is speaking!");

            // Stop animation when audio finishes
            StartCoroutine(StopTalkingAfter(clip.length));
        }
        else
        {
            Debug.LogError($"[TTS] Failed to load audio: {www.error}");
            if (avatarController != null)
                avatarController.OnStopSpeaking();
        }
    }

    IEnumerator StopTalkingAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (avatarController != null)
            avatarController.OnStopSpeaking();
        Debug.Log("[TTS] ✅ Tutor finished speaking");
    }

    [Serializable]
    class TTSRequest { public string text; }

    [Serializable]
    class TTSResponse { public string audio; }
}