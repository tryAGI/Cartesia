
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Settings per language for this call, keyed by a language or locale such as `es-MX`. Replaces the published presets, and `{}` clears them. Omit to inherit the published presets.
    /// </summary>
    public sealed partial class AgentSessionConfigLanguagePresets
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}