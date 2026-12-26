
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListManagedWebhooksV1Response
    {
        /// <summary>
        /// The requested page of results
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookV1> Data { get; set; }

        /// <summary>
        /// Whether more results are available after this page
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// An ID to pass as `starting_after` to get the next page of data
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListManagedWebhooksV1Response" /> class.
        /// </summary>
        /// <param name="data">
        /// The requested page of results
        /// </param>
        /// <param name="hasMore">
        /// Whether more results are available after this page
        /// </param>
        /// <param name="nextPage">
        /// An ID to pass as `starting_after` to get the next page of data
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListManagedWebhooksV1Response(
            global::System.Collections.Generic.IList<global::Cartesia.ManagedWebhookV1> data,
            bool hasMore,
            string? nextPage)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.HasMore = hasMore;
            this.NextPage = nextPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListManagedWebhooksV1Response" /> class.
        /// </summary>
        public ListManagedWebhooksV1Response()
        {
        }

    }
}