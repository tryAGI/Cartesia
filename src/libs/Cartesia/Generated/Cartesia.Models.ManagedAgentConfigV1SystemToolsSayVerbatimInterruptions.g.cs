
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// How the agent handles the caller speaking during the message, which they cannot interrupt. `respond_after` replies to what they said once the message has played, and `ignore` keeps it as context without replying. Defaults to `respond_after`.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions
    {
        /// <summary>
        ///
        /// </summary>
        Ignore,
        /// <summary>
        ///
        /// </summary>
        RespondAfter,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ManagedAgentConfigV1SystemToolsSayVerbatimInterruptionsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions.Ignore => "ignore",
                ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions.RespondAfter => "respond_after",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions? ToEnum(string value)
        {
            return value switch
            {
                "ignore" => ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions.Ignore,
                "respond_after" => ManagedAgentConfigV1SystemToolsSayVerbatimInterruptions.RespondAfter,
                _ => null,
            };
        }
    }
}