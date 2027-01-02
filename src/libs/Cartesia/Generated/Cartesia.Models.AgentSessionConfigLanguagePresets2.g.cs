
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSessionConfigLanguagePresets2
    {
        /// <summary>
        /// ID of the voice the agent speaks this language with, instead of `audio.output.voice_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        public string? VoiceId { get; set; }

        /// <summary>
        /// Locale the agent uses to read this language's numbers, dates and currencies, such as `en-IN`. Omit to use the language's own rules.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalization")]
        public string? Normalization { get; set; }

        /// <summary>
        /// Message the agent says first when this call starts in this language, in place of the top-level `initial_message`, including one set in these overrides. Set it to `""` for no introduction, so the agent stays silent until the user speaks. May include dynamic variables, such as `{{customer_name}}`. If a variable used here has no value when the call starts, the call is refused with a missing_dynamic_variables error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_message")]
        public string? InitialMessage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfigLanguagePresets2" /> class.
        /// </summary>
        /// <param name="voiceId">
        /// ID of the voice the agent speaks this language with, instead of `audio.output.voice_id`.
        /// </param>
        /// <param name="normalization">
        /// Locale the agent uses to read this language's numbers, dates and currencies, such as `en-IN`. Omit to use the language's own rules.
        /// </param>
        /// <param name="initialMessage">
        /// Message the agent says first when this call starts in this language, in place of the top-level `initial_message`, including one set in these overrides. Set it to `""` for no introduction, so the agent stays silent until the user speaks. May include dynamic variables, such as `{{customer_name}}`. If a variable used here has no value when the call starts, the call is refused with a missing_dynamic_variables error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionConfigLanguagePresets2(
            string? voiceId,
            string? normalization,
            string? initialMessage)
        {
            this.VoiceId = voiceId;
            this.Normalization = normalization;
            this.InitialMessage = initialMessage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfigLanguagePresets2" /> class.
        /// </summary>
        public AgentSessionConfigLanguagePresets2()
        {
        }

    }
}