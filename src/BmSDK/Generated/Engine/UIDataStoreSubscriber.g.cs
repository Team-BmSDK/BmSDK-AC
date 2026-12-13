#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.Engine;

/// <summary>
/// Interface: UIDataStoreSubscriber<br/>
/// (size = 44)
/// (flags = 134234259)
/// </summary>
public partial interface UIDataStoreSubscriber : BmSDK.Interface
{
    /// <summary>
    /// Function: NotifyDataStoreValueUpdated
    /// </summary>
    public unsafe void NotifyDataStoreValueUpdated(BmSDK.Engine.UIDataStore SourceDataStore, bool bValuesInvalidated, BmSDK.FName PropertyTag, BmSDK.Engine.UIDataProvider SourceProvider, int ArrayIndex);
}
