namespace BmSDK.Engine;

public partial class Interaction : BmSDK.Engine.UIRoot, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.Interaction", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as Interaction.
    /// </summary>
    public static Interaction DefaultObject => (Interaction)StaticClass().DefaultObject;

    internal Interaction() { }

    /// <summary>
    /// Constructs a new Interaction
    /// </summary>
    public Interaction(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, Interaction Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected Interaction(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Interaction>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<Interaction>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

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
    public unsafe virtual void NotifyPlayerRemoved(int PlayerIndex, BmSDK.Engine.LocalPlayer RemovedPlayer)
    {
        if (__name_NotifyPlayerRemoved.Index == 0) __name_NotifyPlayerRemoved = new("NotifyPlayerRemoved");
        var funcManaged = this.FindFunction(__name_NotifyPlayerRemoved, false);
        byte* paramsPtr = stackalloc byte[8];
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
    public unsafe virtual void NotifyPlayerAdded(int PlayerIndex, BmSDK.Engine.LocalPlayer AddedPlayer)
    {
        if (__name_NotifyPlayerAdded.Index == 0) __name_NotifyPlayerAdded = new("NotifyPlayerAdded");
        var funcManaged = this.FindFunction(__name_NotifyPlayerAdded, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerIndex, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AddedPlayer, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyGameSessionEnded;
    /// <summary>
    /// Called when the current map is being unloaded. Cleans up any references which would prevent garbage collection.
    /// </summary>
    public unsafe virtual void NotifyGameSessionEnded()
    {
        if (__name_NotifyGameSessionEnded.Index == 0) __name_NotifyGameSessionEnded = new("NotifyGameSessionEnded");
        var funcManaged = this.FindFunction(__name_NotifyGameSessionEnded, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Initialized;
    /// <summary>
    /// default handler for OnInitialize delegate. Here so that child classes can override the default behavior easily
    /// </summary>
    public unsafe virtual void Initialized()
    {
        if (__name_Initialized.Index == 0) __name_Initialized = new("Initialized");
        var funcManaged = this.FindFunction(__name_Initialized, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnInitialize;
    /// <summary>
    /// Called from native Init() after native initialization has been performed.
    /// </summary>
    public unsafe virtual void OnInitialize()
    {
        if (__name_OnInitialize.Index == 0) __name_OnInitialize = new("OnInitialize");
        var funcManaged = this.FindFunction(__name_OnInitialize, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Init;
    /// <summary>
    /// Called when the interaction is added to the GlobalInteractions array.
    /// </summary>
    public unsafe virtual void Init()
    {
        if (__fn_Init?.IsValid != true) __fn_Init = this.FindFunction("Init", true);
        var funcManaged = __fn_Init;
        byte* paramsPtr = stackalloc byte[0];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return;
    }

    private static BmSDK.FName __name_PostRender;
    /// <summary>
    /// Called once a frame to allow the interaction to draw to the canvas
    /// </summary>
    /// <param name="Canvas">
    /// Canvas object to draw to
    /// </param>
    public unsafe virtual void PostRender(BmSDK.Engine.Canvas Canvas)
    {
        if (__name_PostRender.Index == 0) __name_PostRender = new("PostRender");
        var funcManaged = this.FindFunction(__name_PostRender, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Canvas, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    /// <summary>
    /// Called once a frame to update the interaction's state.
    /// </summary>
    /// <param name="DeltaTime">
    /// The time since the last frame.
    /// </param>
    public unsafe virtual void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnReceivedNativeInputChar;
    /// <summary>
    /// Provides script-only child classes the opportunity to handle character input (typing) events received from the viewport.
    /// This delegate is ONLY called when input is being routed natively from the GameViewportClient
    /// (i.e. NOT when unrealscript calls the InputKey native unrealscript function on this Interaction).
    /// </summary>
    /// <param name="ControllerId">
    /// the controller that generated this character input event
    /// </param>
    /// <param name="Unicode">
    /// the character that was typed
    /// </param>
    /// <returns>
    /// return TRUE to indicate that the input event was handled. if the return value is TRUE, the input event will not
    /// be processed by this Interaction's native code.
    /// </returns>
    public unsafe virtual bool OnReceivedNativeInputChar(int ControllerId, BmSDK.FString Unicode)
    {
        if (__name_OnReceivedNativeInputChar.Index == 0) __name_OnReceivedNativeInputChar = new("OnReceivedNativeInputChar");
        var funcManaged = this.FindFunction(__name_OnReceivedNativeInputChar, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Unicode, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 16);
    }

    private static BmSDK.FName __name_OnReceivedNativeInputAxis;
    /// <summary>
    /// Provides script-only child classes the opportunity to handle input axis events received from the viewport.
    /// This delegate is ONLY called when input is being routed natively from the GameViewportClient
    /// (i.e. NOT when unrealscript calls the InputKey native unrealscript function on this Interaction).
    /// </summary>
    /// <param name="ControllerId">
    /// the controller that generated this input axis event
    /// </param>
    /// <param name="Key">
    /// the name of the axis that moved (KEY_MouseX, KEY_XboxTypeS_LeftX, etc.)
    /// </param>
    /// <param name="Delta">
    /// the movement delta for the axis
    /// </param>
    /// <param name="DeltaTime">
    /// the time (in seconds) since the last axis update.
    /// </param>
    /// <param name="bGamepad">
    /// input came from gamepad (ie xbox controller)
    /// </param>
    /// <returns>
    /// return TRUE to indicate that the input event was handled. if the return value is TRUE, the input event will not
    /// be processed by this Interaction's native code.
    /// </returns>
    public unsafe virtual bool OnReceivedNativeInputAxis(int ControllerId, BmSDK.FName Key, float Delta, float DeltaTime, bool bGamepad = default)
    {
        if (__name_OnReceivedNativeInputAxis.Index == 0) __name_OnReceivedNativeInputAxis = new("OnReceivedNativeInputAxis");
        var funcManaged = this.FindFunction(__name_OnReceivedNativeInputAxis, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Key, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Delta, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bGamepad, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }

    public unsafe System.IntPtr __OnReceivedNativeInputKey__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 48); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 48); }
    }

    public unsafe System.IntPtr __OnReceivedNativeInputAxis__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 60); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 60); }
    }

    public unsafe System.IntPtr __OnReceivedNativeInputChar__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 72); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 72); }
    }

    public unsafe System.IntPtr __OnInitialize__Delegate
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<System.IntPtr>(Ptr + 84); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 84); }
    }

    private static BmSDK.FName __name_OnReceivedNativeInputKey;
    /// <summary>
    /// Provides script-only child classes the opportunity to handle input key events received from the viewport.
    /// This delegate is ONLY called when input is being routed natively from the GameViewportClient
    /// (i.e. NOT when unrealscript calls the InputKey native unrealscript function on this Interaction).
    /// </summary>
    /// <param name="ControllerId">
    /// the controller that generated this input key event
    /// </param>
    /// <param name="Key">
    /// the name of the key which an event occured for (KEY_Up, KEY_Down, etc.)
    /// </param>
    /// <param name="EventType">
    /// the type of event which occured (pressed, released, etc.)
    /// </param>
    /// <param name="AmountDepressed">
    /// for analog keys, the depression percent.
    /// </param>
    /// <param name="bGamepad">
    /// input came from gamepad (ie xbox controller)
    /// </param>
    /// <returns>
    /// return TRUE to indicate that the input event was handled. if the return value is TRUE, the input event will not
    /// be processed by this Interaction's native code.
    /// </returns>
    public unsafe virtual bool OnReceivedNativeInputKey(int ControllerId, BmSDK.FName Key, BmSDK.GameObject.EInputEvent EventType, float AmountDepressed = default, bool bGamepad = default)
    {
        if (__name_OnReceivedNativeInputKey.Index == 0) __name_OnReceivedNativeInputKey = new("OnReceivedNativeInputKey");
        var funcManaged = this.FindFunction(__name_OnReceivedNativeInputKey, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ControllerId, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Key, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EventType, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AmountDepressed, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bGamepad, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 24);
    }
}
