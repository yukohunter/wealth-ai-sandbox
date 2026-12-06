namespace WealthAiSandbox.Server.Interfaces.Services
{
    public interface IJsonSerializer
    {
        string Serialize<T>(T value);
        T? Deserialize<T>(string json);
    }
}
