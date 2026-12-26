
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Custom values for this call. Supply values for variables used in the initial message. If you supply none or pass in an empty object, and the agent has a [pre-call webhook](/agents/webhooks#pre-call-webhooks), Cartesia requests the values from the webhook instead; otherwise, it is skipped.<br/>
    /// The webhook is also skipped if `config_overrides` is supplied in the outbound call. In that case, only these variable values are used.<br/>
    /// Names are case-sensitive, up to 64 characters, and use letters, digits, or underscores. Start with a letter or underscore; `system__` and `secret__` prefixes are reserved. Limited to 16 KiB of UTF-8 JSON.
    /// </summary>
    public sealed partial class AgentDynamicVariableInputs
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}