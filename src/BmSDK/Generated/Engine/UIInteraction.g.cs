namespace BmSDK.Engine;

/// <summary>
/// Controls the UI system.
/// </summary>
public partial class UIInteraction : BmSDK.Engine.Interaction, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.UIInteraction", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as UIInteraction.
    /// </summary>
    public static UIInteraction DefaultObject => (UIInteraction)StaticClass().DefaultObject;

    internal UIInteraction() { }

    /// <summary>
    /// Constructs a new UIInteraction
    /// </summary>
    public UIInteraction(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, UIInteraction Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected UIInteraction(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIInteraction>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<UIInteraction>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_NotifyGameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    public unsafe override void NotifyGameSessionEnded()
    {
        if (__name_NotifyGameSessionEnded.Index == 0) __name_NotifyGameSessionEnded = new("NotifyGameSessionEnded");
        var funcManaged = this.FindFunction(__name_NotifyGameSessionEnded, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsGamepadConnected;
    /// <summary>
    /// Check whether a gamepad is connected and turned on.
    /// </summary>
    /// <param name="ControllerId">
    /// the id of the gamepad to check
    /// </param>
    /// <returns>
    /// TRUE if the gamepad with the specified id is connected.
    /// </returns>
    public unsafe static bool IsGamepadConnected(int ControllerId)
    {
        if (__fn_IsGamepadConnected?.IsValid != true) __fn_IsGamepadConnected = StaticClass().DefaultObject.FindFunction("IsGamepadConnected", true);
        var funcManaged = __fn_IsGamepadConnected;
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_IsLoggedIn;
    /// <returns>
    /// Returns whether or not the specified player is logged in at all.
    /// </returns>
    public unsafe static bool IsLoggedIn(int ControllerId, bool bRequireOnlineLogin = default)
    {
        if (__fn_IsLoggedIn?.IsValid != true) __fn_IsLoggedIn = StaticClass().DefaultObject.FindFunction("IsLoggedIn", true);
        var funcManaged = __fn_IsLoggedIn;
        byte* paramsPtr = stackalloc byte[17];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bRequireOnlineLogin, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_GetLoginStatus;
    /// <returns>
    /// Returns the current login status for the specified controller id.
    /// </returns>
    public unsafe static BmSDK.Engine.OnlineSubsystem.ELoginStatus GetLoginStatus(int ControllerId)
    {
        if (__fn_GetLoginStatus?.IsValid != true) __fn_GetLoginStatus = StaticClass().DefaultObject.FindFunction("GetLoginStatus", true);
        var funcManaged = __fn_GetLoginStatus;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.OnlineSubsystem.ELoginStatus>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_NotifyPlayerRemoved;
    /// <summary>
    /// Called when a player has been removed from the list of active players (i.e. split-screen players)
    /// </summary>
    /// <param name="PlayerIndex">
    /// the index [into the GamePlayers array] where the player was located
    /// </param>
    /// <param name="RemovedPlayer">
    /// the player that was removed
    /// </param>
    public unsafe override void NotifyPlayerRemoved(int PlayerIndex, BmSDK.Engine.LocalPlayer RemovedPlayer)
    {
        if (__name_NotifyPlayerRemoved.Index == 0) __name_NotifyPlayerRemoved = new("NotifyPlayerRemoved");
        var funcManaged = this.FindFunction(__name_NotifyPlayerRemoved, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemovedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyPlayerAdded;
    /// <summary>
    /// Called when a new player has been added to the list of active players (i.e. split-screen join)
    /// </summary>
    /// <param name="PlayerIndex">
    /// the index [into the GamePlayers array] where the player was inserted
    /// </param>
    /// <param name="AddedPlayer">
    /// the player that was added
    /// </param>
    public unsafe override void NotifyPlayerAdded(int PlayerIndex, BmSDK.Engine.LocalPlayer AddedPlayer)
    {
        if (__name_NotifyPlayerAdded.Index == 0) __name_NotifyPlayerAdded = new("NotifyPlayerAdded");
        var funcManaged = this.FindFunction(__name_NotifyPlayerAdded, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AddedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetDataStoreClient;
    /// <summary>
    /// Returns a reference to the global data store client, if it exists.
    /// </summary>
    /// <returns>
    /// the global data store client for the game.
    /// </returns>
    public unsafe static BmSDK.Engine.DataStoreClient GetDataStoreClient()
    {
        if (__fn_GetDataStoreClient?.IsValid != true) __fn_GetDataStoreClient = StaticClass().DefaultObject.FindFunction("GetDataStoreClient", true);
        var funcManaged = __fn_GetDataStoreClient;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.DataStoreClient>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetPlayerIndex;
    /// <summary>
    /// Retrieves the index (into the Engine.GamePlayers array) for the player which has the ControllerId specified
    /// </summary>
    /// <param name="ControllerId">
    /// the gamepad index of the player to search for
    /// </param>
    /// <returns>
    /// the index [into the Engine.GamePlayers array] for the player that has the ControllerId specified, or INDEX_NONE if no players have that ControllerId
    /// </returns>
    public unsafe static int GetPlayerIndex(int ControllerId)
    {
        if (__fn_GetPlayerIndex?.IsValid != true) __fn_GetPlayerIndex = StaticClass().DefaultObject.FindFunction("GetPlayerIndex", true);
        var funcManaged = __fn_GetPlayerIndex;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_GetPlayerCount;
    /// <summary>
    /// Returns the number of players currently active.
    /// </summary>
    public unsafe static int GetPlayerCount()
    {
        if (__fn_GetPlayerCount?.IsValid != true) __fn_GetPlayerCount = StaticClass().DefaultObject.FindFunction("GetPlayerCount", true);
        var funcManaged = __fn_GetPlayerCount;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(StaticClass().DefaultObject.Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    /// <summary>
    /// Contains parameters for emulating button presses using axis input.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 20)]
    public partial record struct FUIAxisEmulationData
    {
        /// <summary>
        /// The name of the axis input key that is currently being held. Used to determine which type of input event to simulate (i.e. IE_Pressed, IE_Released, IE_Repeat)
        /// </summary>
        public unsafe BmSDK.FName CurrentRepeatKey
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// The time (in seconds since the process started) when the next simulated input event will be generated.
        /// </summary>
        public unsafe double NextRepeatTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<double>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        /// <summary>
        /// Determines whether to emulate button presses.
        /// </summary>
        public unsafe bool bEnabled
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16) & 1) != 0; }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 16); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 16); }; }
        }

        public readonly bool Equals(FUIAxisEmulationData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    /// <summary>
    /// Tracks information relevant to simulating IE_Repeat input events.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public partial record struct FUIKeyRepeatData
    {
        /// <summary>
        /// The name of the axis input key that is currently being held. Used to determine which type of input event to simulate (i.e. IE_Pressed, IE_Released, IE_Repeat)
        /// </summary>
        public unsafe BmSDK.FName CurrentRepeatKey
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }

        /// <summary>
        /// The time (in seconds since the process started) when the next simulated input event will be generated.
        /// </summary>
        public unsafe double NextRepeatTime
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<double>(Ptr + 8); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 8); }; }
        }

        public readonly bool Equals(FUIKeyRepeatData other) => BmSDK.Framework.MarshalUtil.StructEquals(in this, in other);

        public override readonly int GetHashCode() => BmSDK.Framework.MarshalUtil.GetStructHashCode(in this);
    }

    public unsafe System.IntPtr VfTable_FExec
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 96); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 96); }
    }

    public unsafe System.IntPtr VfTable_FGlobalDataStoreClientManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 100); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 100); }
    }

    public unsafe System.IntPtr VfTable_FCallbackEventDevice
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 104); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 104); }
    }

    /// <summary>
    /// The UI Manager - Acts as the interface between the UIInteraction and the active scenes
    /// </summary>
    public unsafe BmSDK.Engine.UIManager UIManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.UIManager>(Ptr + 108); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 108); }
    }

    /// <summary>
    /// The class of UIManager to instantiate
    /// </summary>
    public unsafe BmSDK.Class UIManagerClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 112); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 112); }
    }

    /// <summary>
    /// the class to use for the scene client
    /// </summary>
    public unsafe BmSDK.Class SceneClientClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 116); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 116); }
    }

    /// <summary>
    /// Acts as the interface between the UIInteraction and the active scenes.
    /// </summary>
    public unsafe BmSDK.Engine.GameUISceneClient SceneClient
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.GameUISceneClient>(Ptr + 120); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 120); }
    }

    /// <summary>
    /// list of keys that can trigger double-click events
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> SupportedDoubleClickKeys
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 124); }
    }

    /// <summary>
    /// Manages all persistent global data stores. Created when UIInteraction is initialized using the value of GEngine.DataStoreClientClass.
    /// </summary>
    public unsafe BmSDK.Engine.DataStoreClient DataStoreManager
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.DataStoreClient>(Ptr + 136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 136); }
    }

    /// <summary>
    /// Indicates whether there are any active scenes capable of processing input. Set in UpdateInputProcessingStatus, based on whether there are any active scenes which are capable of processing input.
    /// </summary>
    public unsafe bool bProcessInput
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 140) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 140); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 140); }
    }

    /// <summary>
    /// The amount of movement required before the UI will process a joystick's axis input.
    /// </summary>
    public unsafe float UIJoystickDeadZone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 144); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 144); }
    }

    /// <summary>
    /// Mouse &amp; joystick axis input will be multiplied by this amount in the UI system. Higher values make the cursor move faster.
    /// </summary>
    public unsafe float UIAxisMultiplier
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 148); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 148); }
    }

    /// <summary>
    /// The amount of time (in seconds) to wait between generating simulated button presses from axis input.
    /// </summary>
    public unsafe float AxisRepeatDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 152); }
    }

    /// <summary>
    /// The amount of time (in seconds) to wait between generating repeat events for mouse buttons (which are not handled by windows).
    /// </summary>
    public unsafe float MouseButtonRepeatDelay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 156); }
    }

    /// <summary>
    /// The maximum amount of time (in seconds) that can pass between a key press and key release in order to trigger a double-click event
    /// </summary>
    public unsafe float DoubleClickTriggerSeconds
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 160); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 160); }
    }

    /// <summary>
    /// The maximum number of pixels to allow between the current mouse position and the last click's mouse position for a double-click event to be triggered
    /// </summary>
    public unsafe int DoubleClickPixelTolerance
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 164); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 164); }
    }

    /// <summary>
    /// Tracks the mouse button that is currently being held down for simulating repeat input events.
    /// </summary>
    public unsafe ref BmSDK.Engine.UIInteraction.FUIKeyRepeatData MouseButtonRepeatInfo
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.UIInteraction.FUIKeyRepeatData>(Ptr + 168);

    /// <summary>
    /// Default button press emulation definitions for gamepad and joystick axis input keys.
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.UIRoot.FUIAxisEmulationDefinition> ConfiguredAxisEmulationDefinitions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.UIRoot.FUIAxisEmulationDefinition>>(Ptr + 184); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 184); }
    }

    /// <summary>
    /// Runtime mapping of the axis button-press emulation configurations. Built in UIInteraction::InitializeAxisInputEmulations() based on the values retrieved from ConfiguredAxisEmulationDefinitions.
    /// </summary>
    public unsafe BmSDK.TMap<object, object> /* TODO */ AxisEmulationDefinitions
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TMap<object, object> /* TODO */>(Ptr + 196); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 196); }
    }

    /// <summary>
    /// Tracks the axis key-press emulation data for all players in the game.
    /// </summary>
    public InlineArray<BmSDK.Engine.UIInteraction.FUIAxisEmulationData> AxisInputEmulation => new(4, Ptr + 256, 20, this);

    /// <summary>
    /// Tracks the axis key-press emulation data for all players in the game.
    /// </summary>
    public unsafe ref BmSDK.Engine.UIInteraction.FUIAxisEmulationData AxisInputEmulation_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.UIInteraction.FUIAxisEmulationData>(Ptr + 256);
    /// <summary>
    /// Tracks the axis key-press emulation data for all players in the game.
    /// </summary>
    public unsafe ref BmSDK.Engine.UIInteraction.FUIAxisEmulationData AxisInputEmulation_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.UIInteraction.FUIAxisEmulationData>(Ptr + 276);
    /// <summary>
    /// Tracks the axis key-press emulation data for all players in the game.
    /// </summary>
    public unsafe ref BmSDK.Engine.UIInteraction.FUIAxisEmulationData AxisInputEmulation_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.UIInteraction.FUIAxisEmulationData>(Ptr + 296);
    /// <summary>
    /// Tracks the axis key-press emulation data for all players in the game.
    /// </summary>
    public unsafe ref BmSDK.Engine.UIInteraction.FUIAxisEmulationData AxisInputEmulation_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.Engine.UIInteraction.FUIAxisEmulationData>(Ptr + 316);
}
