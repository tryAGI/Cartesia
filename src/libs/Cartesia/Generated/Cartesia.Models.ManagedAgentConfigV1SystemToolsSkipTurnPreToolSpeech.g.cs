
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Controls whether the agent speaks before using the tool. `auto` lets the agent decide, `force` asks the agent to speak first, and `off` doesn't ask it to.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Force,
        /// <summary>
        ///
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech.Auto => "auto",
                ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech.Force => "force",
                ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech.Auto,
                "force" => ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech.Force,
                "off" => ManagedAgentConfigV1SystemToolsSkipTurnPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}