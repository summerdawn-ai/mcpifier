using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Summerdawn.Mcpifier.Configuration;

/// <summary>
/// JSON serializer context for AOT-compatible JSON (de-)serialization of <see cref="MappingsSectionWrapper"/>.
/// </summary>
[JsonSerializable(typeof(MappingsSectionWrapper))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    WriteIndented = true)]
internal partial class MappingsJsonContext : JsonSerializerContext
{
    /// <summary>
    /// Defines JSON serialization options for AOT-compatible JSON (de-)serialization of <see cref="MappingsSectionWrapper"/>.
    /// </summary>
    /// <remarks>
    /// Use this instead of <see cref="Default"/> to serialize with <see cref="JavaScriptEncoder.UnsafeRelaxedJsonEscaping"/>,
    /// so that &quot; and &amp; in body and query templates are not escaped.
    /// </remarks>
    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,

        // Needed to enable AOT-compatible JSON serialization
        TypeInfoResolver = new MappingsJsonContext(),

        // Don't escape special characters such as " and &
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
}
