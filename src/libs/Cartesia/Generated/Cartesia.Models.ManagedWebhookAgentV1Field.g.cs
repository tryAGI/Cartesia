
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public enum ManagedWebhookAgentV1Field
    {
        /// <summary>
        ///
        /// </summary>
        EventWebhookId,
        /// <summary>
        ///
        /// </summary>
        InitiationWebhookId,
        /// <summary>
        ///
        /// </summary>
        WebhookId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ManagedWebhookAgentV1FieldExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedWebhookAgentV1Field value)
        {
            return value switch
            {
                ManagedWebhookAgentV1Field.EventWebhookId => "event_webhook_id",
                ManagedWebhookAgentV1Field.InitiationWebhookId => "initiation_webhook_id",
                ManagedWebhookAgentV1Field.WebhookId => "webhook_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedWebhookAgentV1Field? ToEnum(string value)
        {
            return value switch
            {
                "event_webhook_id" => ManagedWebhookAgentV1Field.EventWebhookId,
                "initiation_webhook_id" => ManagedWebhookAgentV1Field.InitiationWebhookId,
                "webhook_id" => ManagedWebhookAgentV1Field.WebhookId,
                _ => null,
            };
        }
    }
}