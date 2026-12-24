namespace BmSDK.Engine;

/// <summary>
/// Implement this interface to allow this object to perform special handling when 'linkselected' or 'unlinkselected'
/// is called from the editor (for example, if the user has two objects selected and calls linkselected and you want the objects
/// to bind themselves together in some fashion)
/// </summary>
public partial interface EditorLinkSelectionInterface : BmSDK.Interface
{
}
