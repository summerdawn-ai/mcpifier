using System.Text.Json.Serialization;

namespace Summerdawn.Mcpifier.Configuration;

/// <summary>
/// Represents the <c>Mcpifier</c> section of <c>mappings.json</c>.
/// </summary>
internal class MappingsSection
{
    [JsonPropertyName(nameof(Rest))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public MappingsRestSection? Rest { get; set; }

    /// <summary>
    /// Gets or sets the list of tool definitions.
    /// </summary>
    [JsonPropertyName(nameof(Tools))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<McpifierToolMapping> Tools { get; set; } = [];
}

/// <summary>
/// Represents the <c>Rest</c> section of <c>mappings.json</c>.
/// </summary>
internal class MappingsRestSection
{
    /// <summary>
    /// Gets or sets the base address for REST API calls. Can be absolute or relative.
    /// </summary>
    [JsonPropertyName(nameof(BaseAddress))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BaseAddress { get; set; }
}

/// <summary>
/// Represents the root of a <c>mappings.json</c> file.
/// </summary>
internal class MappingsSectionWrapper
{
    [JsonPropertyName(nameof(Mcpifier))]
    public MappingsSection Mcpifier { get; set; } = new();
}
