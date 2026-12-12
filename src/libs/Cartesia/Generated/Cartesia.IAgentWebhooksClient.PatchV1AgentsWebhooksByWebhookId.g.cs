#nullable enable

namespace Cartesia
{
    public partial interface IAgentWebhooksClient
    {
        /// <summary>
        /// Update a webhook<br/>
        /// Updates the name, URL, or disabled state. Omitted fields keep their values. A disabled webhook receives no requests. Changes reach every agent that references the webhook and create no agent versions.
        /// </summary>
        /// <param name="webhookId">
        /// Unique identifier for the webhook
        /// </param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.ManagedWebhookV1> PatchV1AgentsWebhooksByWebhookIdAsync(
            string webhookId,

            global::Cartesia.UpdateManagedWebhookV1Request request,
            global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a webhook<br/>
        /// Updates the name, URL, or disabled state. Omitted fields keep their values. A disabled webhook receives no requests. Changes reach every agent that references the webhook and create no agent versions.
        /// </summary>
        /// <param name="webhookId">
        /// Unique identifier for the webhook
        /// </param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.AutoSDKHttpResponse<global::Cartesia.ManagedWebhookV1>> PatchV1AgentsWebhooksByWebhookIdAsResponseAsync(
            string webhookId,

            global::Cartesia.UpdateManagedWebhookV1Request request,
            global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a webhook<br/>
        /// Updates the name, URL, or disabled state. Omitted fields keep their values. A disabled webhook receives no requests. Changes reach every agent that references the webhook and create no agent versions.
        /// </summary>
        /// <param name="webhookId">
        /// Unique identifier for the webhook
        /// </param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.ManagedWebhookV1> PatchV1AgentsWebhooksByWebhookIdAsync(
            string webhookId,
            global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.PatchV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            bool? disabled = default,
            string? name = default,
            string? url = default,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}