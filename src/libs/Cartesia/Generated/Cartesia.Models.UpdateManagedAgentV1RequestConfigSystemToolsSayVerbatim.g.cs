
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Say fixed messages word for word, without the caller being able to interrupt them. The agent says a message by name when its condition is met. Use it for disclosures and consent questions that must be said exactly as written. Omit to keep the current setting or set to `null` to disable this tool.
    /// </summary>
    public sealed partial class UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatim
    {
        /// <summary>
        /// What the tool does and when the agent should use it. Set to `null` to use the default system-optimized description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// How the agent handles the caller speaking during the message, which they cannot interrupt. `respond_after` replies to what they said once the message has played, and `ignore` keeps it as context without replying. Defaults to `respond_after`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("interruptions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptionsJsonConverter))]
        public global::Cartesia.UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions? Interruptions { get; set; }

        /// <summary>
        /// Messages the agent says word for word, each when its condition is met.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        public global::System.Collections.Generic.IList<global::Cartesia.UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage>? Messages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatim" /> class.
        /// </summary>
        /// <param name="description">
        /// What the tool does and when the agent should use it. Set to `null` to use the default system-optimized description.
        /// </param>
        /// <param name="interruptions">
        /// How the agent handles the caller speaking during the message, which they cannot interrupt. `respond_after` replies to what they said once the message has played, and `ignore` keeps it as context without replying. Defaults to `respond_after`.
        /// </param>
        /// <param name="messages">
        /// Messages the agent says word for word, each when its condition is met.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatim(
            string? description,
            global::Cartesia.UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions? interruptions,
            global::System.Collections.Generic.IList<global::Cartesia.UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage>? messages)
        {
            this.Description = description;
            this.Interruptions = interruptions;
            this.Messages = messages;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatim" /> class.
        /// </summary>
        public UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatim()
        {
        }

    }
}