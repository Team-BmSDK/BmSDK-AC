namespace BmSDK.Engine;

/// <summary>
/// Interface for (primarily) dynamic objects which should affect the navigation mesh at runtime.
/// <para/>
/// Used to split the navmesh poly with the shape provided. And then Interface_NavMeshPathObject will do the
/// work for determining whether or not a path is valid IF you have PreserveInternalPolys returning TRUE.
/// Otherwise those polys have been removed from the navmesh (e.g. a giant metal cube landing on the ground).
/// </summary>
public partial interface Interface_NavMeshPathObstacle : BmSDK.Interface
{
    /// <summary>
    /// enum used to describe what this path obstacle did WRT to edges being added for it
    /// </summary>
    public enum EEdgeHandlingStatus : byte
    {
        /// <summary>
        /// added edges for both directions (nothing further needed)
        /// </summary>
        EHS_AddedBothDirs = 0,
        /// <summary>
        /// added edge from source poly to dest poly (poly 0 -&gt; poly 1)
        /// </summary>
        EHS_Added0to1 = 1,
        /// <summary>
        /// added edge from dest poly to source poly (Poly 1 -&gt; Poly 0)
        /// </summary>
        EHS_Added1to0 = 2,
        /// <summary>
        /// didn't add anything
        /// </summary>
        EHS_AddedNone = 3,
        EHS_MAX = 4,
    }
}
