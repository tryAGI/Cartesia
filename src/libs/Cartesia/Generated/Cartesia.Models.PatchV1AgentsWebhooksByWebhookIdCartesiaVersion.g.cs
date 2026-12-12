
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// Default Value: 2026-08-14<br/>
    /// Example: 2026-08-14
    /// </summary>
    public enum PatchV1AgentsWebhooksByWebhookIdCartesiaVersion
    {
        /// <summary>
        ///
        /// </summary>
        x20260814,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PatchV1AgentsWebhooksByWebhookIdCartesiaVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchV1AgentsWebhooksByWebhookIdCartesiaVersion value)
        {
            return value switch
            {
                PatchV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814 => "2026-08-14",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchV1AgentsWebhooksByWebhookIdCartesiaVersion? ToEnum(string value)
        {
            return value switch
            {
                "2026-08-14" => PatchV1AgentsWebhooksByWebhookIdCartesiaVersion.x20260814,
                _ => null,
            };
        }
    }
}