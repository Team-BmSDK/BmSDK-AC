namespace BmSDK.BmScript;

public partial class RFreezeDynamicSMIceFormation : BmSDK.Engine.DynamicSMActor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RFreezeDynamicSMIceFormation", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RFreezeDynamicSMIceFormation.
    /// </summary>
    public static RFreezeDynamicSMIceFormation DefaultObject => (RFreezeDynamicSMIceFormation)StaticClass().DefaultObject;

    internal RFreezeDynamicSMIceFormation() { }

    /// <summary>
    /// Constructs a new RFreezeDynamicSMIceFormation
    /// </summary>
    public RFreezeDynamicSMIceFormation(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RFreezeDynamicSMIceFormation(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RFreezeDynamicSMIceFormation>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_Tick;
    public unsafe override void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Rehide;
    public unsafe virtual void Rehide()
    {
        if (__fn_Rehide?.IsValid != true) __fn_Rehide = this.FindFunction("Rehide", true);
        var funcManaged = __fn_Rehide;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TickRailFreezeEffect;
    public unsafe virtual void TickRailFreezeEffect(float DeltaTime)
    {
        if (__fn_TickRailFreezeEffect?.IsValid != true) __fn_TickRailFreezeEffect = this.FindFunction("TickRailFreezeEffect", true);
        var funcManaged = __fn_TickRailFreezeEffect;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakeResponsibleForRailFreezeEffect;
    public unsafe virtual void MakeResponsibleForRailFreezeEffect(BmSDK.BmScript.RFreezeEnvironmentTarget _ParentForCallback)
    {
        if (__fn_MakeResponsibleForRailFreezeEffect?.IsValid != true) __fn_MakeResponsibleForRailFreezeEffect = this.FindFunction("MakeResponsibleForRailFreezeEffect", true);
        var funcManaged = __fn_MakeResponsibleForRailFreezeEffect;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ParentForCallback, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerGrateEjection;
    public unsafe virtual void TriggerGrateEjection()
    {
        if (__fn_TriggerGrateEjection?.IsValid != true) __fn_TriggerGrateEjection = this.FindFunction("TriggerGrateEjection", true);
        var funcManaged = __fn_TriggerGrateEjection;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MakeResponsibleForTriggeringGrateEjection;
    public unsafe virtual void MakeResponsibleForTriggeringGrateEjection(BmSDK.BmScript.RFreezeEnvironmentTarget _ParentForCallback, float ejection_delay)
    {
        if (__fn_MakeResponsibleForTriggeringGrateEjection?.IsValid != true) __fn_MakeResponsibleForTriggeringGrateEjection = this.FindFunction("MakeResponsibleForTriggeringGrateEjection", true);
        var funcManaged = __fn_MakeResponsibleForTriggeringGrateEjection;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(_ParentForCallback, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ejection_delay, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FreezeWithDelay;
    public unsafe virtual void FreezeWithDelay(float the_delay)
    {
        if (__fn_FreezeWithDelay?.IsValid != true) __fn_FreezeWithDelay = this.FindFunction("FreezeWithDelay", true);
        var funcManaged = __fn_FreezeWithDelay;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(the_delay, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PostDelayFreeze;
    public unsafe virtual void PostDelayFreeze()
    {
        if (__fn_PostDelayFreeze?.IsValid != true) __fn_PostDelayFreeze = this.FindFunction("PostDelayFreeze", true);
        var funcManaged = __fn_PostDelayFreeze;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FreezeNow;
    public unsafe virtual void FreezeNow()
    {
        if (__fn_FreezeNow?.IsValid != true) __fn_FreezeNow = this.FindFunction("FreezeNow", true);
        var funcManaged = __fn_FreezeNow;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetUnhidden;
    public unsafe virtual void SetUnhidden()
    {
        if (__fn_SetUnhidden?.IsValid != true) __fn_SetUnhidden = this.FindFunction("SetUnhidden", true);
        var funcManaged = __fn_SetUnhidden;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckDisableTick;
    public unsafe virtual void CheckDisableTick()
    {
        if (__fn_CheckDisableTick?.IsValid != true) __fn_CheckDisableTick = this.FindFunction("CheckDisableTick", true);
        var funcManaged = __fn_CheckDisableTick;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PreBeginPlay;
    public unsafe override void PreBeginPlay()
    {
        if (__name_PreBeginPlay.Index == 0) __name_PreBeginPlay = new("PreBeginPlay");
        var funcManaged = this.FindFunction(__name_PreBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    public unsafe bool bStartHidden
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 484); }
    }

    public unsafe bool bSolidOnceVisible
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 484); }
    }

    public unsafe bool bHandlingRailFreezeEffect
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 484); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 484); }
    }

    public unsafe BmSDK.BmScript.RFreezeEnvironmentTarget ParentForCallback
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RFreezeEnvironmentTarget>(Ptr + 488); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 488); }
    }

    public unsafe int NumTimersKeepingTickActive
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }
}
