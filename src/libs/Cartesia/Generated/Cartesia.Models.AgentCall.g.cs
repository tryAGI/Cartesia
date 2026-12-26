
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentCall
    {
        /// <summary>
        /// The unique identifier for the agent call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The identifier of the agent associated with the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        /// The name of the agent associated with the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_name")]
        public string? AgentName { get; set; }

        /// <summary>
        /// For a managed agent, the [agent version](/api-reference/agents/versions/get) selected when the call started. A session `version_id` override takes precedence over traffic allocation. Without an override, an active traffic allocation selects the version. Otherwise, this is the published version. This is `null` for code-based agents.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_version_id")]
        public string? AgentVersionId { get; set; }

        /// <summary>
        /// The immutable [traffic allocation revision](/api-reference/agents/traffic-allocations/get-current) used to select the call's version. `null` when the call used a session `version_id` override or the published version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("traffic_allocation_id")]
        public string? TrafficAllocationId { get; set; }

        /// <summary>
        /// Whether [Zero Data Retention](/enterprise/zero-data-retention) was on for the call. When `true`, the transcript, recording, summary, and logs are not retained. The [`call_ended` webhook event](/agents/webhooks#call_ended) still carries the final transcript and dynamic variables.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zdr_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ZdrEnabled { get; set; }

        /// <summary>
        /// The start time of the agent call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        public global::System.DateTime? StartTime { get; set; }

        /// <summary>
        /// The end time of the agent call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        /// When the call's sensitive data was deleted, if it has been. Set by `DELETE /agents/calls/{call_id}`; deleted fields are omitted from responses.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redacted_at")]
        public global::System.DateTime? RedactedAt { get; set; }

        /// <summary>
        /// The transcript of the agent call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transcript")]
        public global::System.Collections.Generic.IList<global::Cartesia.AgentTranscript>? Transcript { get; set; }

        /// <summary>
        /// The telephony parameters associated with the call when the call is made via a phone. More details can also be returned depending on the provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("telephony_params")]
        public global::Cartesia.TelephonyParams? TelephonyParams { get; set; }

        /// <summary>
        /// The telephony account type backing the call. `cartesia` is the default Cartesia-hosted path; `twilio` indicates a customer-owned Twilio subaccount; `sip_trunk` indicates a customer-connected SIP trunk.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("telephony_account_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.AgentCallTelephonyAccountTypeJsonConverter))]
        public global::Cartesia.AgentCallTelephonyAccountType? TelephonyAccountType { get; set; }

        /// <summary>
        /// Deprecated. Use `analysis.summary`, which has the same value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? Summary { get; set; }

        /// <summary>
        /// Results of post-call analysis. Omitted until analysis produces something, such as a summary.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("analysis")]
        public global::Cartesia.AgentCallAnalysis? Analysis { get; set; }

        /// <summary>
        /// The status of an agent call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.AgentCallStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Cartesia.AgentCallStatus Status { get; set; }

        /// <summary>
        /// The error message, if any, associated with the call.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_message")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// A machine-readable enum indicating why a call ended.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.EndReasonJsonConverter))]
        public global::Cartesia.EndReason? EndReason { get; set; }

        /// <summary>
        /// Initial custom values while the call is active; final values after it ends, including webhook assignments. System variables are not included. Omitted from ZDR or redacted call history.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variables")]
        public object? DynamicVariables { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentCall" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier for the agent call.
        /// </param>
        /// <param name="agentId">
        /// The identifier of the agent associated with the call.
        /// </param>
        /// <param name="zdrEnabled">
        /// Whether [Zero Data Retention](/enterprise/zero-data-retention) was on for the call. When `true`, the transcript, recording, summary, and logs are not retained. The [`call_ended` webhook event](/agents/webhooks#call_ended) still carries the final transcript and dynamic variables.
        /// </param>
        /// <param name="status">
        /// The status of an agent call.
        /// </param>
        /// <param name="agentName">
        /// The name of the agent associated with the call.
        /// </param>
        /// <param name="agentVersionId">
        /// For a managed agent, the [agent version](/api-reference/agents/versions/get) selected when the call started. A session `version_id` override takes precedence over traffic allocation. Without an override, an active traffic allocation selects the version. Otherwise, this is the published version. This is `null` for code-based agents.
        /// </param>
        /// <param name="trafficAllocationId">
        /// The immutable [traffic allocation revision](/api-reference/agents/traffic-allocations/get-current) used to select the call's version. `null` when the call used a session `version_id` override or the published version.
        /// </param>
        /// <param name="startTime">
        /// The start time of the agent call.
        /// </param>
        /// <param name="endTime">
        /// The end time of the agent call.
        /// </param>
        /// <param name="redactedAt">
        /// When the call's sensitive data was deleted, if it has been. Set by `DELETE /agents/calls/{call_id}`; deleted fields are omitted from responses.
        /// </param>
        /// <param name="transcript">
        /// The transcript of the agent call.
        /// </param>
        /// <param name="telephonyParams">
        /// The telephony parameters associated with the call when the call is made via a phone. More details can also be returned depending on the provider.
        /// </param>
        /// <param name="telephonyAccountType">
        /// The telephony account type backing the call. `cartesia` is the default Cartesia-hosted path; `twilio` indicates a customer-owned Twilio subaccount; `sip_trunk` indicates a customer-connected SIP trunk.
        /// </param>
        /// <param name="analysis">
        /// Results of post-call analysis. Omitted until analysis produces something, such as a summary.
        /// </param>
        /// <param name="errorMessage">
        /// The error message, if any, associated with the call.
        /// </param>
        /// <param name="endReason">
        /// A machine-readable enum indicating why a call ended.
        /// </param>
        /// <param name="dynamicVariables">
        /// Initial custom values while the call is active; final values after it ends, including webhook assignments. System variables are not included. Omitted from ZDR or redacted call history.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentCall(
            string id,
            string agentId,
            bool zdrEnabled,
            global::Cartesia.AgentCallStatus status,
            string? agentName,
            string? agentVersionId,
            string? trafficAllocationId,
            global::System.DateTime? startTime,
            global::System.DateTime? endTime,
            global::System.DateTime? redactedAt,
            global::System.Collections.Generic.IList<global::Cartesia.AgentTranscript>? transcript,
            global::Cartesia.TelephonyParams? telephonyParams,
            global::Cartesia.AgentCallTelephonyAccountType? telephonyAccountType,
            global::Cartesia.AgentCallAnalysis? analysis,
            string? errorMessage,
            global::Cartesia.EndReason? endReason,
            object? dynamicVariables)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.AgentName = agentName;
            this.AgentVersionId = agentVersionId;
            this.TrafficAllocationId = trafficAllocationId;
            this.ZdrEnabled = zdrEnabled;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.RedactedAt = redactedAt;
            this.Transcript = transcript;
            this.TelephonyParams = telephonyParams;
            this.TelephonyAccountType = telephonyAccountType;
            this.Analysis = analysis;
            this.Status = status;
            this.ErrorMessage = errorMessage;
            this.EndReason = endReason;
            this.DynamicVariables = dynamicVariables;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentCall" /> class.
        /// </summary>
        public AgentCall()
        {
        }

    }
}