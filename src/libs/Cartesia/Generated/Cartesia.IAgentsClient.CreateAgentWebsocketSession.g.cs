#nullable enable

namespace Cartesia
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Create a WebSocket session<br/>
        /// Creates a call-bound WebSocket session on your trusted server and returns a session token for the browser to connect. Authenticate this request with an API key; access tokens, including returned session tokens, cannot create sessions.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.CreateAgentWebsocketSessionResponse> CreateAgentWebsocketSessionAsync(
            string agentId,

            global::Cartesia.CreateAgentWebSessionRequest request,
            global::Cartesia.CreateAgentWebsocketSessionCartesiaVersion cartesiaVersion = global::Cartesia.CreateAgentWebsocketSessionCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a WebSocket session<br/>
        /// Creates a call-bound WebSocket session on your trusted server and returns a session token for the browser to connect. Authenticate this request with an API key; access tokens, including returned session tokens, cannot create sessions.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.AutoSDKHttpResponse<global::Cartesia.CreateAgentWebsocketSessionResponse>> CreateAgentWebsocketSessionAsResponseAsync(
            string agentId,

            global::Cartesia.CreateAgentWebSessionRequest request,
            global::Cartesia.CreateAgentWebsocketSessionCartesiaVersion cartesiaVersion = global::Cartesia.CreateAgentWebsocketSessionCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a WebSocket session<br/>
        /// Creates a call-bound WebSocket session on your trusted server and returns a session token for the browser to connect. Authenticate this request with an API key; access tokens, including returned session tokens, cannot create sessions.
        /// </summary>
        /// <param name="agentId"></param>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="versionId">
        /// The ID of an immutable managed-agent version to use for this session. The version must belong to the agent in the request path. When present, this version bypasses traffic allocation for the session.
        /// </param>
        /// <param name="dynamicVariables">
        /// Trusted values that Cartesia stores on the call and supplies to the agent.
        /// </param>
        /// <param name="configOverrides">
        /// Override a managed agent's settings for this call. Only the fields listed here can be overridden. Omitted fields inherit their values from the selected agent version.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.CreateAgentWebsocketSessionResponse> CreateAgentWebsocketSessionAsync(
            string agentId,
            global::Cartesia.CreateAgentWebsocketSessionCartesiaVersion cartesiaVersion = global::Cartesia.CreateAgentWebsocketSessionCartesiaVersion.x20260814,
            string? versionId = default,
            object? dynamicVariables = default,
            global::Cartesia.AgentSessionConfig? configOverrides = default,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}