
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Override a managed agent's settings for this call. Only the fields listed here can be overridden. Omitted fields inherit their values from the selected agent version.
    /// </summary>
    public sealed partial class AgentSessionConfig
    {
        /// <summary>
        /// Instructions that define the agent's behavior for this call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Message spoken when the call begins. Set to `null` or `""` to wait for the caller to speak first. If the call's primary language has a preset with its own `initial_message`, that message is used instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_message")]
        public string? InitialMessage { get; set; }

        /// <summary>
        /// Controls how the agent handles interruptions while `initial_message` plays during this call. `allow` lets the caller interrupt it, `ignore` plays it in full without replying, and `respond_after` plays it in full, then replies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_message_interruptions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.AgentSessionConfigInitialMessageInterruptionsJsonConverter))]
        public global::Cartesia.AgentSessionConfigInitialMessageInterruptions? InitialMessageInterruptions { get; set; }

        /// <summary>
        /// When enabled, starts generating an LLM response eagerly during this call to reduce perceived latency, before confirming that the user's turn has ended. May increase LLM costs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speculative_generation")]
        public bool? SpeculativeGeneration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public global::Cartesia.AgentSessionConfigLanguage? Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        public global::Cartesia.AgentSessionConfigAudio? Audio { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfig" /> class.
        /// </summary>
        /// <param name="instructions">
        /// Instructions that define the agent's behavior for this call.
        /// </param>
        /// <param name="initialMessage">
        /// Message spoken when the call begins. Set to `null` or `""` to wait for the caller to speak first. If the call's primary language has a preset with its own `initial_message`, that message is used instead.
        /// </param>
        /// <param name="initialMessageInterruptions">
        /// Controls how the agent handles interruptions while `initial_message` plays during this call. `allow` lets the caller interrupt it, `ignore` plays it in full without replying, and `respond_after` plays it in full, then replies.
        /// </param>
        /// <param name="speculativeGeneration">
        /// When enabled, starts generating an LLM response eagerly during this call to reduce perceived latency, before confirming that the user's turn has ended. May increase LLM costs.
        /// </param>
        /// <param name="language"></param>
        /// <param name="audio"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionConfig(
            string? instructions,
            string? initialMessage,
            global::Cartesia.AgentSessionConfigInitialMessageInterruptions? initialMessageInterruptions,
            bool? speculativeGeneration,
            global::Cartesia.AgentSessionConfigLanguage? language,
            global::Cartesia.AgentSessionConfigAudio? audio)
        {
            this.Instructions = instructions;
            this.InitialMessage = initialMessage;
            this.InitialMessageInterruptions = initialMessageInterruptions;
            this.SpeculativeGeneration = speculativeGeneration;
            this.Language = language;
            this.Audio = audio;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfig" /> class.
        /// </summary>
        public AgentSessionConfig()
        {
        }

    }
}