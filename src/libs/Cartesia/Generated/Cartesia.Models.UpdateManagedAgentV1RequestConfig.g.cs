
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateManagedAgentV1RequestConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        public global::Cartesia.UpdateManagedAgentV1RequestConfigAudio? Audio { get; set; }

        /// <summary>
        /// Sample values for Playground test calls. Production calls never use them.<br/>
        /// Replaces saved samples on update. Omit to keep them, or send `{}` to clear them.<br/>
        /// Variable names are case-sensitive, up to 64 characters, and use letters, digits, or underscores. Start with a letter or underscore; `system__` and `secret__` prefixes are reserved. Limited to 16 KiB of UTF-8 JSON.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dynamic_variable_placeholders")]
        public global::Cartesia.ManagedAgentDynamicVariablePlaceholdersV1? DynamicVariablePlaceholders { get; set; }

        /// <summary>
        /// ID of the agent's [post-call webhook](/agents/webhooks). It receives `call_ended` after each call, or the legacy events if it's a legacy webhook. `null` sends none
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("event_webhook_id")]
        public string? EventWebhookId { get; set; }

        /// <summary>
        /// ID of the [pre-call webhook](/agents/webhooks#pre-call-webhooks) that supplies dynamic variables before each inbound phone call, and before outbound calls that supply none. It must be created with `POST /v1/agents/webhooks`; a legacy webhook returns a `400` with `error_code` `webhook_legacy_unsupported`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initiation_webhook_id")]
        public string? InitiationWebhookId { get; set; }

        /// <summary>
        /// Message the agent says when the conversation begins. Set to `null` to wait for the user to speak first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_message")]
        public string? InitialMessage { get; set; }

        /// <summary>
        /// Controls how the agent handles interruptions while `initial_message` plays. `allow` lets the caller interrupt it, `ignore` plays it in full and adds what the caller says meanwhile to the LLM context without answering it, and `respond_after` plays it in full, then replies. Defaults to `allow`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initial_message_interruptions")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Cartesia.JsonConverters.ManagedAgentInitialMessageInterruptionsV1JsonConverter))]
        public global::Cartesia.ManagedAgentInitialMessageInterruptionsV1? InitialMessageInterruptions { get; set; }

        /// <summary>
        /// Instructions that define the agent's behavior. Supports dynamic variables such as `{{name}}`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public global::Cartesia.UpdateManagedAgentV1RequestConfigLanguage? Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public global::Cartesia.UpdateManagedAgentV1RequestConfigModel? Model { get; set; }

        /// <summary>
        /// Optimizes the system prompt with guidelines for natural and realistic speech. Defaults to `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_optimization")]
        public bool? PromptOptimization { get; set; }

        /// <summary>
        /// Starts LLM generation on an eager end-of-turn prediction to reduce response latency. Omit from an update to preserve the current setting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speculative_generation")]
        public bool? SpeculativeGeneration { get; set; }

        /// <summary>
        /// Built-in tools available to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_tools")]
        public global::Cartesia.UpdateManagedAgentV1RequestConfigSystemTools? SystemTools { get; set; }

        /// <summary>
        /// IANA time zone for `{{system__time}}`. Defaults to `UTC`.<br/>
        /// Example: America/Los_Angeles
        /// </summary>
        /// <example>America/Los_Angeles</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// Tools available to the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Cartesia.ManagedAgentToolReferenceV1>? Tools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("turn")]
        public global::Cartesia.UpdateManagedAgentV1RequestConfigTurn? Turn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateManagedAgentV1RequestConfig" /> class.
        /// </summary>
        /// <param name="audio"></param>
        /// <param name="dynamicVariablePlaceholders">
        /// Sample values for Playground test calls. Production calls never use them.<br/>
        /// Replaces saved samples on update. Omit to keep them, or send `{}` to clear them.<br/>
        /// Variable names are case-sensitive, up to 64 characters, and use letters, digits, or underscores. Start with a letter or underscore; `system__` and `secret__` prefixes are reserved. Limited to 16 KiB of UTF-8 JSON.
        /// </param>
        /// <param name="eventWebhookId">
        /// ID of the agent's [post-call webhook](/agents/webhooks). It receives `call_ended` after each call, or the legacy events if it's a legacy webhook. `null` sends none
        /// </param>
        /// <param name="initiationWebhookId">
        /// ID of the [pre-call webhook](/agents/webhooks#pre-call-webhooks) that supplies dynamic variables before each inbound phone call, and before outbound calls that supply none. It must be created with `POST /v1/agents/webhooks`; a legacy webhook returns a `400` with `error_code` `webhook_legacy_unsupported`
        /// </param>
        /// <param name="initialMessage">
        /// Message the agent says when the conversation begins. Set to `null` to wait for the user to speak first.
        /// </param>
        /// <param name="initialMessageInterruptions">
        /// Controls how the agent handles interruptions while `initial_message` plays. `allow` lets the caller interrupt it, `ignore` plays it in full and adds what the caller says meanwhile to the LLM context without answering it, and `respond_after` plays it in full, then replies. Defaults to `allow`.
        /// </param>
        /// <param name="instructions">
        /// Instructions that define the agent's behavior. Supports dynamic variables such as `{{name}}`.
        /// </param>
        /// <param name="language"></param>
        /// <param name="model"></param>
        /// <param name="promptOptimization">
        /// Optimizes the system prompt with guidelines for natural and realistic speech. Defaults to `true`.
        /// </param>
        /// <param name="speculativeGeneration">
        /// Starts LLM generation on an eager end-of-turn prediction to reduce response latency. Omit from an update to preserve the current setting.
        /// </param>
        /// <param name="systemTools">
        /// Built-in tools available to the agent.
        /// </param>
        /// <param name="timezone">
        /// IANA time zone for `{{system__time}}`. Defaults to `UTC`.<br/>
        /// Example: America/Los_Angeles
        /// </param>
        /// <param name="tools">
        /// Tools available to the agent.
        /// </param>
        /// <param name="turn"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateManagedAgentV1RequestConfig(
            global::Cartesia.UpdateManagedAgentV1RequestConfigAudio? audio,
            global::Cartesia.ManagedAgentDynamicVariablePlaceholdersV1? dynamicVariablePlaceholders,
            string? eventWebhookId,
            string? initiationWebhookId,
            string? initialMessage,
            global::Cartesia.ManagedAgentInitialMessageInterruptionsV1? initialMessageInterruptions,
            string? instructions,
            global::Cartesia.UpdateManagedAgentV1RequestConfigLanguage? language,
            global::Cartesia.UpdateManagedAgentV1RequestConfigModel? model,
            bool? promptOptimization,
            bool? speculativeGeneration,
            global::Cartesia.UpdateManagedAgentV1RequestConfigSystemTools? systemTools,
            string? timezone,
            global::System.Collections.Generic.IList<global::Cartesia.ManagedAgentToolReferenceV1>? tools,
            global::Cartesia.UpdateManagedAgentV1RequestConfigTurn? turn)
        {
            this.Audio = audio;
            this.DynamicVariablePlaceholders = dynamicVariablePlaceholders;
            this.EventWebhookId = eventWebhookId;
            this.InitiationWebhookId = initiationWebhookId;
            this.InitialMessage = initialMessage;
            this.InitialMessageInterruptions = initialMessageInterruptions;
            this.Instructions = instructions;
            this.Language = language;
            this.Model = model;
            this.PromptOptimization = promptOptimization;
            this.SpeculativeGeneration = speculativeGeneration;
            this.SystemTools = systemTools;
            this.Timezone = timezone;
            this.Tools = tools;
            this.Turn = turn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateManagedAgentV1RequestConfig" /> class.
        /// </summary>
        public UpdateManagedAgentV1RequestConfig()
        {
        }

    }
}