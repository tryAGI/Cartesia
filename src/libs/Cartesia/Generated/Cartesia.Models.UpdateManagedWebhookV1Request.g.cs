
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateManagedWebhookV1Request
    {
        /// <summary>
        /// Whether the webhook is disabled. A disabled webhook receives no requests.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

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
        public string? Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateManagedWebhookV1Request" /> class.
        /// </summary>
        /// <param name="disabled">
        /// Whether the webhook is disabled. A disabled webhook receives no requests.
        /// </param>
        /// <param name="name">
        /// Name shown for the webhook. A blank name is stored as `null`.
        /// </param>
        /// <param name="url">
        /// Public HTTPS endpoint on port 443 that receives the webhook's requests. Embedded credentials are not allowed.<br/>
        /// Example: https://example.com/cartesia/webhooks
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateManagedWebhookV1Request(
            bool? disabled,
            string? name,
            string? url)
        {
            this.Disabled = disabled;
            this.Name = name;
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateManagedWebhookV1Request" /> class.
        /// </summary>
        public UpdateManagedWebhookV1Request()
        {
        }

    }
}