using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// AITutorManager — the brain of the AI assistant.
/// Receives transcribed text from WhisperManager,
/// sends it to the Python server with context,
/// and returns the AI response.
/// </summary>
public class AITutorManager : MonoBehaviour
{
    [Header("Server Settings")]
    public string serverUrl = "http://localhost:5000/ask";

    [Header("References")]
    public WhisperManager whisperManager;
    public ContextManager contextManager;

    public TTSManager ttsManager;
    [Header("Debug")]
    public bool showDebugLogs = true;

    // Called by WhisperManager when transcription is ready
    public void OnTranscriptionReceived(string transcription)
    {
        if (string.IsNullOrEmpty(transcription)) return;

        if (showDebugLogs)
            Debug.Log($"[AITutor] Question: {transcription}");

        StartCoroutine(SendToServer(transcription));
    }

    IEnumerator SendToServer(string question)
    {
        // Build context object
        LabContext context = contextManager != null
            ? contextManager.GetCurrentContext()
            : new LabContext();

        // Build JSON payload
        string json = JsonUtility.ToJson(new ServerRequest
        {
            question = question,
            context = context
        });

        if (showDebugLogs)
            Debug.Log($"[AITutor] Sending to server: {json}");

        // Send POST request to Python server
        using UnityWebRequest request = new UnityWebRequest(serverUrl, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[AITutor] Server error: {request.error}");
            Debug.LogError(request.downloadHandler.text);
            yield break;
        }

        // Parse response
        ServerResponse response = JsonUtility.FromJson<ServerResponse>(
            request.downloadHandler.text);

        if (showDebugLogs)
            Debug.Log($"[AITutor] Answer: {response.answer}");

        // TODO: send response.answer to TTSManager
        // For now just log it
        OnAnswerReceived(response.answer);
    }

    void OnAnswerReceived(string answer)
    {
        Debug.Log($"[AITutor] TUTOR SAYS: {answer}");

        // Speak the answer out loud
        if (ttsManager != null)
            ttsManager.Speak(answer);
        else
            Debug.LogWarning("[AITutor] No TTSManager assigned!");
    }

    // ── Data models ──────────────────────────────────────────────

   

   }