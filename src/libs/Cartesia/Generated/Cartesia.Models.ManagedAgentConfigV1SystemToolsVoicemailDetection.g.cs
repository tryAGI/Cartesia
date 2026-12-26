
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Configuration for detecting voicemail. Set to `null` to disable this tool.
    /// </summary>
    public sealed partial class ManagedAgentConfigV1SystemToolsVoicemailDetection
    {
        /// <summary>
        /// What the tool does and when the agent should use it. Set to `null` to use the default system-optimized description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// For voicemail, `auto` and `off` play the configured message without asking the agent to speak first. `force` asks the agent to speak before the message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pre_tool_speech")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeechJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Cartesia.ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech PreToolSpeech { get; set; }

        /// <summary>
        /// Message spoken without interruption before hangup. Variables such as `{{name}}` resolve when the agent detects voicemail. The agent skips the message if a variable is missing or the result is blank or exceeds 1,000 characters. Set to `null` for no message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedAgentConfigV1SystemToolsVoicemailDetection" /> class.
        /// </summary>
        /// <param name="preToolSpeech">
        /// For voicemail, `auto` and `off` play the configured message without asking the agent to speak first. `force` asks the agent to speak before the message.
        /// </param>
        /// <param name="description">
        /// What the tool does and when the agent should use it. Set to `null` to use the default system-optimized description.
        /// </param>
        /// <param name="message">
        /// Message spoken without interruption before hangup. Variables such as `{{name}}` resolve when the agent detects voicemail. The agent skips the message if a variable is missing or the result is blank or exceeds 1,000 characters. Set to `null` for no message.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ManagedAgentConfigV1SystemToolsVoicemailDetection(
            global::Cartesia.ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech preToolSpeech,
            string? description,
            string? message)
        {
            this.Description = description;
            this.PreToolSpeech = preToolSpeech;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedAgentConfigV1SystemToolsVoicemailDetection" /> class.
        /// </summary>
        public ManagedAgentConfigV1SystemToolsVoicemailDetection()
        {
        }

    }
}