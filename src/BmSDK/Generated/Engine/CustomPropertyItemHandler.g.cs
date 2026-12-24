namespace BmSDK.Engine;

/// <summary>
/// Provides an interface for overriding the default behavior of routing and applying property values received
/// from a custom editor property window item.
/// <para/>
/// Classes which implement this interface would also need to specify custom property item windows
/// <br/>See: UnrealEd.CustomPropertyItemBindings
/// </summary>
public partial interface CustomPropertyItemHandler : BmSDK.Interface
{
}
