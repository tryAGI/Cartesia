
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Noise suppression applied to incoming audio during this call. Use `off` to disable it, `auto` for the default level, or `max` for stronger suppression.
    /// </summary>
    public enum AgentSessionConfigAudioInputNoiseSuppression
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Max,
        /// <summary>
        ///
        /// </summary>
        Off,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentSessionConfigAudioInputNoiseSuppressionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentSessionConfigAudioInputNoiseSuppression value)
        {
            return value switch
            {
                AgentSessionConfigAudioInputNoiseSuppression.Auto => "auto",
                AgentSessionConfigAudioInputNoiseSuppression.Max => "max",
                AgentSessionConfigAudioInputNoiseSuppression.Off => "off",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentSessionConfigAudioInputNoiseSuppression? ToEnum(string value)
        {
            return value switch
            {
                "auto" => AgentSessionConfigAudioInputNoiseSuppression.Auto,
                "max" => AgentSessionConfigAudioInputNoiseSuppression.Max,
                "off" => AgentSessionConfigAudioInputNoiseSuppression.Off,
                _ => null,
            };
        }
    }
}