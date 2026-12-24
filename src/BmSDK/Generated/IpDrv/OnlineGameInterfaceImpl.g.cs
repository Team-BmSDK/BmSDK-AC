namespace BmSDK.IpDrv;

/// <summary>
/// Class that implements a cross platform version of the game interface
/// </summary>
public partial class OnlineGameInterfaceImpl : BmSDK.GameObject, BmSDK.Engine.OnlineGameInterface, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "IpDrv.OnlineGameInterfaceImpl", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as OnlineGameInterfaceImpl.
    /// </summary>
    public static OnlineGameInterfaceImpl DefaultObject => (OnlineGameInterfaceImpl)StaticClass().DefaultObject;

    internal OnlineGameInterfaceImpl() { }

    /// <summary>
    /// Constructs a new OnlineGameInterfaceImpl
    /// </summary>
    public OnlineGameInterfaceImpl(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, OnlineGameInterfaceImpl Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected OnlineGameInterfaceImpl(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<OnlineGameInterfaceImpl>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_OnQosStatusChanged;
    /// <summary>
    /// Delegate fired when QoS status has changed for a given search
    /// </summary>
    /// <param name="NumComplete">
    /// the number completed thus far
    /// </param>
    /// <param name="NumTotal">
    /// the number of QoS requests total
    /// </param>
    public unsafe virtual void OnQosStatusChanged(int NumComplete, int NumTotal)
    {
        if (__name_OnQosStatusChanged.Index == 0) __name_OnQosStatusChanged = new("OnQosStatusChanged");
        var funcManaged = this.FindFunction(__name_OnQosStatusChanged, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumComplete, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumTotal, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnJoinMigratedOnlineGameComplete;
    /// <summary>
    /// Delegate fired when the joing process for a migrated online game has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnJoinMigratedOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnJoinMigratedOnlineGameComplete.Index == 0) __name_OnJoinMigratedOnlineGameComplete = new("OnJoinMigratedOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnJoinMigratedOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnMigrateOnlineGameComplete;
    /// <summary>
    /// Delegate fired when a create request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnMigrateOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnMigrateOnlineGameComplete.Index == 0) __name_OnMigrateOnlineGameComplete = new("OnMigrateOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnMigrateOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnRecalculateSkillRatingComplete;
    /// <summary>
    /// Delegate fired when a skill rating request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnRecalculateSkillRatingComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnRecalculateSkillRatingComplete.Index == 0) __name_OnRecalculateSkillRatingComplete = new("OnRecalculateSkillRatingComplete");
        var funcManaged = this.FindFunction(__name_OnRecalculateSkillRatingComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AcceptGameInvite;
    /// <summary>
    /// Tells the online subsystem to accept the game invite that is currently pending
    /// </summary>
    /// <param name="LocalUserNum">
    /// the local user accepting the invite
    /// </param>
    /// <param name="SessionName">
    /// the name of the session this invite is to be known as
    /// </param>
    /// <returns>
    /// true if the game invite was able to be accepted, false otherwise
    /// </returns>
    public unsafe virtual bool AcceptGameInvite(byte LocalUserNum, BmSDK.FName SessionName)
    {
        if (__name_AcceptGameInvite.Index == 0) __name_AcceptGameInvite = new("AcceptGameInvite");
        var funcManaged = this.FindFunction(__name_AcceptGameInvite, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_ClearGameInviteAcceptedDelegate;
    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to request notification for
    /// </param>
    /// <param name="GameInviteAcceptedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearGameInviteAcceptedDelegate(byte LocalUserNum, System.IntPtr GameInviteAcceptedDelegate)
    {
        if (__name_ClearGameInviteAcceptedDelegate.Index == 0) __name_ClearGameInviteAcceptedDelegate = new("ClearGameInviteAcceptedDelegate");
        var funcManaged = this.FindFunction(__name_ClearGameInviteAcceptedDelegate, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GameInviteAcceptedDelegate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddGameInviteAcceptedDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code when a game invite has been accepted
    /// </summary>
    /// <param name="LocalUserNum">
    /// the user to request notification for
    /// </param>
    /// <param name="GameInviteAcceptedDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddGameInviteAcceptedDelegate(byte LocalUserNum, System.IntPtr GameInviteAcceptedDelegate)
    {
        if (__name_AddGameInviteAcceptedDelegate.Index == 0) __name_AddGameInviteAcceptedDelegate = new("AddGameInviteAcceptedDelegate");
        var funcManaged = this.FindFunction(__name_AddGameInviteAcceptedDelegate, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LocalUserNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(GameInviteAcceptedDelegate, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnGameInviteAccepted;
    /// <summary>
    /// Called when a user accepts a game invitation. Allows the gameplay code a chance
    /// to clean up any existing state before accepting the invite. The invite must be
    /// accepted by calling AcceptGameInvite() on the OnlineGameInterface after clean up
    /// has completed
    /// </summary>
    /// <param name="InviteResult">
    /// the search/settings for the game we're joining via invite
    /// </param>
    public unsafe virtual void OnGameInviteAccepted(out BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult InviteResult)
    {
        if (__name_OnGameInviteAccepted.Index == 0) __name_OnGameInviteAccepted = new("OnGameInviteAccepted");
        var funcManaged = this.FindFunction(__name_OnGameInviteAccepted, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        InviteResult = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_ClearArbitrationRegistrationCompleteDelegate;
    /// <summary>
    /// Removes the specified delegate from the notification list
    /// </summary>
    /// <param name="ArbitrationRegistrationCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearArbitrationRegistrationCompleteDelegate(System.IntPtr ArbitrationRegistrationCompleteDelegate)
    {
        if (__name_ClearArbitrationRegistrationCompleteDelegate.Index == 0) __name_ClearArbitrationRegistrationCompleteDelegate = new("ClearArbitrationRegistrationCompleteDelegate");
        var funcManaged = this.FindFunction(__name_ClearArbitrationRegistrationCompleteDelegate, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArbitrationRegistrationCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddArbitrationRegistrationCompleteDelegate;
    /// <summary>
    /// Sets the notification callback to use when arbitration registration has completed
    /// </summary>
    /// <param name="ArbitrationRegistrationCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddArbitrationRegistrationCompleteDelegate(System.IntPtr ArbitrationRegistrationCompleteDelegate)
    {
        if (__name_AddArbitrationRegistrationCompleteDelegate.Index == 0) __name_AddArbitrationRegistrationCompleteDelegate = new("AddArbitrationRegistrationCompleteDelegate");
        var funcManaged = this.FindFunction(__name_AddArbitrationRegistrationCompleteDelegate, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ArbitrationRegistrationCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnArbitrationRegistrationComplete;
    /// <summary>
    /// Delegate fired when the online game has completed registration for arbitration
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the that had arbitration pending
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnArbitrationRegistrationComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnArbitrationRegistrationComplete.Index == 0) __name_OnArbitrationRegistrationComplete = new("OnArbitrationRegistrationComplete");
        var funcManaged = this.FindFunction(__name_OnArbitrationRegistrationComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterForArbitration;
    /// <summary>
    /// Tells the game to register with the underlying arbitration server if available
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to register for arbitration with
    /// </param>
    public unsafe virtual bool RegisterForArbitration(BmSDK.FName SessionName)
    {
        if (__name_RegisterForArbitration.Index == 0) __name_RegisterForArbitration = new("RegisterForArbitration");
        var funcManaged = this.FindFunction(__name_RegisterForArbitration, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ClearEndOnlineGameCompleteDelegate;
    /// <summary>
    /// Removes the delegate from the notify list
    /// </summary>
    /// <param name="EndOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearEndOnlineGameCompleteDelegate(System.IntPtr EndOnlineGameCompleteDelegate)
    {
        if (__fn_ClearEndOnlineGameCompleteDelegate?.IsValid != true) __fn_ClearEndOnlineGameCompleteDelegate = this.FindFunction("ClearEndOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_ClearEndOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddEndOnlineGameCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game has
    /// transitioned to the ending state.
    /// </summary>
    /// <param name="EndOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddEndOnlineGameCompleteDelegate(System.IntPtr EndOnlineGameCompleteDelegate)
    {
        if (__fn_AddEndOnlineGameCompleteDelegate?.IsValid != true) __fn_AddEndOnlineGameCompleteDelegate = this.FindFunction("AddEndOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_AddEndOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnEndOnlineGameComplete;
    /// <summary>
    /// Delegate fired when the online game has transitioned to the ending game state
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the that was ended
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnEndOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnEndOnlineGameComplete.Index == 0) __name_OnEndOnlineGameComplete = new("OnEndOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnEndOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndOnlineGame;
    /// <summary>
    /// Marks an online game as having been ended
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the to end
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe virtual bool EndOnlineGame(BmSDK.FName SessionName)
    {
        if (__fn_EndOnlineGame?.IsValid != true) __fn_EndOnlineGame = this.FindFunction("EndOnlineGame", true);
        var funcManaged = __fn_EndOnlineGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ClearStartOnlineGameCompleteDelegate;
    /// <summary>
    /// Removes the delegate from the notify list
    /// </summary>
    /// <param name="StartOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearStartOnlineGameCompleteDelegate(System.IntPtr StartOnlineGameCompleteDelegate)
    {
        if (__fn_ClearStartOnlineGameCompleteDelegate?.IsValid != true) __fn_ClearStartOnlineGameCompleteDelegate = this.FindFunction("ClearStartOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_ClearStartOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddStartOnlineGameCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game has
    /// transitioned to the started state.
    /// </summary>
    /// <param name="StartOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddStartOnlineGameCompleteDelegate(System.IntPtr StartOnlineGameCompleteDelegate)
    {
        if (__fn_AddStartOnlineGameCompleteDelegate?.IsValid != true) __fn_AddStartOnlineGameCompleteDelegate = this.FindFunction("AddStartOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_AddStartOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnStartOnlineGameComplete;
    /// <summary>
    /// Delegate fired when the online game has transitioned to the started state
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the that has transitioned to started
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnStartOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnStartOnlineGameComplete.Index == 0) __name_OnStartOnlineGameComplete = new("OnStartOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnStartOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartOnlineGame;
    /// <summary>
    /// Marks an online game as in progress (as opposed to being in lobby or pending)
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session that is being started
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe virtual bool StartOnlineGame(BmSDK.FName SessionName)
    {
        if (__fn_StartOnlineGame?.IsValid != true) __fn_StartOnlineGame = this.FindFunction("StartOnlineGame", true);
        var funcManaged = __fn_StartOnlineGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_OnUnregisterPlayerComplete;
    /// <summary>
    /// Delegate fired when the unregistration process has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player left
    /// </param>
    /// <param name="PlayerID">
    /// the player that was unregistered from the online service
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnUnregisterPlayerComplete(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, bool bWasSuccessful)
    {
        if (__name_OnUnregisterPlayerComplete.Index == 0) __name_OnUnregisterPlayerComplete = new("OnUnregisterPlayerComplete");
        var funcManaged = this.FindFunction(__name_OnUnregisterPlayerComplete, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerID, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UnregisterPlayer;
    /// <summary>
    /// Unregisters a player with the online service as being part of the online game
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player is leaving
    /// </param>
    /// <param name="PlayerID">
    /// the player to unregister with the online service
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe virtual bool UnregisterPlayer(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID)
    {
        if (__name_UnregisterPlayer.Index == 0) __name_UnregisterPlayer = new("UnregisterPlayer");
        var funcManaged = this.FindFunction(__name_UnregisterPlayer, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerID, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_OnRegisterPlayerComplete;
    /// <summary>
    /// Delegate fired when the registration process has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player joined or not
    /// </param>
    /// <param name="PlayerID">
    /// the player that was unregistered from the online service
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnRegisterPlayerComplete(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, bool bWasSuccessful)
    {
        if (__name_OnRegisterPlayerComplete.Index == 0) __name_OnRegisterPlayerComplete = new("OnRegisterPlayerComplete");
        var funcManaged = this.FindFunction(__name_OnRegisterPlayerComplete, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerID, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterPlayer;
    /// <summary>
    /// Registers a player with the online service as being part of the online game
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session the player is joining
    /// </param>
    /// <param name="bWasInvited">
    /// whether the player was invited to the game or searched for it
    /// </param>
    /// <returns>
    /// true if the call succeeds, false otherwise
    /// </returns>
    public unsafe virtual bool RegisterPlayer(BmSDK.FName SessionName, BmSDK.Engine.OnlineSubsystem.FUniqueNetId PlayerID, bool bWasInvited)
    {
        if (__name_RegisterPlayer.Index == 0) __name_RegisterPlayer = new("RegisterPlayer");
        var funcManaged = this.FindFunction(__name_RegisterPlayer, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerID, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasInvited, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_GetResolvedConnectString;
    /// <summary>
    /// Returns the platform specific connection information for joining the match.
    /// Call this function from the delegate of join completion
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to fetch the connection information for
    /// </param>
    /// <param name="ConnectInfo">
    /// the out var containing the platform specific connection information
    /// </param>
    /// <returns>
    /// true if the call was successful, false otherwise
    /// </returns>
    public unsafe virtual bool GetResolvedConnectString(BmSDK.FName SessionName, out BmSDK.FString ConnectInfo)
    {
        if (__fn_GetResolvedConnectString?.IsValid != true) __fn_GetResolvedConnectString = this.FindFunction("GetResolvedConnectString", true);
        var funcManaged = __fn_GetResolvedConnectString;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        ConnectInfo = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FString>(paramsPtr + 8);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_ClearJoinOnlineGameCompleteDelegate;
    /// <summary>
    /// Removes the delegate from the notify list
    /// </summary>
    /// <param name="JoinOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearJoinOnlineGameCompleteDelegate(System.IntPtr JoinOnlineGameCompleteDelegate)
    {
        if (__fn_ClearJoinOnlineGameCompleteDelegate?.IsValid != true) __fn_ClearJoinOnlineGameCompleteDelegate = this.FindFunction("ClearJoinOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_ClearJoinOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(JoinOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddJoinOnlineGameCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the join request they
    /// kicked off has completed
    /// </summary>
    /// <param name="JoinOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddJoinOnlineGameCompleteDelegate(System.IntPtr JoinOnlineGameCompleteDelegate)
    {
        if (__fn_AddJoinOnlineGameCompleteDelegate?.IsValid != true) __fn_AddJoinOnlineGameCompleteDelegate = this.FindFunction("AddJoinOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_AddJoinOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(JoinOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnJoinOnlineGameComplete;
    /// <summary>
    /// Delegate fired when the joing process for an online game has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnJoinOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnJoinOnlineGameComplete.Index == 0) __name_OnJoinOnlineGameComplete = new("OnJoinOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnJoinOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_JoinOnlineGame;
    /// <summary>
    /// Joins the game specified
    /// </summary>
    /// <param name="PlayerNum">
    /// the index of the player searching for a match
    /// </param>
    /// <param name="SessionName">
    /// the name of the session to join
    /// </param>
    /// <param name="DesiredGame">
    /// the desired game to join
    /// </param>
    /// <returns>
    /// true if the call completed successfully, false otherwise
    /// </returns>
    public unsafe virtual bool JoinOnlineGame(byte PlayerNum, BmSDK.FName SessionName, out BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult DesiredGame)
    {
        if (__fn_JoinOnlineGame?.IsValid != true) __fn_JoinOnlineGame = this.FindFunction("JoinOnlineGame", true);
        var funcManaged = __fn_JoinOnlineGame;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        DesiredGame = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSearch.FOnlineGameSearchResult>(paramsPtr + 12);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.Function __fn_FreeSearchResults;
    /// <summary>
    /// Cleans up any platform specific allocated data contained in the search results
    /// </summary>
    /// <param name="Search">
    /// the object to free search results for
    /// </param>
    /// <returns>
    /// true if successful, false otherwise
    /// </returns>
    public unsafe virtual bool FreeSearchResults(BmSDK.Engine.OnlineGameSearch Search)
    {
        if (__fn_FreeSearchResults?.IsValid != true) __fn_FreeSearchResults = this.FindFunction("FreeSearchResults", true);
        var funcManaged = __fn_FreeSearchResults;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Search, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_OnCancelFindOnlineGamesComplete;
    /// <summary>
    /// Delegate fired when the cancellation of a search for an online game has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnCancelFindOnlineGamesComplete(bool bWasSuccessful)
    {
        if (__name_OnCancelFindOnlineGamesComplete.Index == 0) __name_OnCancelFindOnlineGamesComplete = new("OnCancelFindOnlineGamesComplete");
        var funcManaged = this.FindFunction(__name_OnCancelFindOnlineGamesComplete, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddFindOnlineGamesCompleteDelegate;
    /// <summary>
    /// Adds the delegate used to notify the gameplay code that the search they
    /// kicked off has completed
    /// </summary>
    /// <param name="FindOnlineGamesCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddFindOnlineGamesCompleteDelegate(System.IntPtr FindOnlineGamesCompleteDelegate)
    {
        if (__fn_AddFindOnlineGamesCompleteDelegate?.IsValid != true) __fn_AddFindOnlineGamesCompleteDelegate = this.FindFunction("AddFindOnlineGamesCompleteDelegate", true);
        var funcManaged = __fn_AddFindOnlineGamesCompleteDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FindOnlineGamesCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FindOnlineGames;
    /// <summary>
    /// Searches for games matching the settings specified
    /// </summary>
    /// <param name="SearchingPlayerNum">
    /// the index of the player searching for a match
    /// </param>
    /// <param name="SearchSettings">
    /// the desired settings that the returned sessions will have
    /// </param>
    /// <returns>
    /// true if successful searching for sessions, false otherwise
    /// </returns>
    public unsafe virtual bool FindOnlineGames(byte SearchingPlayerNum, BmSDK.Engine.OnlineGameSearch SearchSettings)
    {
        if (__fn_FindOnlineGames?.IsValid != true) __fn_FindOnlineGames = this.FindFunction("FindOnlineGames", true);
        var funcManaged = __fn_FindOnlineGames;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SearchingPlayerNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SearchSettings, paramsPtr + 4);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_ClearDestroyOnlineGameCompleteDelegate;
    /// <summary>
    /// Removes the delegate from the notification list
    /// </summary>
    /// <param name="DestroyOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearDestroyOnlineGameCompleteDelegate(System.IntPtr DestroyOnlineGameCompleteDelegate)
    {
        if (__fn_ClearDestroyOnlineGameCompleteDelegate?.IsValid != true) __fn_ClearDestroyOnlineGameCompleteDelegate = this.FindFunction("ClearDestroyOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_ClearDestroyOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DestroyOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddDestroyOnlineGameCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game they
    /// destroyed has completed the destruction process
    /// </summary>
    /// <param name="DestroyOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddDestroyOnlineGameCompleteDelegate(System.IntPtr DestroyOnlineGameCompleteDelegate)
    {
        if (__fn_AddDestroyOnlineGameCompleteDelegate?.IsValid != true) __fn_AddDestroyOnlineGameCompleteDelegate = this.FindFunction("AddDestroyOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_AddDestroyOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DestroyOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnDestroyOnlineGameComplete;
    /// <summary>
    /// Delegate fired when a destroying an online game has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnDestroyOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnDestroyOnlineGameComplete.Index == 0) __name_OnDestroyOnlineGameComplete = new("OnDestroyOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnDestroyOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DestroyOnlineGame;
    /// <summary>
    /// Destroys the current online game
    /// <br/>NOTE: online game de-registration is an async process and does not complete
    /// until the OnDestroyOnlineGameComplete delegate is called.
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to delete
    /// </param>
    /// <returns>
    /// true if successful destroying the session, false otherwsie
    /// </returns>
    public unsafe virtual bool DestroyOnlineGame(BmSDK.FName SessionName)
    {
        if (__fn_DestroyOnlineGame?.IsValid != true) __fn_DestroyOnlineGame = this.FindFunction("DestroyOnlineGame", true);
        var funcManaged = __fn_DestroyOnlineGame;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_OnUpdateOnlineGameComplete;
    /// <summary>
    /// Delegate fired when a update request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnUpdateOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnUpdateOnlineGameComplete.Index == 0) __name_OnUpdateOnlineGameComplete = new("OnUpdateOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnUpdateOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearCreateOnlineGameCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game they
    /// created has completed the creation process
    /// </summary>
    /// <param name="CreateOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void ClearCreateOnlineGameCompleteDelegate(System.IntPtr CreateOnlineGameCompleteDelegate)
    {
        if (__fn_ClearCreateOnlineGameCompleteDelegate?.IsValid != true) __fn_ClearCreateOnlineGameCompleteDelegate = this.FindFunction("ClearCreateOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_ClearCreateOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CreateOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddCreateOnlineGameCompleteDelegate;
    /// <summary>
    /// Sets the delegate used to notify the gameplay code that the online game they
    /// created has completed the creation process
    /// </summary>
    /// <param name="CreateOnlineGameCompleteDelegate">
    /// the delegate to use for notifications
    /// </param>
    public unsafe virtual void AddCreateOnlineGameCompleteDelegate(System.IntPtr CreateOnlineGameCompleteDelegate)
    {
        if (__fn_AddCreateOnlineGameCompleteDelegate?.IsValid != true) __fn_AddCreateOnlineGameCompleteDelegate = this.FindFunction("AddCreateOnlineGameCompleteDelegate", true);
        var funcManaged = __fn_AddCreateOnlineGameCompleteDelegate;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CreateOnlineGameCompleteDelegate, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnCreateOnlineGameComplete;
    /// <summary>
    /// Delegate fired when a create request has completed
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session this callback is for
    /// </param>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnCreateOnlineGameComplete(BmSDK.FName SessionName, bool bWasSuccessful)
    {
        if (__name_OnCreateOnlineGameComplete.Index == 0) __name_OnCreateOnlineGameComplete = new("OnCreateOnlineGameComplete");
        var funcManaged = this.FindFunction(__name_OnCreateOnlineGameComplete, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CreateOnlineGame;
    /// <summary>
    /// Creates an online game based upon the settings object specified.
    /// <br/>NOTE: online game registration is an async process and does not complete
    /// until the OnCreateOnlineGameComplete delegate is called.
    /// </summary>
    /// <param name="HostingPlayerNum">
    /// the index of the player hosting the match
    /// </param>
    /// <param name="SessionName">
    /// the name to use for this session so that multiple sessions can exist at the same time
    /// </param>
    /// <param name="NewGameSettings">
    /// the settings to use for the new game session
    /// </param>
    /// <returns>
    /// true if successful creating the session, false otherwise
    /// </returns>
    public unsafe virtual bool CreateOnlineGame(byte HostingPlayerNum, BmSDK.FName SessionName, BmSDK.Engine.OnlineGameSettings NewGameSettings)
    {
        if (__fn_CreateOnlineGame?.IsValid != true) __fn_CreateOnlineGame = this.FindFunction("CreateOnlineGame", true);
        var funcManaged = __fn_CreateOnlineGame;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HostingPlayerNum, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewGameSettings, paramsPtr + 12);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_GetGameSearch;
    /// <summary>
    /// Returns the currently set game search object
    /// </summary>
    public unsafe virtual BmSDK.Engine.OnlineGameSearch GetGameSearch()
    {
        if (__fn_GetGameSearch?.IsValid != true) __fn_GetGameSearch = this.FindFunction("GetGameSearch", true);
        var funcManaged = __fn_GetGameSearch;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSearch>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetGameSettings;
    /// <summary>
    /// Returns the game settings object for the session with a matching name
    /// </summary>
    /// <param name="SessionName">
    /// the name of the session to return
    /// </param>
    /// <returns>
    /// the game settings for this session name
    /// </returns>
    public unsafe virtual BmSDK.Engine.OnlineGameSettings GetGameSettings(BmSDK.FName SessionName)
    {
        if (__fn_GetGameSettings?.IsValid != true) __fn_GetGameSettings = this.FindFunction("GetGameSettings", true);
        var funcManaged = __fn_GetGameSettings;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SessionName, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSettings>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_OnFindOnlineGamesComplete;
    /// <summary>
    /// Delegate fired when the search for an online game has completed
    /// </summary>
    /// <param name="bWasSuccessful">
    /// true if the async action completed without error, false if there was an error
    /// </param>
    public unsafe virtual void OnFindOnlineGamesComplete(bool bWasSuccessful)
    {
        if (__name_OnFindOnlineGamesComplete.Index == 0) __name_OnFindOnlineGamesComplete = new("OnFindOnlineGamesComplete");
        var funcManaged = this.FindFunction(__name_OnFindOnlineGamesComplete, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bWasSuccessful, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// The owning subsystem that this object is providing an implementation for
    /// </summary>
    public unsafe BmSDK.IpDrv.OnlineSubsystemCommonImpl OwningSubsystem
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.IpDrv.OnlineSubsystemCommonImpl>(Ptr + 44); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 44); }
    }

    /// <summary>
    /// The current game settings object in use
    /// </summary>
    public unsafe BmSDK.Engine.OnlineGameSettings GameSettings
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSettings>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    /// <summary>
    /// The current game search object in use
    /// </summary>
    public unsafe BmSDK.Engine.OnlineGameSearch GameSearch
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineGameSearch>(Ptr + 52); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 52); }
    }

    public unsafe BmSDK.Engine.OnlineSubsystem.EOnlineGameState CurrentGameState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem.EOnlineGameState>(Ptr + 56); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 56); }
    }

    /// <summary>
    /// The current state the lan beacon is in
    /// </summary>
    public unsafe BmSDK.Engine.OnlineSubsystem.ELanBeaconState LanBeaconState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem.ELanBeaconState>(Ptr + 57); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 57); }
    }

    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public InlineArray<byte> LanNonce => new(8, Ptr + 58, 1, this);

    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 58); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 58); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 59); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 59); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 61); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 61); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_4
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 62); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 62); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_5
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 63); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 63); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_6
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 64); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 64); }
    }
    /// <summary>
    /// Used by a client to uniquely identify itself during lan match discovery
    /// </summary>
    public unsafe byte LanNonce_7
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<byte>(Ptr + 65); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 65); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game creation notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> CreateOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 68); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 68); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game update notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> UpdateOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 80); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 80); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game destruction notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> DestroyOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 92); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 92); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game join notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> JoinOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 104); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game migration notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> MigrateOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 116); }
    }

    /// <summary>
    /// Array of delegates to multicast with for migrated game join notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> JoinMigratedOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 128); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 128); }
    }

    /// <summary>
    /// Array of delegates to multicast with for skill rating update notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> RecalculateSkillRatingCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 140); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 140); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game starting notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> StartOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 152); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game ending notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> EndOnlineGameCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game search notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> FindOnlineGamesCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 176); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 176); }
    }

    /// <summary>
    /// Array of delegates to multicast with for game search notification
    /// </summary>
    public unsafe BmSDK.TArray<System.IntPtr> CancelFindOnlineGamesCompleteDelegates
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<System.IntPtr>>(Ptr + 188); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 188); }
    }

    /// <summary>
    /// Port to listen on for LAN queries/responses
    /// </summary>
    public unsafe int LanAnnouncePort
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 200); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 200); }
    }

    /// <summary>
    /// Unique id to keep UE3 games from seeing each others' lan packets
    /// </summary>
    public unsafe int LanGameUniqueId
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 204); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 204); }
    }

    /// <summary>
    /// Mask containing which platforms can cross communicate
    /// </summary>
    public unsafe int LanPacketPlatformMask
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 208); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 208); }
    }

    /// <summary>
    /// The amount of time before the lan query is considered done
    /// </summary>
    public unsafe float LanQueryTimeLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 212); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 212); }
    }

    /// <summary>
    /// The amount of time to wait before timing out a lan query request
    /// </summary>
    public unsafe float LanQueryTimeout
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 216); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 216); }
    }

    /// <summary>
    /// LAN announcement socket used to send/receive discovery packets
    /// </summary>
    public unsafe System.IntPtr LanBeacon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 220); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 220); }
    }

    /// <summary>
    /// The session information used to connect to a host
    /// </summary>
    public unsafe System.IntPtr SessionInfo
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 224); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 224); }
    }

    public unsafe System.IntPtr __OnFindOnlineGamesComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }

    public unsafe System.IntPtr __OnCreateOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 240); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 240); }
    }

    public unsafe System.IntPtr __OnUpdateOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 252); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 252); }
    }

    public unsafe System.IntPtr __OnDestroyOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 264); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 264); }
    }

    public unsafe System.IntPtr __OnCancelFindOnlineGamesComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 276); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 276); }
    }

    public unsafe System.IntPtr __OnJoinOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 288); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 288); }
    }

    public unsafe System.IntPtr __OnRegisterPlayerComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 300); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 300); }
    }

    public unsafe System.IntPtr __OnUnregisterPlayerComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 312); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 312); }
    }

    public unsafe System.IntPtr __OnStartOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 324); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 324); }
    }

    public unsafe System.IntPtr __OnEndOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 336); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 336); }
    }

    public unsafe System.IntPtr __OnArbitrationRegistrationComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 348); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 348); }
    }

    public unsafe System.IntPtr __OnGameInviteAccepted__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 360); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 360); }
    }

    public unsafe System.IntPtr __OnRecalculateSkillRatingComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 372); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 372); }
    }

    public unsafe System.IntPtr __OnMigrateOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 384); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 384); }
    }

    public unsafe System.IntPtr __OnJoinMigratedOnlineGameComplete__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 396); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 396); }
    }

    public unsafe System.IntPtr __OnQosStatusChanged__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 408); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 408); }
    }
}
