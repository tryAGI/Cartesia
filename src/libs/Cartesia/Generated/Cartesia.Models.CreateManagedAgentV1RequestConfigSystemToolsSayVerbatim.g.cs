
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Say fixed messages word for word, without the caller being able to interrupt them. The agent says a message by name when its condition is met. Use it for disclosures and consent questions that must be said exactly as written. Omit or set to `null` to disable this tool.
    /// </summary>
    public sealed partial class CreateManagedAgentV1RequestConfigSystemToolsSayVerbatim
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptionsJsonConverter))]
        public global::Cartesia.CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions? Interruptions { get; set; }

        /// <summary>
        /// Messages the agent says word for word, each when its condition is met.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage> Messages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateManagedAgentV1RequestConfigSystemToolsSayVerbatim" /> class.
        /// </summary>
        /// <param name="messages">
        /// Messages the agent says word for word, each when its condition is met.
        /// </param>
        /// <param name="description">
        /// What the tool does and when the agent should use it. Set to `null` to use the default system-optimized description.
        /// </param>
        /// <param name="interruptions">
        /// How the agent handles the caller speaking during the message, which they cannot interrupt. `respond_after` replies to what they said once the message has played, and `ignore` keeps it as context without replying. Defaults to `respond_after`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateManagedAgentV1RequestConfigSystemToolsSayVerbatim(
            global::System.Collections.Generic.IList<global::Cartesia.CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage> messages,
            string? description,
            global::Cartesia.CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions? interruptions)
        {
            this.Description = description;
            this.Interruptions = interruptions;
            this.Messages = messages ?? throw new global::System.ArgumentNullException(nameof(messages));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateManagedAgentV1RequestConfigSystemToolsSayVerbatim" /> class.
        /// </summary>
        public CreateManagedAgentV1RequestConfigSystemToolsSayVerbatim()
        {
        }

    }
}