
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Controls whether the agent speaks before using the tool. `auto` lets the agent decide, `force` asks the agent to speak first, and `off` doesn't ask it to.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech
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
    public static class ManagedAgentConfigV1SystemToolsEndCallPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech.Auto => "auto",
                ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech.Force => "force",
                ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech.Auto,
                "force" => ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech.Force,
                "off" => ManagedAgentConfigV1SystemToolsEndCallPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}