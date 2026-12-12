
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TrafficAllocationTarget
    {
        /// <summary>
        /// The ID of an immutable version of this agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VersionId { get; set; }

        /// <summary>
        /// The percentage of new calls assigned to this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("percentage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Percentage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficAllocationTarget" /> class.
        /// </summary>
        /// <param name="versionId">
        /// The ID of an immutable version of this agent.
        /// </param>
        /// <param name="percentage">
        /// The percentage of new calls assigned to this version.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrafficAllocationTarget(
            string versionId,
            double percentage)
        {
            this.VersionId = versionId ?? throw new global::System.ArgumentNullException(nameof(versionId));
            this.Percentage = percentage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrafficAllocationTarget" /> class.
        /// </summary>
        public TrafficAllocationTarget()
        {
        }

    }
}