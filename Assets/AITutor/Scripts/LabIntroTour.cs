using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// LabIntroTour — plays automatically when simulation starts.
/// Content based on real lab documents:
/// - Automated Continuous Distillation manual (Université de Rouen Normandie)
/// - Safety Data Sheets: acetone, ethanol, ammonia, sodium hydroxide,
///   copper sulphate, sulphuric acid
/// After the tour, voice interaction is enabled.
/// </summary>
public class LabIntroTour : MonoBehaviour
{
    [Header("References")]
    public Transform avatarTransform;
    public Animator avatarAnimator;
    public TTSManager ttsManager;
    public WhisperManager whisperManager;
    public AITutorManager tutorManager;

    [Header("Waypoints — place in front of each station")]
    public Transform waypointWelcome;
    public Transform waypointDistillation;
    public Transform waypointEnd;

    [Header("Settings")]
    public float walkSpeed = 1.2f;
    public float pauseAfterSpeech = 1.5f;
    public bool skipTourForTesting = false;

    private List<(Transform waypoint, string speech)> _tourStops;

    void Start()
    {
        if (whisperManager != null) whisperManager.enabled = false;
        if (tutorManager != null) tutorManager.enabled = false;

        _tourStops = new List<(Transform, string)>
        {
            // ── SAFETY PART 1 — PPE ──────────────────────────
            (waypointWelcome,
            "Welcome to the chemical laboratory of the Université de Rouen Normandie. " +
            "I am your virtual lab instructor. Before we begin any manipulation, " +
            "you must know the safety rules. This is your safety briefing. Please pay attention. " +
            "Part one — Personal Protective Equipment. " +
            "You must wear the following at all times. " +
            "First: safety goggles — they protect your eyes from chemical splashes. " +
            "Second: your lab coat — always wear it before entering the work area. " +
            "Third: chemical-resistant gloves. For acetone and ethanol, butyl rubber gloves " +
            "with a thickness greater than 0.7 millimetres are required. " +
            "Fourth: safety shoes — closed-toe only, no sandals in the laboratory. " +
            "Fifth: hard hats are required when working near overhead equipment."),

            // ── SAFETY PART 2 — Chemical Hazards ─────────────
            (waypointWelcome,
            "Part two — Chemical hazards. " +
            "In this laboratory we work primarily with acetone and ethanol. " +
            "Both are highly flammable liquids and vapours. No open flames are allowed near the equipment. " +
            "Acetone has a boiling point of 56 degrees Celsius and a flash point of minus 17 degrees. " +
            "It may cause drowsiness or dizziness when inhaled. " +
            "Ethanol has a boiling point of 78 degrees Celsius and causes serious eye irritation. " +
            "If either chemical contacts your eyes, irrigate with clean water for at least 10 minutes " +
            "and consult an ophthalmologist. " +
            "If it contacts your skin, rinse with water immediately."),

            // ── SAFETY PART 3 — Emergency Procedures ─────────
            (waypointWelcome,
            "Part three — Emergency procedures. " +
            "If a chemical splashes on your skin, go immediately to the emergency shower " +
            "and rinse for at least 15 minutes. Remove contaminated clothing immediately. " +
            "If chemicals contact your eyes, use the eyewash station for at least 15 minutes. " +
            "In case of fire — use CO2 or dry chemical extinguisher only. Never use water on a chemical fire. " +
            "For vapour inhalation, move the person to fresh air immediately. " +
            "General rules: never eat or drink in the laboratory. Never pipette by mouth. " +
            "Always label containers. Work in the fume hood with volatile chemicals. " +
            "Never work alone. " +
            "Now let me show you the main equipment. Please follow me."),

            // ── DISTILLATION STATION ──────────────────────────
            (waypointDistillation,
            "This is the automated continuous distillation station. " +
            "Distillation separates mixtures based on differences in boiling points. " +
            "We work here with acetone and ethanol. " +
            "Acetone boils at 56 degrees and ethanol at 78 degrees — their difference allows separation. " +
            "The mixture enters continuously at the middle of the column — this is called the feed. " +
            "The overhead product, rich in acetone, is collected at the top. " +
            "The bottom product, rich in ethanol, is collected at the bottom. " +
            "The column has three sections of stainless steel packing, each 330 millimetres long. " +
            "This column is fully automated — temperature, pressure, and reflux ratio " +
            "are monitored and controlled via the computer supervision system. " +
            "Critical safety rule: before starting, make sure the valve at the top of the condenser is open. " +
            "Always supply cooling water to the condenser before applying heat. " +
            "Never heat a closed system."),

            // ── END ───────────────────────────────────────────
            (waypointEnd,
            "This completes your safety briefing and laboratory introduction. " +
            "You are now ready to begin your training session. " +
            "Remember the key rules: safety goggles, lab coat, gloves, and safety shoes at all times. " +
            "No open flames near the equipment. Follow all procedures carefully. " +
            "At any time during the simulation, hold the trigger button on your controller " +
            "and speak clearly to ask me a question. " +
            "I am here to help you understand the equipment, the procedures, and to keep you safe. " +
            "Good luck with your training.")
        };

        if (skipTourForTesting)
        {
            EnableVoiceInteraction();
            return;
        }

        StartCoroutine(RunTour());
    }

    IEnumerator RunTour()
    {
        Debug.Log("[Tour] Starting lab intro tour...");

        foreach (var (waypoint, speech) in _tourStops)
        {
            if (waypoint != null)
            {
                yield return StartCoroutine(WalkTo(waypoint.position));
                yield return StartCoroutine(LookAtWaypoint(waypoint));
            }

            yield return StartCoroutine(SpeakAndWait(speech));
            yield return new WaitForSeconds(pauseAfterSpeech);
        }

        Debug.Log("[Tour] Tour complete! Enabling voice interaction.");
        EnableVoiceInteraction();
    }

    IEnumerator WalkTo(Vector3 target)
    {
        if (avatarAnimator != null)
            avatarAnimator.SetBool("isWalking", true);

        Vector3 direction = (target - avatarTransform.position).normalized;
        Vector3 destination = target - direction * 1.5f;
        destination.y = avatarTransform.position.y;

        if (direction != Vector3.zero)
            avatarTransform.rotation = Quaternion.LookRotation(
                new Vector3(direction.x, 0, direction.z));

        while (Vector3.Distance(avatarTransform.position, destination) > 0.15f)
        {
            avatarTransform.position = Vector3.MoveTowards(
                avatarTransform.position, destination,
                walkSpeed * Time.deltaTime);
            yield return null;
        }

        if (avatarAnimator != null)
            avatarAnimator.SetBool("isWalking", false);
    }

    IEnumerator LookAtWaypoint(Transform waypoint)
    {
        Vector3 dir = waypoint.forward;
        dir.y = 0;
        if (dir == Vector3.zero) yield break;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        float t = 0;
        Quaternion startRot = avatarTransform.rotation;

        while (t < 1f)
        {
            t += Time.deltaTime * 2f;
            avatarTransform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
    }

    IEnumerator SpeakAndWait(string text)
    {
        if (ttsManager == null)
        {
            Debug.LogWarning("[Tour] No TTSManager assigned!");
            yield return new WaitForSeconds(3f);
            yield break;
        }

        if (avatarAnimator != null)
            avatarAnimator.SetBool("isTalking", true);

        Debug.Log($"[Tour] Speaking: {text.Substring(0, Mathf.Min(60, text.Length))}...");

        // Estimate speech duration at ~130 words per minute
        int wordCount = text.Split(' ').Length;
        float speechLength = (wordCount / 130f) * 60f;

        ttsManager.Speak(text);

        yield return new WaitForSeconds(speechLength + 2.0f);

        if (avatarAnimator != null)
            avatarAnimator.SetBool("isTalking", false);
    }

    void EnableVoiceInteraction()
    {
        if (whisperManager != null) whisperManager.enabled = true;
        if (tutorManager != null) tutorManager.enabled = true;
        Debug.Log("[Tour] Voice interaction enabled — student can now ask questions.");
    }

    public void SkipTour()
    {
        StopAllCoroutines();
        EnableVoiceInteraction();
        Debug.Log("[Tour] Tour skipped.");
    }
}