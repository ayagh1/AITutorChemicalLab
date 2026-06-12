using UnityEngine;

/// <summary>
/// ContextManager — tracks where the student is
/// and what they are looking at.
/// Injected into every AI request.
/// </summary>
public class ContextManager : MonoBehaviour
{
    [Header("Player Reference")]
    public Transform playerTransform;

    [Header("Current Context — updated automatically")]
    public string currentLocation = "main_lab";
    public string currentGazeTarget = "none";
    public string currentProcedureStep = "none";

    void Update()
    {
        // Update location based on player position
        if (playerTransform != null)
            UpdateLocation(playerTransform.position);
    }

    void UpdateLocation(Vector3 pos)
    {
        // Simple zone detection — expand this later
        if (pos.x < -2f)
            currentLocation = "distillation_station";
        else if (pos.x > 2f)
            currentLocation = "pump_station";
        else
            currentLocation = "main_lab_centre";
    }

    // Called by raycasting system when student looks at something
    public void SetGazeTarget(string targetName)
    {
        currentGazeTarget = targetName;
    }

    // Called by procedure system when step changes
    public void SetProcedureStep(string step)
    {
        currentProcedureStep = step;
    }

    // Returns the full context to inject into AI request
    public LabContext GetCurrentContext()
    {
        return new LabContext
        {
            location = currentLocation,
            gazeTarget = currentGazeTarget,
            procedureStep = currentProcedureStep
        };
    }
}