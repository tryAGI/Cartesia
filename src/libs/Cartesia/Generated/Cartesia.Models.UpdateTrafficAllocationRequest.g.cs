
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateTrafficAllocationRequest
    {
        /// <summary>
        /// One to five unique versions whose percentages total exactly 100.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocationTarget> Targets { get; set; }

        /// <summary>
        /// Omit this field when you create an allocation to use `sticky_by_caller`. If an active allocation exists, omission preserves its assignment strategy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignment_strategy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.TrafficAllocationAssignmentStrategyJsonConverter))]
        public global::Cartesia.TrafficAllocationAssignmentStrategy? AssignmentStrategy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTrafficAllocationRequest" /> class.
        /// </summary>
        /// <param name="targets">
        /// One to five unique versions whose percentages total exactly 100.
        /// </param>
        /// <param name="assignmentStrategy">
        /// Omit this field when you create an allocation to use `sticky_by_caller`. If an active allocation exists, omission preserves its assignment strategy.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateTrafficAllocationRequest(
            global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocationTarget> targets,
            global::Cartesia.TrafficAllocationAssignmentStrategy? assignmentStrategy)
        {
            this.Targets = targets ?? throw new global::System.ArgumentNullException(nameof(targets));
            this.AssignmentStrategy = assignmentStrategy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateTrafficAllocationRequest" /> class.
        /// </summary>
        public UpdateTrafficAllocationRequest()
        {
        }

    }
}