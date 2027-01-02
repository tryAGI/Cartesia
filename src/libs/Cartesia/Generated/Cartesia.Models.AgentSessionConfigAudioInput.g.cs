
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentSessionConfigAudioInput
    {
        /// <summary>
        /// Noise suppression applied to incoming audio during this call. Use `off` to disable it, `auto` for the default level, or `max` for stronger suppression.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("noise_suppression")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.AgentSessionConfigAudioInputNoiseSuppressionJsonConverter))]
        public global::Cartesia.AgentSessionConfigAudioInputNoiseSuppression? NoiseSuppression { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfigAudioInput" /> class.
        /// </summary>
        /// <param name="noiseSuppression">
        /// Noise suppression applied to incoming audio during this call. Use `off` to disable it, `auto` for the default level, or `max` for stronger suppression.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentSessionConfigAudioInput(
            global::Cartesia.AgentSessionConfigAudioInputNoiseSuppression? noiseSuppression)
        {
            this.NoiseSuppression = noiseSuppression;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentSessionConfigAudioInput" /> class.
        /// </summary>
        public AgentSessionConfigAudioInput()
        {
        }

    }
}