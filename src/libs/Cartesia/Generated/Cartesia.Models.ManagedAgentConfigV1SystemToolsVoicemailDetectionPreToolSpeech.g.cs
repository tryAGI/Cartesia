
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// For voicemail, `auto` and `off` play the configured message without asking the agent to speak first. `force` asks the agent to speak before the message.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech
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
    public static class ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeechExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech.Auto => "auto",
                ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech.Force => "force",
                ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech.Auto,
                "force" => ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech.Force,
                "off" => ManagedAgentConfigV1SystemToolsVoicemailDetectionPreToolSpeech.Off,
                _ => null,
            };
        }
    }
}