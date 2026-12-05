
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ManagedWebhookAgentV1
    {
        /// <summary>
        /// The fields in the agent's current configuration that use the webhook. Empty when only an older version of the agent that still takes calls uses it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookAgentV1Field> Fields { get; set; }

        /// <summary>
        /// Unique identifier for the agent<br/>
        /// Example: agent_Fo7pKNBUwLZxrTd6jvhpaE
        /// </summary>
        /// <example>agent_Fo7pKNBUwLZxrTd6jvhpaE</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name of the agent
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Whether an older version of the agent that still takes calls uses the webhook. While it does, deleting the webhook is refused, even after the webhook is removed from the agent's current configuration.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("older_version_in_use")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OlderVersionInUse { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedWebhookAgentV1" /> class.
        /// </summary>
        /// <param name="fields">
        /// The fields in the agent's current configuration that use the webhook. Empty when only an older version of the agent that still takes calls uses it.
        /// </param>
        /// <param name="id">
        /// Unique identifier for the agent<br/>
        /// Example: agent_Fo7pKNBUwLZxrTd6jvhpaE
        /// </param>
        /// <param name="name">
        /// Name of the agent
        /// </param>
        /// <param name="olderVersionInUse">
        /// Whether an older version of the agent that still takes calls uses the webhook. While it does, deleting the webhook is refused, even after the webhook is removed from the agent's current configuration.<br/>
        /// Example: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ManagedWebhookAgentV1(
            global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookAgentV1Field> fields,
            string id,
            string name,
            bool olderVersionInUse)
        {
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OlderVersionInUse = olderVersionInUse;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedWebhookAgentV1" /> class.
        /// </summary>
        public ManagedWebhookAgentV1()
        {
        }

    }
}