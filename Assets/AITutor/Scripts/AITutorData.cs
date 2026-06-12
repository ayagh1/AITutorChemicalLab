// AITutorData.cs
// Shared data models used across all AITutor scripts

[System.Serializable]
public class LabContext
{
    public string location = "lab";
    public string gazeTarget = "unknown";
    public string procedureStep = "none";
}

[System.Serializable]
public class ServerRequest
{
    public string question;
    public LabContext context;
}

[System.Serializable]
public class ServerResponse
{
    public string answer;
}