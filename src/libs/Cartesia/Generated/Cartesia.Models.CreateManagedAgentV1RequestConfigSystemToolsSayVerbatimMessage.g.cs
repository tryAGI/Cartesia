
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage
    {
        /// <summary>
        /// Identifies the message, such as `recording_consent`. Unique within the list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// When the agent should say this message.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Condition { get; set; }

        /// <summary>
        /// What the agent says, word for word. Supports `{{name}}` references.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage" /> class.
        /// </summary>
        /// <param name="name">
        /// Identifies the message, such as `recording_consent`. Unique within the list.
        /// </param>
        /// <param name="condition">
        /// When the agent should say this message.
        /// </param>
        /// <param name="text">
        /// What the agent says, word for word. Supports `{{name}}` references.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage(
            string name,
            string condition,
            string text)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Condition = condition ?? throw new global::System.ArgumentNullException(nameof(condition));
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage" /> class.
        /// </summary>
        public CreateManagedAgentV1RequestConfigSystemToolsSayVerbatimMessage()
        {
        }

    }
}