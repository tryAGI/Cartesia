
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListTrafficAllocationsResponse
    {
        /// <summary>
        /// The requested page of immutable allocation revisions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocation> Data { get; set; }

        /// <summary>
        /// Whether another page is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// An allocation ID to pass as `starting_after` or `ending_before` to retrieve the next page.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrafficAllocationsResponse" /> class.
        /// </summary>
        /// <param name="data">
        /// The requested page of immutable allocation revisions.
        /// </param>
        /// <param name="hasMore">
        /// Whether another page is available.
        /// </param>
        /// <param name="nextPage">
        /// An allocation ID to pass as `starting_after` or `ending_before` to retrieve the next page.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListTrafficAllocationsResponse(
            global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocation> data,
            bool hasMore,
            string? nextPage)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.HasMore = hasMore;
            this.NextPage = nextPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListTrafficAllocationsResponse" /> class.
        /// </summary>
        public ListTrafficAllocationsResponse()
        {
        }

    }
}