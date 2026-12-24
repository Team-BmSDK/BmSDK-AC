namespace BmSDK.Engine;

/// <summary>
/// Interface for path objects which need to interface with the navmesh
/// <br/>- mostly provides a linkage from edges in the mesh to an object in the game. Useful for specifc edges which
/// need special handling (e.g. ladders). This interface does not provide methods for altaring the mesh at runtime, for that
/// see Interface_navMeshPathObstacle (which can be used in conjunction with this interface)
/// </summary>
public partial interface Interface_NavMeshPathObject : BmSDK.Interface
{
}
