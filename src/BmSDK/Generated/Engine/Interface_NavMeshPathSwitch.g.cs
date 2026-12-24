namespace BmSDK.Engine;

/// <summary>
/// Interface for path objects which need to interface with the navmesh
/// </summary>
public partial interface Interface_NavMeshPathSwitch : BmSDK.Engine.Interface_NavMeshPathObject
{
    /// <summary>
    /// called to tell the AI to do wahtever it needs to to activate this switch
    /// </summary>
    public unsafe bool AIActivateSwitch(BmSDK.Engine.AIController AI);
}
