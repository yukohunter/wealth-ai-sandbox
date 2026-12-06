using System.Text.Json;
using WealthAiSandbox.Server.Interfaces.Services;

namespace WealthAiSandbox.Server.Services
{
    public sealed class JsonSerializationHelper(JsonSerializerOptions? options = null) : IJsonSerializer
    {
        private static readonly JsonSerializerOptions DefaultOptions = new(JsonSerializerDefaults.Web);
        private readonly JsonSerializerOptions _options = options ?? DefaultOptions;

        public string Serialize<T>(T value)
        {
            return JsonSerializer.Serialize(value, _options);
        }

        public T? Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, _options);
        }
    }
}
