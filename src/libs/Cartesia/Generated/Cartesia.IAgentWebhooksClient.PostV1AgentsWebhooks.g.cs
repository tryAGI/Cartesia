#nullable enable

namespace Cartesia
{
    public partial interface IAgentWebhooksClient
    {
        /// <summary>
        /// Create a webhook<br/>
        /// Creates a webhook that can be attached to agents
        /// </summary>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.ManagedWebhookWithSecretV1> PostV1AgentsWebhooksAsync(

            global::Cartesia.CreateManagedWebhookV1Request request,
            global::Cartesia.PostV1AgentsWebhooksCartesiaVersion cartesiaVersion = global::Cartesia.PostV1AgentsWebhooksCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a webhook<br/>
        /// Creates a webhook that can be attached to agents
        /// </summary>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.AutoSDKHttpResponse<global::Cartesia.ManagedWebhookWithSecretV1>> PostV1AgentsWebhooksAsResponseAsync(

            global::Cartesia.CreateManagedWebhookV1Request request,
            global::Cartesia.PostV1AgentsWebhooksCartesiaVersion cartesiaVersion = global::Cartesia.PostV1AgentsWebhooksCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a webhook<br/>
        /// Creates a webhook that can be attached to agents
        /// </summary>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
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
        global::System.Threading.Tasks.Task<global::Cartesia.ManagedWebhookWithSecretV1> PostV1AgentsWebhooksAsync(
            string url,
            global::Cartesia.PostV1AgentsWebhooksCartesiaVersion cartesiaVersion = global::Cartesia.PostV1AgentsWebhooksCartesiaVersion.x20260814,
            string? name = default,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}