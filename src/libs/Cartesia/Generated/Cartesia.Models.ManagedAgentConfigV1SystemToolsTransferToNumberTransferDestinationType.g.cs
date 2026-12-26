
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// The destination type.
    /// </summary>
    public enum ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType
    {
        /// <summary>
        ///
        /// </summary>
        Phone,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType value)
        {
            return value switch
            {
                ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType.Phone => "phone",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType? ToEnum(string value)
        {
            return value switch
            {
                "phone" => ManagedAgentConfigV1SystemToolsTransferToNumberTransferDestinationType.Phone,
                _ => null,
            };
        }
    }
}