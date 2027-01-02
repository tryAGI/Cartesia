
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Controls how the agent handles interruptions while `initial_message` plays during this call. `allow` lets the caller interrupt it, `ignore` plays it in full without replying, and `respond_after` plays it in full, then replies.
    /// </summary>
    public enum AgentSessionConfigInitialMessageInterruptions
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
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
    public static class AgentSessionConfigInitialMessageInterruptionsExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionConfigInitialMessageInterruptions value)
        {
            return value switch
            {
                AgentSessionConfigInitialMessageInterruptions.Allow => "allow",
                AgentSessionConfigInitialMessageInterruptions.Ignore => "ignore",
                AgentSessionConfigInitialMessageInterruptions.RespondAfter => "respond_after",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionConfigInitialMessageInterruptions? ToEnum(string value)
        {
            return value switch
            {
                "allow" => AgentSessionConfigInitialMessageInterruptions.Allow,
                "ignore" => AgentSessionConfigInitialMessageInterruptions.Ignore,
                "respond_after" => AgentSessionConfigInitialMessageInterruptions.RespondAfter,
                _ => null,
            };
        }
    }
}