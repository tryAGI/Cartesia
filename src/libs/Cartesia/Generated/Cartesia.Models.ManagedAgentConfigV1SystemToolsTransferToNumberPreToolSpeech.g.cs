
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Controls whether the agent speaks before using the tool. `auto` lets the agent decide, `force` asks the agent to speak first, and `off` doesn't ask it to.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech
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
    public static class ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech.Auto => "auto",
                ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech.Force => "force",
                ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech.Auto,
                "force" => ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech.Force,
                "off" => ManagedAgentConfigV1SystemToolsTransferToNumberPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}