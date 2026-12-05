
#nullable enable

namespace Cartesia
{
    /// <summary>
    /// How Cartesia assigns phone calls to version targets. `sticky_by_caller` keeps an external phone number on the same version while the traffic split stays the same. It uses the caller number for inbound calls and the destination number for outbound calls. `random_per_call` assigns each new phone call separately. Web calls that use traffic allocation are always assigned per call, so this setting does not affect them.
    /// </summary>
    public enum TrafficAllocationAssignmentStrategy
    {
        /// <summary>
        ///
        /// </summary>
        RandomPerCall,
        /// <summary>
        ///
        /// </summary>
        StickyByCaller,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TrafficAllocationAssignmentStrategyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrafficAllocationAssignmentStrategy value)
        {
            return value switch
            {
                TrafficAllocationAssignmentStrategy.RandomPerCall => "random_per_call",
                TrafficAllocationAssignmentStrategy.StickyByCaller => "sticky_by_caller",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrafficAllocationAssignmentStrategy? ToEnum(string value)
        {
            return value switch
            {
                "random_per_call" => TrafficAllocationAssignmentStrategy.RandomPerCall,
                "sticky_by_caller" => TrafficAllocationAssignmentStrategy.StickyByCaller,
                _ => null,
            };
        }
    }
}