namespace BmSDK.Engine;

/// <summary>
/// Interface for actors that use NavigationHandle
/// <br/>- implementations of this interface describe what constraints and parameters to use when searching for a path across the nav mesh
/// </summary>
public partial interface Interface_NavigationHandle : BmSDK.Interface
{
    /// <summary>
    /// this event is called when an edge is deleted that this handle is actively using
    /// </summary>
    public unsafe void NotifyPathChanged();
}
