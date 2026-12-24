namespace BmSDK.Engine;

/// <summary>
/// Provides an interface for working with objects which retrieve data using data stores.
/// </summary>
public partial interface UIDataStoreSubscriber : BmSDK.Interface
{
    /// <summary>
    /// Handler for the UIDataStore.OnDataStoreValueUpdated delegate. Used by data stores to indicate that some data provided by the data
    /// has changed. Subscribers should use this function to refresh any data store values being displayed with the updated value.
    /// notify subscribers when they should refresh their values from this data store.
    /// </summary>
    /// <param name="SourceDataStore">
    /// the data store that generated the refresh notification; useful for subscribers with multiple data store
    /// bindings, to tell which data store sent the notification.
    /// </param>
    /// <param name="bValuesInvalidated">
    /// TRUE if the data values were completely invalidated; suggest a full refresh rather than an update (i.e. in lists)
    /// </param>
    /// <param name="PropertyTag">
    /// the tag associated with the data field that was updated; Subscribers can use this tag to determine whether
    /// there is any need to refresh their data values.
    /// </param>
    /// <param name="SourceProvider">
    /// for data stores which contain nested providers, the provider that contains the data which changed.
    /// </param>
    /// <param name="ArrayIndex">
    /// for collection fields, indicates which element was changed. value of INDEX_NONE indicates not an array
    /// or that the entire array was updated.
    /// </param>
    public unsafe void NotifyDataStoreValueUpdated(BmSDK.Engine.UIDataStore SourceDataStore, bool bValuesInvalidated, BmSDK.FName PropertyTag, BmSDK.Engine.UIDataProvider SourceProvider, int ArrayIndex);
}
