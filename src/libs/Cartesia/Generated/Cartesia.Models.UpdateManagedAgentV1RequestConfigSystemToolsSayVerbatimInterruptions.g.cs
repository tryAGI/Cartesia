
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// How the agent handles the caller speaking during the message, which they cannot interrupt. `respond_after` replies to what they said once the message has played, and `ignore` keeps it as context without replying. Defaults to `respond_after`.
    /// </summary>
    public enum UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions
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
    public static class UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptionsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions value)
        {
            return value switch
            {
                UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions.Ignore => "ignore",
                UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions.RespondAfter => "respond_after",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions? ToEnum(string value)
        {
            return value switch
            {
                "ignore" => UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions.Ignore,
                "respond_after" => UpdateManagedAgentV1RequestConfigSystemToolsSayVerbatimInterruptions.RespondAfter,
                _ => null,
            };
        }
    }
}