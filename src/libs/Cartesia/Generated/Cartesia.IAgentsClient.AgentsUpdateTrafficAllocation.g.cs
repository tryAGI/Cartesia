#nullable enable

namespace Cartesia
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Update Traffic Allocation
        /// </summary>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.TrafficAllocation> AgentsUpdateTrafficAllocationAsync(
            string agentId,

            global::Cartesia.UpdateTrafficAllocationRequest request,
            global::Cartesia.AgentsUpdateTrafficAllocationCartesiaVersion cartesiaVersion = global::Cartesia.AgentsUpdateTrafficAllocationCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Traffic Allocation
        /// </summary>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Cartesia.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.AutoSDKHttpResponse<global::Cartesia.TrafficAllocation>> AgentsUpdateTrafficAllocationAsResponseAsync(
            string agentId,

            global::Cartesia.UpdateTrafficAllocationRequest request,
            global::Cartesia.AgentsUpdateTrafficAllocationCartesiaVersion cartesiaVersion = global::Cartesia.AgentsUpdateTrafficAllocationCartesiaVersion.x20260814,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Traffic Allocation
        /// </summary>
        /// <param name="cartesiaVersion">
        /// Default Value: 2026-08-14<br/>
        /// Example: 2026-08-14
        /// </param>
        /// <param name="agentId"></param>
        /// <param name="targets">
        /// One to five unique versions whose percentages total exactly 100.
        /// </param>
        /// <param name="assignmentStrategy">
        /// Omit this field when you create an allocation to use `sticky_by_caller`. If an active allocation exists, omission preserves its assignment strategy.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Cartesia.TrafficAllocation> AgentsUpdateTrafficAllocationAsync(
            string agentId,
            global::System.Collections.Generic.IList<global::Cartesia.TrafficAllocationTarget> targets,
            global::Cartesia.AgentsUpdateTrafficAllocationCartesiaVersion cartesiaVersion = global::Cartesia.AgentsUpdateTrafficAllocationCartesiaVersion.x20260814,
            global::Cartesia.TrafficAllocationAssignmentStrategy? assignmentStrategy = default,
            global::Cartesia.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}