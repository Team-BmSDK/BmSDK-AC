#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RAEC_Attack_Base<br/>
/// (size = 468)
/// (flags = 8388626)
/// </summary>
public partial class RAEC_Attack_Base : BmSDK.BmGame.RAlertEventCoordinatorBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RAEC_Attack_Base", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RAEC_Attack_Base.
    /// </summary>
    public static RAEC_Attack_Base DefaultObject => (RAEC_Attack_Base)StaticClass().DefaultObject;

    internal RAEC_Attack_Base() { }

    /// <summary>
    /// Constructs a new RAEC_Attack_Base
    /// </summary>
    public RAEC_Attack_Base(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RAEC_Attack_Base(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RAEC_Attack_Base>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CreateSmokeAEC;
    /// <summary>
    /// Function: CreateSmokeAEC
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RAEC_Attack_Smoke CreateSmokeAEC(BmSDK.BmGame.RSmokeScreen NewSmokeScreen)
    {
        if (__name_CreateSmokeAEC.Index == 0) __name_CreateSmokeAEC = new("CreateSmokeAEC");
        var funcManaged = this.FindFunction(__name_CreateSmokeAEC, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewSmokeScreen, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAEC_Attack_Smoke>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_PlayerDead;
    /// <summary>
    /// Function: PlayerDead
    /// </summary>
    public unsafe virtual void PlayerDead()
    {
        if (__name_PlayerDead.Index == 0) __name_PlayerDead = new("PlayerDead");
        var funcManaged = this.FindFunction(__name_PlayerDead, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpecialMoveEndNotify;
    /// <summary>
    /// Function: SpecialMoveEndNotify
    /// </summary>
    public unsafe virtual void SpecialMoveEndNotify(System.Numerics.Vector3 NotifyLoc)
    {
        if (__name_SpecialMoveEndNotify.Index == 0) __name_SpecialMoveEndNotify = new("SpecialMoveEndNotify");
        var funcManaged = this.FindFunction(__name_SpecialMoveEndNotify, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NotifyLoc, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BatmanVantageEscape;
    /// <summary>
    /// Function: BatmanVantageEscape
    /// </summary>
    public unsafe virtual void BatmanVantageEscape()
    {
        if (__name_BatmanVantageEscape.Index == 0) __name_BatmanVantageEscape = new("BatmanVantageEscape");
        var funcManaged = this.FindFunction(__name_BatmanVantageEscape, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ThugEscapedTakedown;
    /// <summary>
    /// Function: ThugEscapedTakedown
    /// </summary>
    public unsafe virtual void ThugEscapedTakedown(BmSDK.BmGame.RBMAIController NewMember)
    {
        if (__name_ThugEscapedTakedown.Index == 0) __name_ThugEscapedTakedown = new("ThugEscapedTakedown");
        var funcManaged = this.FindFunction(__name_ThugEscapedTakedown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMember, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HandleGadgetImpactNoise;
    /// <summary>
    /// Function: HandleGadgetImpactNoise
    /// </summary>
    public unsafe virtual bool HandleGadgetImpactNoise(System.Numerics.Vector3 HitLoc, System.Numerics.Vector3 ThrownFromPos, float ReactRange)
    {
        if (__name_HandleGadgetImpactNoise.Index == 0) __name_HandleGadgetImpactNoise = new("HandleGadgetImpactNoise");
        var funcManaged = this.FindFunction(__name_HandleGadgetImpactNoise, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLoc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ThrownFromPos, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ReactRange, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.FName __name_AddAttacker;
    /// <summary>
    /// Function: AddAttacker
    /// </summary>
    public unsafe virtual void AddAttacker(BmSDK.BmGame.RBMAIController NewMember, bool bPlaySpottedLine = default)
    {
        if (__name_AddAttacker.Index == 0) __name_AddAttacker = new("AddAttacker");
        var funcManaged = this.FindFunction(__name_AddAttacker, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMember, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlaySpottedLine, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AlertAndAddAttacker;
    /// <summary>
    /// Function: AlertAndAddAttacker
    /// </summary>
    public unsafe virtual void AlertAndAddAttacker(BmSDK.BmGame.RBMAIController NewMember)
    {
        if (__name_AlertAndAddAttacker.Index == 0) __name_AlertAndAddAttacker = new("AlertAndAddAttacker");
        var funcManaged = this.FindFunction(__name_AlertAndAddAttacker, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMember, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ThugSawPlayer;
    /// <summary>
    /// Function: ThugSawPlayer
    /// </summary>
    public unsafe virtual void ThugSawPlayer(BmSDK.BmGame.RBMAIController NewMember)
    {
        if (__name_ThugSawPlayer.Index == 0) __name_ThugSawPlayer = new("ThugSawPlayer");
        var funcManaged = this.FindFunction(__name_ThugSawPlayer, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewMember, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ForceNearbyAttackLook;
    /// <summary>
    /// Function: ForceNearbyAttackLook
    /// </summary>
    public unsafe virtual void ForceNearbyAttackLook()
    {
        if (__name_ForceNearbyAttackLook.Index == 0) __name_ForceNearbyAttackLook = new("ForceNearbyAttackLook");
        var funcManaged = this.FindFunction(__name_ForceNearbyAttackLook, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ForceStartAttack;
    /// <summary>
    /// Function: ForceStartAttack
    /// </summary>
    public unsafe virtual void ForceStartAttack(bool bForceRestart = default)
    {
        if (__name_ForceStartAttack.Index == 0) __name_ForceStartAttack = new("ForceStartAttack");
        var funcManaged = this.FindFunction(__name_ForceStartAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceRestart, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IndirectAlertTriggered;
    /// <summary>
    /// Function: IndirectAlertTriggered
    /// </summary>
    public unsafe virtual void IndirectAlertTriggered(System.Numerics.Vector3 AlertLoc)
    {
        if (__name_IndirectAlertTriggered.Index == 0) __name_IndirectAlertTriggered = new("IndirectAlertTriggered");
        var funcManaged = this.FindFunction(__name_IndirectAlertTriggered, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(AlertLoc, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AreAttackersActive;
    /// <summary>
    /// Function: AreAttackersActive
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RGameRI.EPredAttackState AreAttackersActive()
    {
        if (__name_AreAttackersActive.Index == 0) __name_AreAttackersActive = new("AreAttackersActive");
        var funcManaged = this.FindFunction(__name_AreAttackersActive, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGameRI.EPredAttackState>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UnregisterGuardAEC;
    /// <summary>
    /// Function: UnregisterGuardAEC
    /// </summary>
    public unsafe virtual void UnregisterGuardAEC(BmSDK.BmGame.RAEC_Search_Sub_Guard ExGuardAEC)
    {
        if (__fn_UnregisterGuardAEC?.IsValid != true) __fn_UnregisterGuardAEC = this.FindFunction("UnregisterGuardAEC", true);
        var funcManaged = __fn_UnregisterGuardAEC;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ExGuardAEC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RegisterGuardAEC;
    /// <summary>
    /// Function: RegisterGuardAEC
    /// </summary>
    public unsafe virtual void RegisterGuardAEC(BmSDK.BmGame.RAEC_Search_Sub_Guard NewGuardAEC)
    {
        if (__fn_RegisterGuardAEC?.IsValid != true) __fn_RegisterGuardAEC = this.FindFunction("RegisterGuardAEC", true);
        var funcManaged = __fn_RegisterGuardAEC;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewGuardAEC, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetThoughts;
    /// <summary>
    /// Function: GetThoughts
    /// </summary>
    public unsafe override void GetThoughts(out BmSDK.TArray<BmSDK.Engine.Actor.FThought> ThoughtList)
    {
        if (__name_GetThoughts.Index == 0) __name_GetThoughts = new("GetThoughts");
        var funcManaged = this.FindFunction(__name_GetThoughts, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ThoughtList = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor.FThought>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.FName __name_TargetPlayerUpdated;
    /// <summary>
    /// Function: TargetPlayerUpdated
    /// </summary>
    public unsafe virtual void TargetPlayerUpdated()
    {
        if (__name_TargetPlayerUpdated.Index == 0) __name_TargetPlayerUpdated = new("TargetPlayerUpdated");
        var funcManaged = this.FindFunction(__name_TargetPlayerUpdated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_InitForPlayer;
    /// <summary>
    /// Function: InitForPlayer
    /// </summary>
    public unsafe virtual void InitForPlayer(BmSDK.BmGame.RPawnPlayer NewTargetPlayer)
    {
        if (__fn_InitForPlayer?.IsValid != true) __fn_InitForPlayer = this.FindFunction("InitForPlayer", true);
        var funcManaged = __fn_InitForPlayer;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewTargetPlayer, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CreateChildren;
    /// <summary>
    /// Function: CreateChildren
    /// </summary>
    public unsafe virtual void CreateChildren()
    {
        if (__name_CreateChildren.Index == 0) __name_CreateChildren = new("CreateChildren");
        var funcManaged = this.FindFunction(__name_CreateChildren, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: TargetPlayer
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnPlayer TargetPlayer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayer>(Ptr + 452); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 452); }
    }

    /// <summary>
    /// ArrayProperty: ActiveGuards
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmGame.RAEC_Search_Sub_Guard> ActiveGuards
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RAEC_Search_Sub_Guard>>(Ptr + 456); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 456); }
    }
}
