
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSessionConfigLanguage
    {
        /// <summary>
        /// Primary language used for this call. Omit to inherit the published language or set to `null` to use English (`en`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("primary")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.ManagedAgentPrimaryLanguageV1JsonConverter))]
        public global::Cartesia.ManagedAgentPrimaryLanguageV1? Primary { get; set; }

        /// <summary>
        /// Other languages the caller can switch to during this call, in order. Each is a language, such as `fr`, or a locale, such as `es-MX`. Replaces the published list, and `[]` allows none. Omit to inherit the published list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional")]
        public global::System.Collections.Generic.IList<string>? Additional { get; set; }

        /// <summary>
        /// Settings per language for this call, keyed by a language or locale such as `es-MX`. Replaces the published presets, and `{}` clears them. Omit to inherit the published presets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("presets")]
        public global::System.Collections.Generic.Dictionary<string, global::Cartesia.ManagedAgentLanguagePresetsV1>? Presets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfigLanguage" /> class.
        /// </summary>
        /// <param name="primary">
        /// Primary language used for this call. Omit to inherit the published language or set to `null` to use English (`en`).
        /// </param>
        /// <param name="additional">
        /// Other languages the caller can switch to during this call, in order. Each is a language, such as `fr`, or a locale, such as `es-MX`. Replaces the published list, and `[]` allows none. Omit to inherit the published list.
        /// </param>
        /// <param name="presets">
        /// Settings per language for this call, keyed by a language or locale such as `es-MX`. Replaces the published presets, and `{}` clears them. Omit to inherit the published presets.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionConfigLanguage(
            global::Cartesia.ManagedAgentPrimaryLanguageV1? primary,
            global::System.Collections.Generic.IList<string>? additional,
            global::System.Collections.Generic.Dictionary<string, global::Cartesia.ManagedAgentLanguagePresetsV1>? presets)
        {
            this.Primary = primary;
            this.Additional = additional;
            this.Presets = presets;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfigLanguage" /> class.
        /// </summary>
        public AgentSessionConfigLanguage()
        {
        }

    }
}