
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TrafficAllocation
    {
        /// <summary>
        /// The unique ID of this immutable allocation revision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The agent whose calls use this allocation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AgentId { get; set; }

        /// <summary>
        /// The agent's monotonically increasing allocation revision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Revision { get; set; }

        /// <summary>
        /// Version targets in deterministic routing order. An empty list marks a cleared revision in allocation history.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocationTarget> Targets { get; set; }

        /// <summary>
        /// How Cartesia assigns phone calls to version targets. `sticky_by_caller` keeps an external phone number on the same version while the traffic split stays the same. It uses the caller number for inbound calls and the destination number for outbound calls. `random_per_call` assigns each new phone call separately. Web calls that use traffic allocation are always assigned per call, so this setting does not affect them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignment_strategy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.TrafficAllocationAssignmentStrategyJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Cartesia.TrafficAllocationAssignmentStrategy AssignmentStrategy { get; set; }

        /// <summary>
        /// When this allocation revision was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// ID of the user or API key that created this allocation revision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficAllocation" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique ID of this immutable allocation revision.
        /// </param>
        /// <param name="agentId">
        /// The agent whose calls use this allocation.
        /// </param>
        /// <param name="revision">
        /// The agent's monotonically increasing allocation revision.
        /// </param>
        /// <param name="targets">
        /// Version targets in deterministic routing order. An empty list marks a cleared revision in allocation history.
        /// </param>
        /// <param name="assignmentStrategy">
        /// How Cartesia assigns phone calls to version targets. `sticky_by_caller` keeps an external phone number on the same version while the traffic split stays the same. It uses the caller number for inbound calls and the destination number for outbound calls. `random_per_call` assigns each new phone call separately. Web calls that use traffic allocation are always assigned per call, so this setting does not affect them.
        /// </param>
        /// <param name="createdAt">
        /// When this allocation revision was created.
        /// </param>
        /// <param name="createdBy">
        /// ID of the user or API key that created this allocation revision.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrafficAllocation(
            string id,
            string agentId,
            int revision,
            global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocationTarget> targets,
            global::Cartesia.TrafficAllocationAssignmentStrategy assignmentStrategy,
            global::System.DateTime createdAt,
            string createdBy)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.AgentId = agentId ?? throw new global::System.ArgumentNullException(nameof(agentId));
            this.Revision = revision;
            this.Targets = targets ?? throw new global::System.ArgumentNullException(nameof(targets));
            this.AssignmentStrategy = assignmentStrategy;
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy ?? throw new global::System.ArgumentNullException(nameof(createdBy));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficAllocation" /> class.
        /// </summary>
        public TrafficAllocation()
        {
        }

    }
}