
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ManagedWebhookWithSecretV1
    {
        /// <summary>
        /// Agents that use the webhook, in their current configuration or in an older version that still takes calls, and which fields reference it: `event_webhook_id` and `initiation_webhook_id` on managed agents, `webhook_id` on Line SDK agents. Deleting the webhook is refused while a managed agent is listed. Ordered by agent name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookAgentV1> Agents { get; set; }

        /// <summary>
        /// An RFC 3339 / ISO 8601 date-time string with timezone (e.g. `2025-04-16T12:34:56.789Z`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Whether the webhook is disabled. A disabled webhook receives no requests.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Disabled { get; set; }

        /// <summary>
        /// Unique identifier for the webhook<br/>
        /// Example: agent_webhook_8nVq3LxP2mKcR7tYbZ4wHd
        /// </summary>
        /// <example>agent_webhook_8nVq3LxP2mKcR7tYbZ4wHd</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// `true` for a webhook created with the legacy `POST /agents/webhooks` API. A legacy webhook receives the [legacy events](/agents/webhooks#legacy-webhooks) instead of `call_ended`, authenticates with `X-Webhook-Secret`, and can't be a pre-call webhook<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("legacy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Legacy { get; set; }

        /// <summary>
        /// Name shown for the webhook
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Secret used to [verify webhook signatures](/agents/webhooks#verify-requests). It is only returned when the webhook is created, so store it securely. To change it, create a new webhook and move your agents to it.<br/>
        /// Example: whsec_...
        /// </summary>
        /// <example>whsec_...</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Secret { get; set; }

        /// <summary>
        /// An RFC 3339 / ISO 8601 date-time string with timezone (e.g. `2025-04-16T12:34:56.789Z`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// The configured webhook URL<br/>
        /// Example: https://example.com/cartesia/webhooks
        /// </summary>
        /// <example>https://example.com/cartesia/webhooks</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedWebhookWithSecretV1" /> class.
        /// </summary>
        /// <param name="agents">
        /// Agents that use the webhook, in their current configuration or in an older version that still takes calls, and which fields reference it: `event_webhook_id` and `initiation_webhook_id` on managed agents, `webhook_id` on Line SDK agents. Deleting the webhook is refused while a managed agent is listed. Ordered by agent name.
        /// </param>
        /// <param name="createdAt">
        /// An RFC 3339 / ISO 8601 date-time string with timezone (e.g. `2025-04-16T12:34:56.789Z`).
        /// </param>
        /// <param name="disabled">
        /// Whether the webhook is disabled. A disabled webhook receives no requests.<br/>
        /// Example: false
        /// </param>
        /// <param name="id">
        /// Unique identifier for the webhook<br/>
        /// Example: agent_webhook_8nVq3LxP2mKcR7tYbZ4wHd
        /// </param>
        /// <param name="legacy">
        /// `true` for a webhook created with the legacy `POST /agents/webhooks` API. A legacy webhook receives the [legacy events](/agents/webhooks#legacy-webhooks) instead of `call_ended`, authenticates with `X-Webhook-Secret`, and can't be a pre-call webhook<br/>
        /// Example: false
        /// </param>
        /// <param name="secret">
        /// Secret used to [verify webhook signatures](/agents/webhooks#verify-requests). It is only returned when the webhook is created, so store it securely. To change it, create a new webhook and move your agents to it.<br/>
        /// Example: whsec_...
        /// </param>
        /// <param name="updatedAt">
        /// An RFC 3339 / ISO 8601 date-time string with timezone (e.g. `2025-04-16T12:34:56.789Z`).
        /// </param>
        /// <param name="url">
        /// The configured webhook URL<br/>
        /// Example: https://example.com/cartesia/webhooks
        /// </param>
        /// <param name="name">
        /// Name shown for the webhook
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ManagedWebhookWithSecretV1(
            global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookAgentV1> agents,
            global::System.DateTime createdAt,
            bool disabled,
            string id,
            bool legacy,
            string secret,
            global::System.DateTime updatedAt,
            string url,
            string? name)
        {
            this.Agents = agents ?? throw new global::System.ArgumentNullException(nameof(agents));
            this.CreatedAt = createdAt;
            this.Disabled = disabled;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Legacy = legacy;
            this.Name = name;
            this.Secret = secret ?? throw new global::System.ArgumentNullException(nameof(secret));
            this.UpdatedAt = updatedAt;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedWebhookWithSecretV1" /> class.
        /// </summary>
        public ManagedWebhookWithSecretV1()
        {
        }

    }
}