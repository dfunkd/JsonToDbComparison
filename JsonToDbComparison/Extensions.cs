using System.Text.Json;
using System.Text.Json.Serialization;

public static class Extensions
{
    public static T? FromJson<T>(this string? jsonString)
    {
        T? retValue = default;
        if (string.IsNullOrEmpty(jsonString)) return retValue;
        jsonString = jsonString.Trim();

        if (new[] { "{", "[" }.Any(jsonString.StartsWith) && new[] { "]", "}" }.Any(jsonString.EndsWith))
            retValue = JsonSerializer.Deserialize<T>(jsonString, new JsonSerializerOptions() { PropertyNameCaseInsensitive = true });

        return retValue;
    }

    public static string? ToJson<T>(this T obj)
    {
        if (obj is null) return null;
        if (obj is string ret) return ret;

        return JsonSerializer.Serialize(obj, new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
    }
}
