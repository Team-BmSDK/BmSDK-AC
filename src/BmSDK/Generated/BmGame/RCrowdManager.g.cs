#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RCrowdManager<br/>
/// (size = 468)
/// (flags = 142606482)
/// </summary>
public partial class RCrowdManager : BmSDK.Engine.Actor, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RCrowdManager", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RCrowdManager.
    /// </summary>
    public static RCrowdManager DefaultObject => (RCrowdManager)StaticClass().DefaultObject;

    internal RCrowdManager() { }

    /// <summary>
    /// Constructs a new RCrowdManager
    /// </summary>
    public RCrowdManager(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RCrowdManager(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCrowdManager>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_AdvanceAgentGroup;
    /// <summary>
    /// Function: AdvanceAgentGroup
    /// </summary>
    public unsafe virtual void AdvanceAgentGroup()
    {
        if (__fn_AdvanceAgentGroup?.IsValid != true) __fn_AdvanceAgentGroup = this.FindFunction("AdvanceAgentGroup", true);
        var funcManaged = __fn_AdvanceAgentGroup;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNextAgentGroup;
    /// <summary>
    /// Function: GetNextAgentGroup
    /// </summary>
    public unsafe virtual int GetNextAgentGroup()
    {
        if (__fn_GetNextAgentGroup?.IsValid != true) __fn_GetNextAgentGroup = this.FindFunction("GetNextAgentGroup", true);
        var funcManaged = __fn_GetNextAgentGroup;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_DestroyXPBats;
    /// <summary>
    /// Function: DestroyXPBats
    /// </summary>
    public unsafe virtual void DestroyXPBats()
    {
        if (__fn_DestroyXPBats?.IsValid != true) __fn_DestroyXPBats = this.FindFunction("DestroyXPBats", true);
        var funcManaged = __fn_DestroyXPBats;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ActivateAttractors;
    /// <summary>
    /// Function: ActivateAttractors
    /// </summary>
    public unsafe virtual void ActivateAttractors()
    {
        if (__fn_ActivateAttractors?.IsValid != true) __fn_ActivateAttractors = this.FindFunction("ActivateAttractors", true);
        var funcManaged = __fn_ActivateAttractors;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DeactivateAttractors;
    /// <summary>
    /// Function: DeactivateAttractors
    /// </summary>
    public unsafe virtual void DeactivateAttractors()
    {
        if (__fn_DeactivateAttractors?.IsValid != true) __fn_DeactivateAttractors = this.FindFunction("DeactivateAttractors", true);
        var funcManaged = __fn_DeactivateAttractors;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveAttractor;
    /// <summary>
    /// Function: RemoveAttractor
    /// </summary>
    public unsafe virtual void RemoveAttractor(BmSDK.BmGame.RCrowdAttractor RemoveCA)
    {
        if (__fn_RemoveAttractor?.IsValid != true) __fn_RemoveAttractor = this.FindFunction("RemoveAttractor", true);
        var funcManaged = __fn_RemoveAttractor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(RemoveCA, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterAttractor;
    /// <summary>
    /// Function: RegisterAttractor
    /// </summary>
    public unsafe virtual void RegisterAttractor(BmSDK.BmGame.RCrowdAttractor NewCA)
    {
        if (__fn_RegisterAttractor?.IsValid != true) __fn_RegisterAttractor = this.FindFunction("RegisterAttractor", true);
        var funcManaged = __fn_RegisterAttractor;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewCA, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveAgent;
    /// <summary>
    /// Function: RemoveAgent
    /// </summary>
    public unsafe virtual void RemoveAgent(BmSDK.BmGame.RCrowdAgent OldAgent)
    {
        if (__fn_RemoveAgent?.IsValid != true) __fn_RemoveAgent = this.FindFunction("RemoveAgent", true);
        var funcManaged = __fn_RemoveAgent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OldAgent, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterAgent;
    /// <summary>
    /// Function: RegisterAgent
    /// </summary>
    public unsafe virtual void RegisterAgent(BmSDK.BmGame.RCrowdAgent NewAgent)
    {
        if (__fn_RegisterAgent?.IsValid != true) __fn_RegisterAgent = this.FindFunction("RegisterAgent", true);
        var funcManaged = __fn_RegisterAgent;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewAgent, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNewFlockID;
    /// <summary>
    /// Function: GetNewFlockID
    /// </summary>
    public unsafe virtual int GetNewFlockID()
    {
        if (__fn_GetNewFlockID?.IsValid != true) __fn_GetNewFlockID = this.FindFunction("GetNewFlockID", true);
        var funcManaged = __fn_GetNewFlockID;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetNumAgentsInFlock;
    /// <summary>
    /// Function: GetNumAgentsInFlock
    /// </summary>
    public unsafe virtual int GetNumAgentsInFlock(int FlockID)
    {
        if (__fn_GetNumAgentsInFlock?.IsValid != true) __fn_GetNumAgentsInFlock = this.FindFunction("GetNumAgentsInFlock", true);
        var funcManaged = __fn_GetNumAgentsInFlock;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FlockID, paramsPtr + 0);
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
    }

    /// <summary>
    /// ArrayProperty: Agents
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RCrowdAgent> Agents
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RCrowdAgent>>(Ptr + 428); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 428); }
    }

    /// <summary>
    /// ArrayProperty: Attractors
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RCrowdAttractor> Attractors
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RCrowdAttractor>>(Ptr + 440); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 440); }
    }

    /// <summary>
    /// BoolProperty: bAttractorsActivated
    /// </summary>
    public unsafe bool bAttractorsActivated
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 452) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 452); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 452); }
    }

    /// <summary>
    /// IntProperty: CurrAgentGroup
    /// </summary>
    public unsafe int CurrAgentGroup
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }

    /// <summary>
    /// IntProperty: TickingGroup
    /// </summary>
    public unsafe int TickingGroup
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 460); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 460); }
    }

    /// <summary>
    /// IntProperty: CurrFlockID
    /// </summary>
    public unsafe int CurrFlockID
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 464); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 464); }
    }
}
