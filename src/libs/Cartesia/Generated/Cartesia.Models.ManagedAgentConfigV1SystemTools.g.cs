
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Built-in tools available to the agent.
    /// </summary>
    public sealed partial class ManagedAgentConfigV1SystemTools
    {
        /// <summary>
        /// Configuration for ending the call. Set to `null` to disable this tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_call")]
        public global::Cartesia.ManagedAgentConfigV1SystemToolsEndCall? EndCall { get; set; }

        /// <summary>
        /// Configuration for sending DTMF tones. Set to `null` to disable this tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("send_dtmf")]
        public global::Cartesia.ManagedAgentConfigV1SystemToolsSendDtmf? SendDtmf { get; set; }

        /// <summary>
        /// Configuration for skipping the agent's turn. Set to `null` to disable this tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_turn")]
        public global::Cartesia.ManagedAgentConfigV1SystemToolsSkipTurn? SkipTurn { get; set; }

        /// <summary>
        /// Configuration for detecting voicemail. Set to `null` to disable this tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voicemail_detection")]
        public global::Cartesia.ManagedAgentConfigV1SystemToolsVoicemailDetection? VoicemailDetection { get; set; }

        /// <summary>
        /// Say fixed messages word for word, without the caller being able to interrupt them. The agent says a message by name when its condition is met. Use it for disclosures and consent questions that must be said exactly as written. Set to `null` to disable this tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("say_verbatim")]
        public global::Cartesia.ManagedAgentConfigV1SystemToolsSayVerbatim? SayVerbatim { get; set; }

        /// <summary>
        /// Configuration for transferring the call. Set to `null` to disable this tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transfer_to_number")]
        public global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumber? TransferToNumber { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedAgentConfigV1SystemTools" /> class.
        /// </summary>
        /// <param name="endCall">
        /// Configuration for ending the call. Set to `null` to disable this tool.
        /// </param>
        /// <param name="sendDtmf">
        /// Configuration for sending DTMF tones. Set to `null` to disable this tool.
        /// </param>
        /// <param name="skipTurn">
        /// Configuration for skipping the agent's turn. Set to `null` to disable this tool.
        /// </param>
        /// <param name="voicemailDetection">
        /// Configuration for detecting voicemail. Set to `null` to disable this tool.
        /// </param>
        /// <param name="sayVerbatim">
        /// Say fixed messages word for word, without the caller being able to interrupt them. The agent says a message by name when its condition is met. Use it for disclosures and consent questions that must be said exactly as written. Set to `null` to disable this tool.
        /// </param>
        /// <param name="transferToNumber">
        /// Configuration for transferring the call. Set to `null` to disable this tool.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ManagedAgentConfigV1SystemTools(
            global::Cartesia.ManagedAgentConfigV1SystemToolsEndCall? endCall,
            global::Cartesia.ManagedAgentConfigV1SystemToolsSendDtmf? sendDtmf,
            global::Cartesia.ManagedAgentConfigV1SystemToolsSkipTurn? skipTurn,
            global::Cartesia.ManagedAgentConfigV1SystemToolsVoicemailDetection? voicemailDetection,
            global::Cartesia.ManagedAgentConfigV1SystemToolsSayVerbatim? sayVerbatim,
            global::Cartesia.ManagedAgentConfigV1SystemToolsTransferToNumber? transferToNumber)
        {
            this.EndCall = endCall;
            this.SendDtmf = sendDtmf;
            this.SkipTurn = skipTurn;
            this.VoicemailDetection = voicemailDetection;
            this.SayVerbatim = sayVerbatim;
            this.TransferToNumber = transferToNumber;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ManagedAgentConfigV1SystemTools" /> class.
        /// </summary>
        public ManagedAgentConfigV1SystemTools()
        {
        }

    }
}