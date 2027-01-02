
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Controls whether the agent speaks before using the tool. `auto` lets the agent decide, `force` asks the agent to speak first, and `off` doesn't ask it to.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech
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
    public static class ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech.Auto => "auto",
                ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech.Force => "force",
                ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech.Auto,
                "force" => ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech.Force,
                "off" => ManagedAgentConfigV1SystemToolsSendDtmfPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}