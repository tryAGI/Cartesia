#nullable enable

namespace Cartesia
{
    public partial interface IAgentWebhooksClient
    {
        /// <summary>
        /// Get a webhook<br/>
        /// Returns one webhook. The signing secret is never included.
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
        global::System.Threading.Tasks.Task<global::Cartesia.ManagedWebhookV1> GetV1AgentsWebhooksByWebhookIdAsync(
            string webhookId,
            global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a webhook<br/>
        /// Returns one webhook. The signing secret is never included.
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
        global::System.Threading.Tasks.Task<global::Cartesia.AutoSDKHttpResponse<global::Cartesia.ManagedWebhookV1>> GetV1AgentsWebhooksByWebhookIdAsResponseAsync(
            string webhookId,
            global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion cartesiaVersion = global::Cartesia.GetV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}