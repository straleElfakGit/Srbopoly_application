namespace Srbopoly.Contracts;

using System.Text.Json;
using System.Text.Json.Serialization;

public static class ContractsJsonOptions
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };
}