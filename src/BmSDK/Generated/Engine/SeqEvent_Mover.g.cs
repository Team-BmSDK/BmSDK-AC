namespace BmSDK.Engine;

/// <summary>
/// event that encapsulates basic mover functionality such as activating when a player gets on/off, automatically reversing direction after a delay, and handling hitting other actors in transit
/// <br/>the Originator of this event should be the mover (InterpActor or subclass), which notifies us when things we might care about happen
/// </summary>
public partial class SeqEvent_Mover : BmSDK.Engine.SequenceEvent, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "Engine.SeqEvent_Mover", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as SeqEvent_Mover.
    /// </summary>
    public static SeqEvent_Mover DefaultObject => (SeqEvent_Mover)StaticClass().DefaultObject;

    internal SeqEvent_Mover() { }

    /// <summary>
    /// Constructs a new SeqEvent_Mover
    /// </summary>
    public SeqEvent_Mover(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, SeqEvent_Mover Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected SeqEvent_Mover(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<SeqEvent_Mover>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_NotifyFinishedOpen;
    /// <summary>
    /// notification that the mover has completed all opening actions and is now ready to close
    /// </summary>
    public unsafe virtual void NotifyFinishedOpen()
    {
        if (__fn_NotifyFinishedOpen?.IsValid != true) __fn_NotifyFinishedOpen = this.FindFunction("NotifyFinishedOpen", true);
        var funcManaged = __fn_NotifyFinishedOpen;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyDetached;
    /// <summary>
    /// notification that an Actor has been detached from the mover
    /// </summary>
    public unsafe virtual void NotifyDetached(BmSDK.Engine.Actor Other)
    {
        if (__fn_NotifyDetached?.IsValid != true) __fn_NotifyDetached = this.FindFunction("NotifyDetached", true);
        var funcManaged = __fn_NotifyDetached;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyAttached;
    /// <summary>
    /// notification that an Actor has attached itself to the mover
    /// </summary>
    public unsafe virtual void NotifyAttached(BmSDK.Engine.Actor Other)
    {
        if (__fn_NotifyAttached?.IsValid != true) __fn_NotifyAttached = this.FindFunction("NotifyAttached", true);
        var funcManaged = __fn_NotifyAttached;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NotifyEncroachingOn;
    /// <summary>
    /// notification that our linked Mover has encroached on the given Actor
    /// </summary>
    public unsafe virtual void NotifyEncroachingOn(BmSDK.Engine.Actor Hit)
    {
        if (__fn_NotifyEncroachingOn?.IsValid != true) __fn_NotifyEncroachingOn = this.FindFunction("NotifyEncroachingOn", true);
        var funcManaged = __fn_NotifyEncroachingOn;
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Hit, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_RegisterEvent;
    public unsafe override void RegisterEvent()
    {
        if (__name_RegisterEvent.Index == 0) __name_RegisterEvent = new("RegisterEvent");
        var funcManaged = this.FindFunction(__name_RegisterEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// how long the mover should stay open before automatically closing (reverse playback)
    /// <br/>values &lt;= 0.0 turn off this auto behavior and allow manual control (via the "Completed" and "Reversed" output links for the attached matinee action)
    /// </summary>
    public unsafe float StayOpenTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 228); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 228); }
    }
}
