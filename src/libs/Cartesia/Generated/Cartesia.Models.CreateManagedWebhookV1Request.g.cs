
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateManagedWebhookV1Request
    {
        /// <summary>
        /// Name shown for the webhook. A blank name is stored as `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Public HTTPS endpoint on port 443 that receives the webhook's requests. Embedded credentials are not allowed.<br/>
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
        /// Initializes a new instance of the <see cref="CreateManagedWebhookV1Request" /> class.
        /// </summary>
        /// <param name="url">
        /// Public HTTPS endpoint on port 443 that receives the webhook's requests. Embedded credentials are not allowed.<br/>
        /// Example: https://example.com/cartesia/webhooks
        /// </param>
        /// <param name="name">
        /// Name shown for the webhook. A blank name is stored as `null`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateManagedWebhookV1Request(
            string url,
            string? name)
        {
            this.Name = name;
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateManagedWebhookV1Request" /> class.
        /// </summary>
        public CreateManagedWebhookV1Request()
        {
        }

    }
}