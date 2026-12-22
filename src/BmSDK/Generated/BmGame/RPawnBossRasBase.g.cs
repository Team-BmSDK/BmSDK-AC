#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RPawnBossRasBase<br/>
/// (size = 3884)
/// (flags = 144703670)
/// </summary>
public partial class RPawnBossRasBase : BmSDK.BmGame.RPawnVillainNinjaBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RPawnBossRasBase", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnBossRasBase.
    /// </summary>
    public static RPawnBossRasBase DefaultObject => (RPawnBossRasBase)StaticClass().DefaultObject;

    internal RPawnBossRasBase() { }

    /// <summary>
    /// Constructs a new RPawnBossRasBase
    /// </summary>
    public RPawnBossRasBase(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnBossRasBase(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasBase>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GetBurstOutEvent;
    /// <summary>
    /// Function: GetBurstOutEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetBurstOutEvent()
    {
        if (__name_GetBurstOutEvent.Index == 0) __name_GetBurstOutEvent = new("GetBurstOutEvent");
        var funcManaged = this.FindFunction(__name_GetBurstOutEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetElectricutedEvent;
    /// <summary>
    /// Function: GetElectricutedEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetElectricutedEvent()
    {
        if (__name_GetElectricutedEvent.Index == 0) __name_GetElectricutedEvent = new("GetElectricutedEvent");
        var funcManaged = this.FindFunction(__name_GetElectricutedEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetHitEvent;
    /// <summary>
    /// Function: GetHitEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetHitEvent()
    {
        if (__name_GetHitEvent.Index == 0) __name_GetHitEvent = new("GetHitEvent");
        var funcManaged = this.FindFunction(__name_GetHitEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetShurikanHitSandEvent;
    /// <summary>
    /// Function: GetShurikanHitSandEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetShurikanHitSandEvent()
    {
        if (__name_GetShurikanHitSandEvent.Index == 0) __name_GetShurikanHitSandEvent = new("GetShurikanHitSandEvent");
        var funcManaged = this.FindFunction(__name_GetShurikanHitSandEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetShurikanLoopEvent;
    /// <summary>
    /// Function: GetShurikanLoopEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetShurikanLoopEvent()
    {
        if (__name_GetShurikanLoopEvent.Index == 0) __name_GetShurikanLoopEvent = new("GetShurikanLoopEvent");
        var funcManaged = this.FindFunction(__name_GetShurikanLoopEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetShurikanStopEvent;
    /// <summary>
    /// Function: GetShurikanStopEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetShurikanStopEvent()
    {
        if (__name_GetShurikanStopEvent.Index == 0) __name_GetShurikanStopEvent = new("GetShurikanStopEvent");
        var funcManaged = this.FindFunction(__name_GetShurikanStopEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetBladeClusterHitBMEvent;
    /// <summary>
    /// Function: GetBladeClusterHitBMEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetBladeClusterHitBMEvent()
    {
        if (__name_GetBladeClusterHitBMEvent.Index == 0) __name_GetBladeClusterHitBMEvent = new("GetBladeClusterHitBMEvent");
        var funcManaged = this.FindFunction(__name_GetBladeClusterHitBMEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetBladeClusterStopEvent;
    /// <summary>
    /// Function: GetBladeClusterStopEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetBladeClusterStopEvent()
    {
        if (__name_GetBladeClusterStopEvent.Index == 0) __name_GetBladeClusterStopEvent = new("GetBladeClusterStopEvent");
        var funcManaged = this.FindFunction(__name_GetBladeClusterStopEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetBladeClusterFireEvent;
    /// <summary>
    /// Function: GetBladeClusterFireEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetBladeClusterFireEvent()
    {
        if (__name_GetBladeClusterFireEvent.Index == 0) __name_GetBladeClusterFireEvent = new("GetBladeClusterFireEvent");
        var funcManaged = this.FindFunction(__name_GetBladeClusterFireEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetBladeClusterSpawnEvent;
    /// <summary>
    /// Function: GetBladeClusterSpawnEvent
    /// </summary>
    public unsafe virtual BmSDK.Engine.AkEvent GetBladeClusterSpawnEvent()
    {
        if (__name_GetBladeClusterSpawnEvent.Index == 0) __name_GetBladeClusterSpawnEvent = new("GetBladeClusterSpawnEvent");
        var funcManaged = this.FindFunction(__name_GetBladeClusterSpawnEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IntroTaunt;
    /// <summary>
    /// Function: IntroTaunt
    /// </summary>
    public unsafe virtual void IntroTaunt()
    {
        if (__fn_IntroTaunt?.IsValid != true) __fn_IntroTaunt = this.FindFunction("IntroTaunt", true);
        var funcManaged = __fn_IntroTaunt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GiantAppearTaunt;
    /// <summary>
    /// Function: GiantAppearTaunt
    /// </summary>
    public unsafe virtual void GiantAppearTaunt()
    {
        if (__fn_GiantAppearTaunt?.IsValid != true) __fn_GiantAppearTaunt = this.FindFunction("GiantAppearTaunt", true);
        var funcManaged = __fn_GiantAppearTaunt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldForceBeatDown;
    /// <summary>
    /// Function: ShouldForceBeatDown
    /// </summary>
    public unsafe override bool ShouldForceBeatDown()
    {
        if (__name_ShouldForceBeatDown.Index == 0) __name_ShouldForceBeatDown = new("ShouldForceBeatDown");
        var funcManaged = this.FindFunction(__name_ShouldForceBeatDown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetForceIsInBeatdown;
    /// <summary>
    /// Function: SetForceIsInBeatdown
    /// </summary>
    public unsafe virtual void SetForceIsInBeatdown(bool bBeatdown)
    {
        if (__name_SetForceIsInBeatdown.Index == 0) __name_SetForceIsInBeatdown = new("SetForceIsInBeatdown");
        var funcManaged = this.FindFunction(__name_SetForceIsInBeatdown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBeatdown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowRECHelp;
    /// <summary>
    /// Function: ShowRECHelp
    /// </summary>
    public unsafe virtual void ShowRECHelp()
    {
        if (__fn_ShowRECHelp?.IsValid != true) __fn_ShowRECHelp = this.FindFunction("ShowRECHelp", true);
        var funcManaged = __fn_ShowRECHelp;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TrySpawnDemonBlastAttack;
    /// <summary>
    /// Function: TrySpawnDemonBlastAttack
    /// </summary>
    public unsafe virtual bool TrySpawnDemonBlastAttack()
    {
        if (__fn_TrySpawnDemonBlastAttack?.IsValid != true) __fn_TrySpawnDemonBlastAttack = this.FindFunction("TrySpawnDemonBlastAttack", true);
        var funcManaged = __fn_TrySpawnDemonBlastAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TrySpawnChopAttack;
    /// <summary>
    /// Function: TrySpawnChopAttack
    /// </summary>
    public unsafe virtual bool TrySpawnChopAttack()
    {
        if (__fn_TrySpawnChopAttack?.IsValid != true) __fn_TrySpawnChopAttack = this.FindFunction("TrySpawnChopAttack", true);
        var funcManaged = __fn_TrySpawnChopAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ClearLookAtPawn;
    /// <summary>
    /// Function: ClearLookAtPawn
    /// </summary>
    public unsafe virtual void ClearLookAtPawn()
    {
        if (__fn_ClearLookAtPawn?.IsValid != true) __fn_ClearLookAtPawn = this.FindFunction("ClearLookAtPawn", true);
        var funcManaged = __fn_ClearLookAtPawn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactSmall;
    /// <summary>
    /// Function: ImpactSmall
    /// </summary>
    public unsafe virtual void ImpactSmall()
    {
        if (__fn_ImpactSmall?.IsValid != true) __fn_ImpactSmall = this.FindFunction("ImpactSmall", true);
        var funcManaged = __fn_ImpactSmall;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ImpactStrong;
    /// <summary>
    /// Function: ImpactStrong
    /// </summary>
    public unsafe virtual void ImpactStrong(bool bScreenShake = default)
    {
        if (__fn_ImpactStrong?.IsValid != true) __fn_ImpactStrong = this.FindFunction("ImpactStrong", true);
        var funcManaged = __fn_ImpactStrong;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bScreenShake, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShouldBlindFireBatarang;
    /// <summary>
    /// Function: ShouldBlindFireBatarang
    /// </summary>
    public unsafe virtual bool ShouldBlindFireBatarang()
    {
        if (__fn_ShouldBlindFireBatarang?.IsValid != true) __fn_ShouldBlindFireBatarang = this.FindFunction("ShouldBlindFireBatarang", true);
        var funcManaged = __fn_ShouldBlindFireBatarang;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CanTeleport;
    /// <summary>
    /// Function: CanTeleport
    /// </summary>
    public unsafe virtual bool CanTeleport()
    {
        if (__fn_CanTeleport?.IsValid != true) __fn_CanTeleport = this.FindFunction("CanTeleport", true);
        var funcManaged = __fn_CanTeleport;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ResetMaterials;
    /// <summary>
    /// Function: ResetMaterials
    /// </summary>
    public unsafe virtual void ResetMaterials(BmSDK.Engine.SkeletalMeshComponent SMesh)
    {
        if (__fn_ResetMaterials?.IsValid != true) __fn_ResetMaterials = this.FindFunction("ResetMaterials", true);
        var funcManaged = __fn_ResetMaterials;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SMesh, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Tick;
    /// <summary>
    /// Function: Tick
    /// </summary>
    public unsafe override void Tick(float DeltaTime)
    {
        if (__name_Tick.Index == 0) __name_Tick = new("Tick");
        var funcManaged = this.FindFunction(__name_Tick, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldGetUpWhenHitFloor;
    /// <summary>
    /// Function: ShouldGetUpWhenHitFloor
    /// </summary>
    public unsafe override bool ShouldGetUpWhenHitFloor()
    {
        if (__name_ShouldGetUpWhenHitFloor.Index == 0) __name_ShouldGetUpWhenHitFloor = new("ShouldGetUpWhenHitFloor");
        var funcManaged = this.FindFunction(__name_ShouldGetUpWhenHitFloor, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_UpdateDesintegrate;
    /// <summary>
    /// Function: UpdateDesintegrate
    /// </summary>
    public unsafe virtual bool UpdateDesintegrate(float DeltaTime)
    {
        if (__name_UpdateDesintegrate.Index == 0) __name_UpdateDesintegrate = new("UpdateDesintegrate");
        var funcManaged = this.FindFunction(__name_UpdateDesintegrate, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_SetDestroyPending;
    /// <summary>
    /// Function: SetDestroyPending
    /// </summary>
    public unsafe virtual void SetDestroyPending()
    {
        if (__name_SetDestroyPending.Index == 0) __name_SetDestroyPending = new("SetDestroyPending");
        var funcManaged = this.FindFunction(__name_SetDestroyPending, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OnChargeComplete;
    /// <summary>
    /// Function: OnChargeComplete
    /// </summary>
    public unsafe virtual void OnChargeComplete()
    {
        if (__fn_OnChargeComplete?.IsValid != true) __fn_OnChargeComplete = this.FindFunction("OnChargeComplete", true);
        var funcManaged = __fn_OnChargeComplete;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetCombatBehaviourState;
    /// <summary>
    /// Function: SetCombatBehaviourState
    /// </summary>
    public unsafe virtual void SetCombatBehaviourState(BmSDK.FName NewState)
    {
        if (__fn_SetCombatBehaviourState?.IsValid != true) __fn_SetCombatBehaviourState = this.FindFunction("SetCombatBehaviourState", true);
        var funcManaged = __fn_SetCombatBehaviourState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewState, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideToBurstOut;
    /// <summary>
    /// Function: HideToBurstOut
    /// </summary>
    public unsafe virtual void HideToBurstOut()
    {
        if (__fn_HideToBurstOut?.IsValid != true) __fn_HideToBurstOut = this.FindFunction("HideToBurstOut", true);
        var funcManaged = __fn_HideToBurstOut;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GotoLandAndCharge;
    /// <summary>
    /// Function: GotoLandAndCharge
    /// </summary>
    public unsafe virtual void GotoLandAndCharge()
    {
        if (__fn_GotoLandAndCharge?.IsValid != true) __fn_GotoLandAndCharge = this.FindFunction("GotoLandAndCharge", true);
        var funcManaged = __fn_GotoLandAndCharge;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnFuryAttack;
    /// <summary>
    /// Function: SpawnFuryAttack
    /// </summary>
    public unsafe virtual void SpawnFuryAttack(bool bDoSmokeBomb = default)
    {
        if (__name_SpawnFuryAttack.Index == 0) __name_SpawnFuryAttack = new("SpawnFuryAttack");
        var funcManaged = this.FindFunction(__name_SpawnFuryAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoSmokeBomb, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnDoneHide;
    /// <summary>
    /// Function: OnDoneHide
    /// </summary>
    public unsafe virtual void OnDoneHide()
    {
        if (__name_OnDoneHide.Index == 0) __name_OnDoneHide = new("OnDoneHide");
        var funcManaged = this.FindFunction(__name_OnDoneHide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnStartedHide;
    /// <summary>
    /// Function: OnStartedHide
    /// </summary>
    public unsafe virtual void OnStartedHide()
    {
        if (__name_OnStartedHide.Index == 0) __name_OnStartedHide = new("OnStartedHide");
        var funcManaged = this.FindFunction(__name_OnStartedHide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsHideDone;
    /// <summary>
    /// Function: IsHideDone
    /// </summary>
    public unsafe virtual bool IsHideDone()
    {
        if (__name_IsHideDone.Index == 0) __name_IsHideDone = new("IsHideDone");
        var funcManaged = this.FindFunction(__name_IsHideDone, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_Hidden;
    /// <summary>
    /// Function: Hidden
    /// </summary>
    public unsafe virtual void Hidden()
    {
        if (__name_Hidden.Index == 0) __name_Hidden = new("Hidden");
        var funcManaged = this.FindFunction(__name_Hidden, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartHide;
    /// <summary>
    /// Function: StartHide
    /// </summary>
    public unsafe virtual void StartHide(BmSDK.FName OnDoneHideFunc, System.Numerics.Vector3 HideLoc, bool bInstant = default, float HideTime = default)
    {
        if (__name_StartHide.Index == 0) __name_StartHide = new("StartHide");
        var funcManaged = this.FindFunction(__name_StartHide, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OnDoneHideFunc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HideLoc, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bInstant, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HideTime, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnDesintegrateParticles;
    /// <summary>
    /// Function: SpawnDesintegrateParticles
    /// </summary>
    public unsafe virtual void SpawnDesintegrateParticles(bool bPlaySfx = default)
    {
        if (__name_SpawnDesintegrateParticles.Index == 0) __name_SpawnDesintegrateParticles = new("SpawnDesintegrateParticles");
        var funcManaged = this.FindFunction(__name_SpawnDesintegrateParticles, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlaySfx, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayChargeInSpeech;
    /// <summary>
    /// Function: PlayChargeInSpeech
    /// </summary>
    public unsafe virtual void PlayChargeInSpeech()
    {
        if (__name_PlayChargeInSpeech.Index == 0) __name_PlayChargeInSpeech = new("PlayChargeInSpeech");
        var funcManaged = this.FindFunction(__name_PlayChargeInSpeech, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnSpectral;
    /// <summary>
    /// Function: SpawnSpectral
    /// </summary>
    public unsafe virtual void SpawnSpectral()
    {
        if (__name_SpawnSpectral.Index == 0) __name_SpawnSpectral = new("SpawnSpectral");
        var funcManaged = this.FindFunction(__name_SpawnSpectral, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetRealRas;
    /// <summary>
    /// Function: SetRealRas
    /// </summary>
    public unsafe virtual void SetRealRas()
    {
        if (__name_SetRealRas.Index == 0) __name_SetRealRas = new("SetRealRas");
        var funcManaged = this.FindFunction(__name_SetRealRas, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnCombatMoveExit;
    /// <summary>
    /// Function: OnCombatMoveExit
    /// </summary>
    public unsafe virtual void OnCombatMoveExit()
    {
        if (__name_OnCombatMoveExit.Index == 0) __name_OnCombatMoveExit = new("OnCombatMoveExit");
        var funcManaged = this.FindFunction(__name_OnCombatMoveExit, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetSandMesh;
    /// <summary>
    /// Function: SetSandMesh
    /// </summary>
    public unsafe virtual void SetSandMesh()
    {
        if (__name_SetSandMesh.Index == 0) __name_SetSandMesh = new("SetSandMesh");
        var funcManaged = this.FindFunction(__name_SetSandMesh, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetDefaultMesh;
    /// <summary>
    /// Function: SetDefaultMesh
    /// </summary>
    public unsafe virtual void SetDefaultMesh(bool bPlayPfx = default)
    {
        if (__name_SetDefaultMesh.Index == 0) __name_SetDefaultMesh = new("SetDefaultMesh");
        var funcManaged = this.FindFunction(__name_SetDefaultMesh, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayPfx, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateSandFieldFX;
    /// <summary>
    /// Function: DeactivateSandFieldFX
    /// </summary>
    public unsafe virtual void DeactivateSandFieldFX()
    {
        if (__name_DeactivateSandFieldFX.Index == 0) __name_DeactivateSandFieldFX = new("DeactivateSandFieldFX");
        var funcManaged = this.FindFunction(__name_DeactivateSandFieldFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateSandFieldFX;
    /// <summary>
    /// Function: ActivateSandFieldFX
    /// </summary>
    public unsafe virtual void ActivateSandFieldFX()
    {
        if (__name_ActivateSandFieldFX.Index == 0) __name_ActivateSandFieldFX = new("ActivateSandFieldFX");
        var funcManaged = this.FindFunction(__name_ActivateSandFieldFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivatePrecursor;
    /// <summary>
    /// Function: DeactivatePrecursor
    /// </summary>
    public unsafe virtual void DeactivatePrecursor()
    {
        if (__name_DeactivatePrecursor.Index == 0) __name_DeactivatePrecursor = new("DeactivatePrecursor");
        var funcManaged = this.FindFunction(__name_DeactivatePrecursor, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivatePrecursor;
    /// <summary>
    /// Function: ActivatePrecursor
    /// </summary>
    public unsafe virtual void ActivatePrecursor()
    {
        if (__name_ActivatePrecursor.Index == 0) __name_ActivatePrecursor = new("ActivatePrecursor");
        var funcManaged = this.FindFunction(__name_ActivatePrecursor, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateAura;
    /// <summary>
    /// Function: DeactivateAura
    /// </summary>
    public unsafe virtual void DeactivateAura()
    {
        if (__name_DeactivateAura.Index == 0) __name_DeactivateAura = new("DeactivateAura");
        var funcManaged = this.FindFunction(__name_DeactivateAura, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateAura;
    /// <summary>
    /// Function: ActivateAura
    /// </summary>
    public unsafe virtual void ActivateAura()
    {
        if (__name_ActivateAura.Index == 0) __name_ActivateAura = new("ActivateAura");
        var funcManaged = this.FindFunction(__name_ActivateAura, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateWaistBlendFX;
    /// <summary>
    /// Function: DeactivateWaistBlendFX
    /// </summary>
    public unsafe virtual void DeactivateWaistBlendFX()
    {
        if (__name_DeactivateWaistBlendFX.Index == 0) __name_DeactivateWaistBlendFX = new("DeactivateWaistBlendFX");
        var funcManaged = this.FindFunction(__name_DeactivateWaistBlendFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateWaistBlendFX;
    /// <summary>
    /// Function: ActivateWaistBlendFX
    /// </summary>
    public unsafe virtual void ActivateWaistBlendFX()
    {
        if (__name_ActivateWaistBlendFX.Index == 0) __name_ActivateWaistBlendFX = new("ActivateWaistBlendFX");
        var funcManaged = this.FindFunction(__name_ActivateWaistBlendFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetBatmanMovement;
    /// <summary>
    /// Function: GetBatmanMovement
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RPawnBossRasBase.EBatmanMovement GetBatmanMovement()
    {
        if (__name_GetBatmanMovement.Index == 0) __name_GetBatmanMovement = new("GetBatmanMovement");
        var funcManaged = this.FindFunction(__name_GetBatmanMovement, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase.EBatmanMovement>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpawnChopAttackBarrier;
    /// <summary>
    /// Function: SpawnChopAttackBarrier
    /// </summary>
    public unsafe virtual void SpawnChopAttackBarrier(System.Numerics.Vector3 SwordLoc, BmSDK.Rotator SwordRot)
    {
        if (__name_SpawnChopAttackBarrier.Index == 0) __name_SpawnChopAttackBarrier = new("SpawnChopAttackBarrier");
        var funcManaged = this.FindFunction(__name_SpawnChopAttackBarrier, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SwordLoc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SwordRot, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetSwordRotation;
    /// <summary>
    /// Function: GetSwordRotation
    /// </summary>
    public unsafe virtual BmSDK.Rotator GetSwordRotation()
    {
        if (__name_GetSwordRotation.Index == 0) __name_GetSwordRotation = new("GetSwordRotation");
        var funcManaged = this.FindFunction(__name_GetSwordRotation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetSwordLocation;
    /// <summary>
    /// Function: GetSwordLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetSwordLocation()
    {
        if (__name_GetSwordLocation.Index == 0) __name_GetSwordLocation = new("GetSwordLocation");
        var funcManaged = this.FindFunction(__name_GetSwordLocation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsRasHit;
    /// <summary>
    /// Function: IsRasHit
    /// </summary>
    public unsafe virtual bool IsRasHit()
    {
        if (__name_IsRasHit.Index == 0) __name_IsRasHit = new("IsRasHit");
        var funcManaged = this.FindFunction(__name_IsRasHit, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_HitSwordWall;
    /// <summary>
    /// Function: HitSwordWall
    /// </summary>
    public unsafe virtual void HitSwordWall()
    {
        if (__name_HitSwordWall.Index == 0) __name_HitSwordWall = new("HitSwordWall");
        var funcManaged = this.FindFunction(__name_HitSwordWall, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShieldTurnToProtect;
    /// <summary>
    /// Function: ShieldTurnToProtect
    /// </summary>
    public unsafe virtual void ShieldTurnToProtect()
    {
        if (__name_ShieldTurnToProtect.Index == 0) __name_ShieldTurnToProtect = new("ShieldTurnToProtect");
        var funcManaged = this.FindFunction(__name_ShieldTurnToProtect, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateShield;
    /// <summary>
    /// Function: ActivateShield
    /// </summary>
    public unsafe virtual void ActivateShield(bool bMultiGaps)
    {
        if (__name_ActivateShield.Index == 0) __name_ActivateShield = new("ActivateShield");
        var funcManaged = this.FindFunction(__name_ActivateShield, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMultiGaps, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TripAnyGooMines;
    /// <summary>
    /// Function: TripAnyGooMines
    /// </summary>
    public unsafe virtual void TripAnyGooMines()
    {
        if (__name_TripAnyGooMines.Index == 0) __name_TripAnyGooMines = new("TripAnyGooMines");
        var funcManaged = this.FindFunction(__name_TripAnyGooMines, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnHitReaction;
    /// <summary>
    /// Function: SpawnHitReaction
    /// </summary>
    public unsafe virtual void SpawnHitReaction(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo, BmSDK.FName MovementStance)
    {
        if (__name_SpawnHitReaction.Index == 0) __name_SpawnHitReaction = new("SpawnHitReaction");
        var funcManaged = this.FindFunction(__name_SpawnHitReaction, false);
        byte* paramsPtr = stackalloc byte[252];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 244);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnChopAttack;
    /// <summary>
    /// Function: SpawnChopAttack
    /// </summary>
    public unsafe virtual void SpawnChopAttack()
    {
        if (__name_SpawnChopAttack.Index == 0) __name_SpawnChopAttack = new("SpawnChopAttack");
        var funcManaged = this.FindFunction(__name_SpawnChopAttack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnSwordAttack;
    /// <summary>
    /// Function: SpawnSwordAttack
    /// </summary>
    public unsafe virtual void SpawnSwordAttack(BmSDK.FName SummonPose, BmSDK.FName Transition)
    {
        if (__name_SpawnSwordAttack.Index == 0) __name_SpawnSwordAttack = new("SpawnSwordAttack");
        var funcManaged = this.FindFunction(__name_SpawnSwordAttack, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SummonPose, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Transition, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnChargeAttack;
    /// <summary>
    /// Function: SpawnChargeAttack
    /// </summary>
    public unsafe virtual void SpawnChargeAttack()
    {
        if (__name_SpawnChargeAttack.Index == 0) __name_SpawnChargeAttack = new("SpawnChargeAttack");
        var funcManaged = this.FindFunction(__name_SpawnChargeAttack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnMoveDemonBlast;
    /// <summary>
    /// Function: SpawnMoveDemonBlast
    /// </summary>
    public unsafe virtual void SpawnMoveDemonBlast()
    {
        if (__name_SpawnMoveDemonBlast.Index == 0) __name_SpawnMoveDemonBlast = new("SpawnMoveDemonBlast");
        var funcManaged = this.FindFunction(__name_SpawnMoveDemonBlast, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: EBatmanMovement
    /// </summary>
    public enum EBatmanMovement : byte
    {
        EBM_None = 0,
        EBM_Clockwise = 1,
        EBM_AntiClockwise = 2,
        EBM_ClockwiseRun = 3,
        EBM_AntiClockwiseRun = 4,
        EBM_MAX = 5,
    }

    /// <summary>
    /// ObjectProperty: BossController
    /// </summary>
    public unsafe BmSDK.BmGame.RSeqAct_RasBossLogicBase BossController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_RasBossLogicBase>(Ptr + 3600); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3600); }
    }

    /// <summary>
    /// ObjectProperty: CombatBehaviour
    /// </summary>
    public unsafe BmSDK.BmGame.RBMBehaviour_CombatRas CombatBehaviour
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour_CombatRas>(Ptr + 3604); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3604); }
    }

    /// <summary>
    /// ClassProperty: TakeHostageBehaviourClass
    /// </summary>
    public unsafe BmSDK.Class TakeHostageBehaviourClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3608); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3608); }
    }

    /// <summary>
    /// BoolProperty: bIsRealRas
    /// </summary>
    public unsafe bool bIsRealRas
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3612); }
    }

    /// <summary>
    /// BoolProperty: bDemonBlast
    /// </summary>
    public unsafe bool bDemonBlast
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3612); }
    }

    /// <summary>
    /// BoolProperty: bDestroyPending
    /// </summary>
    public unsafe bool bDestroyPending
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3612); }
    }

    /// <summary>
    /// BoolProperty: bDoIntroCharge
    /// </summary>
    public unsafe bool bDoIntroCharge
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3612); }
    }

    /// <summary>
    /// BoolProperty: bIgnoreGadgetHit
    /// </summary>
    public unsafe bool bIgnoreGadgetHit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3612); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3612); }
    }

    /// <summary>
    /// ComponentProperty: MagBlastOverride
    /// </summary>
    public unsafe BmSDK.Engine.RInteractionComponent MagBlastOverride
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.RInteractionComponent>(Ptr + 3616); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3616); }
    }

    /// <summary>
    /// ComponentProperty: ChargeUpFXComp
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent ChargeUpFXComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3620); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3620); }
    }

    /// <summary>
    /// ObjectProperty: FireDemonBlastFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem FireDemonBlastFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3624); }
    }

    /// <summary>
    /// ObjectProperty: DestroyedFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem DestroyedFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3628); }
    }

    /// <summary>
    /// ObjectProperty: DemonBlastImpactFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem DemonBlastImpactFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3632); }
    }

    /// <summary>
    /// ObjectProperty: DemonBlastImpactSandFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem DemonBlastImpactSandFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3636); }
    }

    /// <summary>
    /// ObjectProperty: DemonBlastImpactBatarangFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem DemonBlastImpactBatarangFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3640); }
    }

    /// <summary>
    /// ObjectProperty: ChargeBuildUpFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem ChargeBuildUpFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3644); }
    }

    /// <summary>
    /// ObjectProperty: ShurikanChargeUp
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem ShurikanChargeUp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3648); }
    }

    /// <summary>
    /// ObjectProperty: AttackSwordFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem AttackSwordFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3652); }
    }

    /// <summary>
    /// ObjectProperty: AttackSwordHitFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem AttackSwordHitFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3656); }
    }

    /// <summary>
    /// ObjectProperty: ChargingFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem ChargingFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3660); }
    }

    /// <summary>
    /// ObjectProperty: PrecursorFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem PrecursorFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3664); }
    }

    /// <summary>
    /// ObjectProperty: SandFieldFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem SandFieldFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3668); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3668); }
    }

    /// <summary>
    /// ObjectProperty: SwordImpactBMVfx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem SwordImpactBMVfx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3672); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3672); }
    }

    /// <summary>
    /// ObjectProperty: SwordImpactEvent
    /// </summary>
    public unsafe BmSDK.Engine.AkEvent SwordImpactEvent
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(Ptr + 3676); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3676); }
    }

    /// <summary>
    /// ClassProperty: LastAttackClass
    /// </summary>
    public unsafe BmSDK.Class LastAttackClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3680); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3680); }
    }

    /// <summary>
    /// IntProperty: LastSwordSlot
    /// </summary>
    public unsafe int LastSwordSlot
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3684); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3684); }
    }

    /// <summary>
    /// ClassProperty: FinalAttackClass
    /// </summary>
    public unsafe BmSDK.Class FinalAttackClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3688); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3688); }
    }

    /// <summary>
    /// ClassProperty: SwordGrabCounterClass
    /// </summary>
    public unsafe BmSDK.Class SwordGrabCounterClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3692); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3692); }
    }

    /// <summary>
    /// ClassProperty: FuryAttackClass
    /// </summary>
    public unsafe BmSDK.Class FuryAttackClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3696); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3696); }
    }

    /// <summary>
    /// ClassProperty: GiantBladeClass
    /// </summary>
    public unsafe BmSDK.Class GiantBladeClass
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 3700); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3700); }
    }

    /// <summary>
    /// ObjectProperty: PairedAnimSet
    /// </summary>
    public unsafe BmSDK.Engine.AnimSet PairedAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3704); }
    }

    /// <summary>
    /// ObjectProperty: BMPairedAnimSet
    /// </summary>
    public unsafe BmSDK.Engine.AnimSet BMPairedAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3708); }
    }

    /// <summary>
    /// ObjectProperty: CamAnimSet
    /// </summary>
    public unsafe BmSDK.Engine.AnimSet CamAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3712); }
    }

    /// <summary>
    /// ObjectProperty: BurlyHitAnimSet
    /// </summary>
    public unsafe BmSDK.Engine.AnimSet BurlyHitAnimSet
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(Ptr + 3716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3716); }
    }

    /// <summary>
    /// StructProperty: HideLocation
    /// </summary>
    public unsafe ref System.Numerics.Vector3 HideLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 3720);

    /// <summary>
    /// FloatProperty: LastFuryJumpInYaw
    /// </summary>
    public unsafe float LastFuryJumpInYaw
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3732); }
    }

    /// <summary>
    /// IntProperty: LastFurySpeech
    /// </summary>
    public unsafe int LastFurySpeech
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3736); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3736); }
    }

    /// <summary>
    /// StructProperty: ImpactScreenShake
    /// </summary>
    public unsafe ref BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct ImpactScreenShake
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct>(Ptr + 3740);
}
