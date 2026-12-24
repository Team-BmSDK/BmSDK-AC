namespace BmSDK.Engine;

/// <summary>
/// This interface provides account creation and enumeration functions
/// </summary>
public partial interface OnlineAccountInterface : BmSDK.Interface
{
    /// <summary>
    /// Fetches a list of local accounts
    /// </summary>
    /// <param name="Accounts">
    /// the array that is populated with the accounts
    /// </param>
    /// <returns>
    /// true if the list was read, false otherwise
    /// </returns>
    public unsafe bool GetLocalAccountNames(out BmSDK.TArray<BmSDK.FString> Accounts);

    /// <summary>
    /// Deletes a local account if the password matches
    /// </summary>
    /// <param name="UserName">
    /// the unique nickname of the account
    /// </param>
    /// <param name="Password">
    /// the password securing the account
    /// </param>
    /// <returns>
    /// true if the account was deleted, false otherwise
    /// </returns>
    public unsafe bool DeleteLocalAccount(BmSDK.FString UserName, BmSDK.FString Password = default);

    /// <summary>
    /// Changes the name of a local account
    /// </summary>
    /// <param name="Password">
    /// the password securing the account
    /// </param>
    /// <returns>
    /// true if the account was renamed, false otherwise
    /// </returns>
    public unsafe bool RenameLocalAccount(BmSDK.FString NewUserName, BmSDK.FString OldUserName, BmSDK.FString Password = default);

    /// <summary>
    /// Creates a non-networked account on the local system. Password is only used
    /// when supplied. Otherwise the account is not secured.
    /// </summary>
    /// <param name="UserName">
    /// the unique nickname of the account
    /// </param>
    /// <param name="Password">
    /// the password securing the account
    /// </param>
    /// <returns>
    /// true if the account was created, false otherwise
    /// </returns>
    public unsafe bool CreateLocalAccount(BmSDK.FString UserName, BmSDK.FString Password = default);

    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="AccountCreateDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void ClearCreateOnlineAccountCompletedDelegate(System.IntPtr AccountCreateDelegate);

    /// <summary>
    /// Sets the delegate used to notify the gameplay code that account creation completed
    /// </summary>
    /// <param name="AccountCreateDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe void AddCreateOnlineAccountCompletedDelegate(System.IntPtr AccountCreateDelegate);

    /// <summary>
    /// Delegate used in notifying the UI/game that the account creation completed
    /// </summary>
    /// <param name="ErrorStatus">
    /// whether the account created successfully or not
    /// </param>
    public unsafe void OnCreateOnlineAccountCompleted(BmSDK.Engine.OnlineSubsystem.EOnlineAccountCreateStatus ErrorStatus);

    /// <summary>
    /// Creates a network enabled account on the online service
    /// </summary>
    /// <param name="UserName">
    /// the unique nickname of the account
    /// </param>
    /// <param name="Password">
    /// the password securing the account
    /// </param>
    /// <param name="EmailAddress">
    /// the address used to send password hints to
    /// </param>
    /// <param name="ProductKey">
    /// the unique id for this installed product
    /// </param>
    /// <returns>
    /// true if the account was created, false otherwise
    /// </returns>
    public unsafe bool CreateOnlineAccount(BmSDK.FString UserName, BmSDK.FString Password, BmSDK.FString EmailAddress, BmSDK.FString ProductKey = default);
}
