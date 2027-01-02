
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAgentWebSessionRequest
    {
        /// <summary>
        /// The ID of an immutable managed-agent version to use for this session. The version must belong to the agent in the request path. When present, this version bypasses traffic allocation for the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        public string? VersionId { get; set; }

        /// <summary>
        /// Trusted values that Cartesia stores on the call and supplies to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        public object? DynamicVariables { get; set; }

        /// <summary>
        /// Override a managed agent's settings for this call. Only the fields listed here can be overridden. Omitted fields inherit their values from the selected agent version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_overrides")]
        public global::Cartesia.AgentSessionConfig? ConfigOverrides { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentWebSessionRequest" /> class.
        /// </summary>
        /// <param name="versionId">
        /// The ID of an immutable managed-agent version to use for this session. The version must belong to the agent in the request path. When present, this version bypasses traffic allocation for the session.
        /// </param>
        /// <param name="dynamicVariables">
        /// Trusted values that Cartesia stores on the call and supplies to the agent.
        /// </param>
        /// <param name="configOverrides">
        /// Override a managed agent's settings for this call. Only the fields listed here can be overridden. Omitted fields inherit their values from the selected agent version.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentWebSessionRequest(
            string? versionId,
            object? dynamicVariables,
            global::Cartesia.AgentSessionConfig? configOverrides)
        {
            this.VersionId = versionId;
            this.DynamicVariables = dynamicVariables;
            this.ConfigOverrides = configOverrides;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentWebSessionRequest" /> class.
        /// </summary>
        public CreateAgentWebSessionRequest()
        {
        }

    }
}