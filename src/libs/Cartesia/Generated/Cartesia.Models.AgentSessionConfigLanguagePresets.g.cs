
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Settings for each language during this call, keyed by a language, such as `es`, or a locale, such as `es-MX`. Replaces the published presets; `{}` clears them. Omit to inherit the published presets. A preset applies whenever the agent speaks exactly its tag, the primary included.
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