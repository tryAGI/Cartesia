#nullable enable

namespace Cartesia
{
    public partial interface IAgentWebhooksClient
    {
        /// <summary>
        /// Delete a webhook<br/>
        /// Fails while the webhook's `agents` includes a managed agent. Deleting the webhook detaches it from any Line SDK agents listed there.
        /// </summary>
        /// <param name="webhookId">
        /// Unique identifier for the webhook
        /// </param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteV1AgentsWebhooksByWebhookIdAsync(
            string webhookId,
            global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a webhook<br/>
        /// Fails while the webhook's `agents` includes a managed agent. Deleting the webhook detaches it from any Line SDK agents listed there.
        /// </summary>
        /// <param name="webhookId">
        /// Unique identifier for the webhook
        /// </param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.AutoSDKHttpResponse> DeleteV1AgentsWebhooksByWebhookIdAsResponseAsync(
            string webhookId,
            global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.DeleteV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}