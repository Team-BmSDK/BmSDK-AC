#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnBossRas<br/>
/// (size = 4024)
/// (flags = 10486326)
/// </summary>
public partial class RPawnBossRas : BmSDK.BmScript.RPawnBossRasScriptBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnBossRas", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnBossRas.
    /// </summary>
    public static RPawnBossRas DefaultObject => (RPawnBossRas)StaticClass().DefaultObject;

    internal RPawnBossRas() { }

    /// <summary>
    /// Constructs a new RPawnBossRas
    /// </summary>
    public RPawnBossRas(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnBossRas(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRas>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GetShurikanHitSandEvent;
    /// <summary>
    /// Function: GetShurikanHitSandEvent
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetShurikanHitSandEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetShurikanLoopEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetShurikanStopEvent()
    {
        if (__name_GetShurikanStopEvent.Index == 0) __name_GetShurikanStopEvent = new("GetShurikanStopEvent");
        var funcManaged = this.FindFunction(__name_GetShurikanStopEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetBurstOutEvent;
    /// <summary>
    /// Function: GetBurstOutEvent
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetBurstOutEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetElectricutedEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetHitEvent()
    {
        if (__name_GetHitEvent.Index == 0) __name_GetHitEvent = new("GetHitEvent");
        var funcManaged = this.FindFunction(__name_GetHitEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetBladeClusterHitBMEvent;
    /// <summary>
    /// Function: GetBladeClusterHitBMEvent
    /// </summary>
    public unsafe override BmSDK.Engine.AkEvent GetBladeClusterHitBMEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetBladeClusterStopEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetBladeClusterFireEvent()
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
    public unsafe override BmSDK.Engine.AkEvent GetBladeClusterSpawnEvent()
    {
        if (__name_GetBladeClusterSpawnEvent.Index == 0) __name_GetBladeClusterSpawnEvent = new("GetBladeClusterSpawnEvent");
        var funcManaged = this.FindFunction(__name_GetBladeClusterSpawnEvent, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_TargettedBy;
    /// <summary>
    /// Function: TargettedBy
    /// </summary>
    public unsafe override BmSDK.BmGame.RPawnCombat.TargetStrikeResponse TargettedBy(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class dmgType, bool bFar = default)
    {
        if (__name_TargettedBy.Index == 0) __name_TargettedBy = new("TargettedBy");
        var funcManaged = this.FindFunction(__name_TargettedBy, false);
        byte* paramsPtr = stackalloc byte[13];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFar, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.TargetStrikeResponse>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_StopFlashingAttackingFX;
    /// <summary>
    /// Function: StopFlashingAttackingFX
    /// </summary>
    public unsafe virtual void StopFlashingAttackingFX()
    {
        if (__fn_StopFlashingAttackingFX?.IsValid != true) __fn_StopFlashingAttackingFX = this.FindFunction("StopFlashingAttackingFX", true);
        var funcManaged = __fn_StopFlashingAttackingFX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartFlashingAttackingFX;
    /// <summary>
    /// Function: StartFlashingAttackingFX
    /// </summary>
    public unsafe virtual void StartFlashingAttackingFX()
    {
        if (__fn_StartFlashingAttackingFX?.IsValid != true) __fn_StartFlashingAttackingFX = this.FindFunction("StartFlashingAttackingFX", true);
        var funcManaged = __fn_StartFlashingAttackingFX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetOverrideImpactFX;
    /// <summary>
    /// Function: GetOverrideImpactFX
    /// </summary>
    public unsafe override BmSDK.Engine.ParticleSystem GetOverrideImpactFX()
    {
        if (__name_GetOverrideImpactFX.Index == 0) __name_GetOverrideImpactFX = new("GetOverrideImpactFX");
        var funcManaged = this.FindFunction(__name_GetOverrideImpactFX, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SetSandCloneVisibilityFx;
    /// <summary>
    /// Function: SetSandCloneVisibilityFx
    /// </summary>
    public unsafe virtual void SetSandCloneVisibilityFx(float Param)
    {
        if (__fn_SetSandCloneVisibilityFx?.IsValid != true) __fn_SetSandCloneVisibilityFx = this.FindFunction("SetSandCloneVisibilityFx", true);
        var funcManaged = __fn_SetSandCloneVisibilityFx;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Param, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateDesintegrate;
    /// <summary>
    /// Function: UpdateDesintegrate
    /// </summary>
    public unsafe override bool UpdateDesintegrate(float DeltaTime)
    {
        if (__name_UpdateDesintegrate.Index == 0) __name_UpdateDesintegrate = new("UpdateDesintegrate");
        var funcManaged = this.FindFunction(__name_UpdateDesintegrate, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_PlayRagdoll;
    /// <summary>
    /// Function: PlayRagdoll
    /// </summary>
    public unsafe override void PlayRagdoll(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo, BmSDK.BmGame.RGameInfo.RagdollStunType NewStunType = default, bool bKill = default)
    {
        if (__name_PlayRagdoll.Index == 0) __name_PlayRagdoll = new("PlayRagdoll");
        var funcManaged = this.FindFunction(__name_PlayRagdoll, false);
        byte* paramsPtr = stackalloc byte[252];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewStunType, paramsPtr + 244);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bKill, paramsPtr + 248);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetDestroyPending;
    /// <summary>
    /// Function: SetDestroyPending
    /// </summary>
    public unsafe override void SetDestroyPending()
    {
        if (__name_SetDestroyPending.Index == 0) __name_SetDestroyPending = new("SetDestroyPending");
        var funcManaged = this.FindFunction(__name_SetDestroyPending, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnDesintegrateParticles;
    /// <summary>
    /// Function: SpawnDesintegrateParticles
    /// </summary>
    public unsafe override void SpawnDesintegrateParticles(bool bPlaySfx = default)
    {
        if (__name_SpawnDesintegrateParticles.Index == 0) __name_SpawnDesintegrateParticles = new("SpawnDesintegrateParticles");
        var funcManaged = this.FindFunction(__name_SpawnDesintegrateParticles, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlaySfx, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateSandFieldFX;
    /// <summary>
    /// Function: DeactivateSandFieldFX
    /// </summary>
    public unsafe override void DeactivateSandFieldFX()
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
    public unsafe override void ActivateSandFieldFX()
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
    public unsafe override void DeactivatePrecursor()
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
    public unsafe override void ActivatePrecursor()
    {
        if (__name_ActivatePrecursor.Index == 0) __name_ActivatePrecursor = new("ActivatePrecursor");
        var funcManaged = this.FindFunction(__name_ActivatePrecursor, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateAura;
    /// <summary>
    /// Function: DeactivateAura
    /// </summary>
    public unsafe override void DeactivateAura()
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
    public unsafe override void ActivateAura()
    {
        if (__name_ActivateAura.Index == 0) __name_ActivateAura = new("ActivateAura");
        var funcManaged = this.FindFunction(__name_ActivateAura, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayChargeInSpeech;
    /// <summary>
    /// Function: PlayChargeInSpeech
    /// </summary>
    public unsafe override void PlayChargeInSpeech()
    {
        if (__name_PlayChargeInSpeech.Index == 0) __name_PlayChargeInSpeech = new("PlayChargeInSpeech");
        var funcManaged = this.FindFunction(__name_PlayChargeInSpeech, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BatmanProgramBatarang;
    /// <summary>
    /// Function: BatmanProgramBatarang
    /// </summary>
    public unsafe virtual void BatmanProgramBatarang()
    {
        if (__fn_BatmanProgramBatarang?.IsValid != true) __fn_BatmanProgramBatarang = this.FindFunction("BatmanProgramBatarang", true);
        var funcManaged = __fn_BatmanProgramBatarang;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanRecoverFromStunned;
    /// <summary>
    /// Function: CanRecoverFromStunned
    /// </summary>
    public unsafe override bool CanRecoverFromStunned()
    {
        if (__name_CanRecoverFromStunned.Index == 0) __name_CanRecoverFromStunned = new("CanRecoverFromStunned");
        var funcManaged = this.FindFunction(__name_CanRecoverFromStunned, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetUpFromRagdoll;
    /// <summary>
    /// Function: GetUpFromRagdoll
    /// </summary>
    public unsafe override void GetUpFromRagdoll(BmSDK.FName TargetMovementStance, BmSDK.FName TargetWeaponStance, bool ForceGetup = default)
    {
        if (__name_GetUpFromRagdoll.Index == 0) __name_GetUpFromRagdoll = new("GetUpFromRagdoll");
        var funcManaged = this.FindFunction(__name_GetUpFromRagdoll, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetMovementStance, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetWeaponStance, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceGetup, paramsPtr + 16);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FuryJumpIn;
    /// <summary>
    /// Function: FuryJumpIn
    /// </summary>
    public unsafe virtual void FuryJumpIn()
    {
        if (__fn_FuryJumpIn?.IsValid != true) __fn_FuryJumpIn = this.FindFunction("FuryJumpIn", true);
        var funcManaged = __fn_FuryJumpIn;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FuryPreJumpIn;
    /// <summary>
    /// Function: FuryPreJumpIn
    /// </summary>
    public unsafe virtual void FuryPreJumpIn()
    {
        if (__fn_FuryPreJumpIn?.IsValid != true) __fn_FuryPreJumpIn = this.FindFunction("FuryPreJumpIn", true);
        var funcManaged = __fn_FuryPreJumpIn;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnDoneHide;
    /// <summary>
    /// Function: OnDoneHide
    /// </summary>
    public unsafe override void OnDoneHide()
    {
        if (__name_OnDoneHide.Index == 0) __name_OnDoneHide = new("OnDoneHide");
        var funcManaged = this.FindFunction(__name_OnDoneHide, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideTimerEnded;
    /// <summary>
    /// Function: HideTimerEnded
    /// </summary>
    public unsafe virtual void HideTimerEnded()
    {
        if (__fn_HideTimerEnded?.IsValid != true) __fn_HideTimerEnded = this.FindFunction("HideTimerEnded", true);
        var funcManaged = __fn_HideTimerEnded;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartHideTimer;
    /// <summary>
    /// Function: StartHideTimer
    /// </summary>
    public unsafe virtual void StartHideTimer()
    {
        if (__fn_StartHideTimer?.IsValid != true) __fn_StartHideTimer = this.FindFunction("StartHideTimer", true);
        var funcManaged = __fn_StartHideTimer;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StartHide;
    /// <summary>
    /// Function: StartHide
    /// </summary>
    public unsafe override void StartHide(BmSDK.FName OnDoneHideFunc, System.Numerics.Vector3 HideLoc, bool bInstant = default, float HideTime = default)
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

    private static BmSDK.FName __name_IsHideDone;
    /// <summary>
    /// Function: IsHideDone
    /// </summary>
    public unsafe override bool IsHideDone()
    {
        if (__name_IsHideDone.Index == 0) __name_IsHideDone = new("IsHideDone");
        var funcManaged = this.FindFunction(__name_IsHideDone, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CheckDodgeProjectile;
    /// <summary>
    /// Function: CheckDodgeProjectile
    /// </summary>
    public unsafe override bool CheckDodgeProjectile(BmSDK.BmGame.RPawn Thrower, BmSDK.FName TargetBone, System.Numerics.Vector3 ProjPos, int BatarangID, bool bForceDodge = default, bool bSteerableProj = default)
    {
        if (__name_CheckDodgeProjectile.Index == 0) __name_CheckDodgeProjectile = new("CheckDodgeProjectile");
        var funcManaged = this.FindFunction(__name_CheckDodgeProjectile, false);
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Thrower, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetBone, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ProjPos, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(BatarangID, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceDodge, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSteerableProj, paramsPtr + 32);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 36);
    }

    private static BmSDK.FName __name_SpawnSpecialAttack;
    /// <summary>
    /// Function: SpawnSpecialAttack
    /// </summary>
    public unsafe override bool SpawnSpecialAttack(BmSDK.BmGame.RPawnPlayerCombat PlayerPawn, BmSDK.Class dmgType)
    {
        if (__name_SpawnSpecialAttack.Index == 0) __name_SpawnSpecialAttack = new("SpawnSpecialAttack");
        var funcManaged = this.FindFunction(__name_SpawnSpecialAttack, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_CanBeatdownFinish;
    /// <summary>
    /// Function: CanBeatdownFinish
    /// </summary>
    public unsafe override bool CanBeatdownFinish()
    {
        if (__name_CanBeatdownFinish.Index == 0) __name_CanBeatdownFinish = new("CanBeatdownFinish");
        var funcManaged = this.FindFunction(__name_CanBeatdownFinish, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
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

    private static BmSDK.Function __fn_ForceIsInBeatdown;
    /// <summary>
    /// Function: ForceIsInBeatdown
    /// </summary>
    public unsafe virtual void ForceIsInBeatdown()
    {
        if (__fn_ForceIsInBeatdown?.IsValid != true) __fn_ForceIsInBeatdown = this.FindFunction("ForceIsInBeatdown", true);
        var funcManaged = __fn_ForceIsInBeatdown;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetForceIsInBeatdown;
    /// <summary>
    /// Function: SetForceIsInBeatdown
    /// </summary>
    public unsafe override void SetForceIsInBeatdown(bool bBeatdown)
    {
        if (__name_SetForceIsInBeatdown.Index == 0) __name_SetForceIsInBeatdown = new("SetForceIsInBeatdown");
        var funcManaged = this.FindFunction(__name_SetForceIsInBeatdown, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bBeatdown, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DodgeStrike;
    /// <summary>
    /// Function: DodgeStrike
    /// </summary>
    public unsafe override void DodgeStrike(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class dmgType, bool bFar)
    {
        if (__name_DodgeStrike.Index == 0) __name_DodgeStrike = new("DodgeStrike");
        var funcManaged = this.FindFunction(__name_DodgeStrike, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFar, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanDodgeREC;
    /// <summary>
    /// Function: CanDodgeREC
    /// </summary>
    public unsafe override bool CanDodgeREC()
    {
        if (__name_CanDodgeREC.Index == 0) __name_CanDodgeREC = new("CanDodgeREC");
        var funcManaged = this.FindFunction(__name_CanDodgeREC, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_ResetPhysWalking;
    /// <summary>
    /// Function: ResetPhysWalking
    /// </summary>
    public unsafe virtual void ResetPhysWalking()
    {
        if (__fn_ResetPhysWalking?.IsValid != true) __fn_ResetPhysWalking = this.FindFunction("ResetPhysWalking", true);
        var funcManaged = __fn_ResetPhysWalking;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CleanupAfterFlashTeleport;
    /// <summary>
    /// Function: CleanupAfterFlashTeleport
    /// </summary>
    public unsafe override void CleanupAfterFlashTeleport()
    {
        if (__name_CleanupAfterFlashTeleport.Index == 0) __name_CleanupAfterFlashTeleport = new("CleanupAfterFlashTeleport");
        var funcManaged = this.FindFunction(__name_CleanupAfterFlashTeleport, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnFlashTeleportBack;
    /// <summary>
    /// Function: OnFlashTeleportBack
    /// </summary>
    public unsafe override void OnFlashTeleportBack()
    {
        if (__name_OnFlashTeleportBack.Index == 0) __name_OnFlashTeleportBack = new("OnFlashTeleportBack");
        var funcManaged = this.FindFunction(__name_OnFlashTeleportBack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnFlashTeleport;
    /// <summary>
    /// Function: OnFlashTeleport
    /// </summary>
    public unsafe override void OnFlashTeleport()
    {
        if (__name_OnFlashTeleport.Index == 0) __name_OnFlashTeleport = new("OnFlashTeleport");
        var funcManaged = this.FindFunction(__name_OnFlashTeleport, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PrepareForFlashTeleport;
    /// <summary>
    /// Function: PrepareForFlashTeleport
    /// </summary>
    public unsafe override void PrepareForFlashTeleport()
    {
        if (__name_PrepareForFlashTeleport.Index == 0) __name_PrepareForFlashTeleport = new("PrepareForFlashTeleport");
        var funcManaged = this.FindFunction(__name_PrepareForFlashTeleport, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnSpectral;
    /// <summary>
    /// Function: SpawnSpectral
    /// </summary>
    public unsafe override void SpawnSpectral()
    {
        if (__name_SpawnSpectral.Index == 0) __name_SpawnSpectral = new("SpawnSpectral");
        var funcManaged = this.FindFunction(__name_SpawnSpectral, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanRedirect;
    /// <summary>
    /// Function: CanRedirect
    /// </summary>
    public unsafe override bool CanRedirect()
    {
        if (__name_CanRedirect.Index == 0) __name_CanRedirect = new("CanRedirect");
        var funcManaged = this.FindFunction(__name_CanRedirect, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetSandMesh;
    /// <summary>
    /// Function: SetSandMesh
    /// </summary>
    public unsafe override void SetSandMesh()
    {
        if (__name_SetSandMesh.Index == 0) __name_SetSandMesh = new("SetSandMesh");
        var funcManaged = this.FindFunction(__name_SetSandMesh, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetDefaultMesh;
    /// <summary>
    /// Function: SetDefaultMesh
    /// </summary>
    public unsafe override void SetDefaultMesh(bool bPlayPfx = default)
    {
        if (__name_SetDefaultMesh.Index == 0) __name_SetDefaultMesh = new("SetDefaultMesh");
        var funcManaged = this.FindFunction(__name_SetDefaultMesh, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPlayPfx, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TryDisarmByMagneticBlast;
    /// <summary>
    /// Function: TryDisarmByMagneticBlast
    /// </summary>
    public unsafe override void TryDisarmByMagneticBlast(System.Numerics.Vector3 Impulse, BmSDK.BmGame.RPawnCombat Attacker, BmSDK.BmGame.RMagneticBlastReceiver Receiver, bool bSuccessfulDisarm)
    {
        if (__name_TryDisarmByMagneticBlast.Index == 0) __name_TryDisarmByMagneticBlast = new("TryDisarmByMagneticBlast");
        var funcManaged = this.FindFunction(__name_TryDisarmByMagneticBlast, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Impulse, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Receiver, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSuccessfulDisarm, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TripAnyGooMines;
    /// <summary>
    /// Function: TripAnyGooMines
    /// </summary>
    public unsafe override void TripAnyGooMines()
    {
        if (__name_TripAnyGooMines.Index == 0) __name_TripAnyGooMines = new("TripAnyGooMines");
        var funcManaged = this.FindFunction(__name_TripAnyGooMines, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnCombatMoveExit;
    /// <summary>
    /// Function: OnCombatMoveExit
    /// </summary>
    public unsafe override void OnCombatMoveExit()
    {
        if (__name_OnCombatMoveExit.Index == 0) __name_OnCombatMoveExit = new("OnCombatMoveExit");
        var funcManaged = this.FindFunction(__name_OnCombatMoveExit, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetBlockBreakerStunTime;
    /// <summary>
    /// Function: GetBlockBreakerStunTime
    /// </summary>
    public unsafe override float GetBlockBreakerStunTime()
    {
        if (__name_GetBlockBreakerStunTime.Index == 0) __name_GetBlockBreakerStunTime = new("GetBlockBreakerStunTime");
        var funcManaged = this.FindFunction(__name_GetBlockBreakerStunTime, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetRealRas;
    /// <summary>
    /// Function: SetRealRas
    /// </summary>
    public unsafe override void SetRealRas()
    {
        if (__name_SetRealRas.Index == 0) __name_SetRealRas = new("SetRealRas");
        var funcManaged = this.FindFunction(__name_SetRealRas, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnHitReaction;
    /// <summary>
    /// Function: SpawnHitReaction
    /// </summary>
    public unsafe override void SpawnHitReaction(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo, BmSDK.FName MovementStance)
    {
        if (__name_SpawnHitReaction.Index == 0) __name_SpawnHitReaction = new("SpawnHitReaction");
        var funcManaged = this.FindFunction(__name_SpawnHitReaction, false);
        byte* paramsPtr = stackalloc byte[256];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MovementStance, paramsPtr + 244);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CreateWeaponConfigUnarmed;
    /// <summary>
    /// Function: CreateWeaponConfigUnarmed
    /// </summary>
    public unsafe override BmSDK.BmGame.RWeaponConfig CreateWeaponConfigUnarmed(BmSDK.GameObject NewOwner)
    {
        if (__name_CreateWeaponConfigUnarmed.Index == 0) __name_CreateWeaponConfigUnarmed = new("CreateWeaponConfigUnarmed");
        var funcManaged = this.FindFunction(__name_CreateWeaponConfigUnarmed, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOwner, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_SetGoodAsDead;
    /// <summary>
    /// Function: SetGoodAsDead
    /// </summary>
    public unsafe override void SetGoodAsDead()
    {
        if (__name_SetGoodAsDead.Index == 0) __name_SetGoodAsDead = new("SetGoodAsDead");
        var funcManaged = this.FindFunction(__name_SetGoodAsDead, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TakeDamage;
    /// <summary>
    /// Function: TakeDamage
    /// </summary>
    public unsafe override void TakeDamage(int Damage, BmSDK.Engine.Controller InstigatedBy, System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 Momentum, BmSDK.Class DamageType, BmSDK.Engine.Actor.FTraceHitInfo HitInfo = default, BmSDK.Engine.Actor DamageCauser = default)
    {
        if (__name_TakeDamage.Index == 0) __name_TakeDamage = new("TakeDamage");
        var funcManaged = this.FindFunction(__name_TakeDamage, false);
        byte* paramsPtr = stackalloc byte[320];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InstigatedBy, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Momentum, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitInfo, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageCauser, paramsPtr + 72);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamagedBy;
    /// <summary>
    /// Function: DamagedBy
    /// </summary>
    public unsafe override BmSDK.BmGame.RPawnCombat.DamageResult DamagedBy(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo)
    {
        if (__name_DamagedBy.Index == 0) __name_DamagedBy = new("DamagedBy");
        var funcManaged = this.FindFunction(__name_DamagedBy, false);
        byte* paramsPtr = stackalloc byte[245];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.DamageResult>(paramsPtr + 244);
    }

    private static BmSDK.FName __name_SpawnFuryAttack;
    /// <summary>
    /// Function: SpawnFuryAttack
    /// </summary>
    public unsafe override void SpawnFuryAttack(bool bDoSmokeBomb = default)
    {
        if (__name_SpawnFuryAttack.Index == 0) __name_SpawnFuryAttack = new("SpawnFuryAttack");
        var funcManaged = this.FindFunction(__name_SpawnFuryAttack, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDoSmokeBomb, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnChopAttack;
    /// <summary>
    /// Function: SpawnChopAttack
    /// </summary>
    public unsafe override void SpawnChopAttack()
    {
        if (__name_SpawnChopAttack.Index == 0) __name_SpawnChopAttack = new("SpawnChopAttack");
        var funcManaged = this.FindFunction(__name_SpawnChopAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnChargeAttack;
    /// <summary>
    /// Function: SpawnChargeAttack
    /// </summary>
    public unsafe override void SpawnChargeAttack()
    {
        if (__name_SpawnChargeAttack.Index == 0) __name_SpawnChargeAttack = new("SpawnChargeAttack");
        var funcManaged = this.FindFunction(__name_SpawnChargeAttack, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnMoveDemonBlast;
    /// <summary>
    /// Function: SpawnMoveDemonBlast
    /// </summary>
    public unsafe override void SpawnMoveDemonBlast()
    {
        if (__name_SpawnMoveDemonBlast.Index == 0) __name_SpawnMoveDemonBlast = new("SpawnMoveDemonBlast");
        var funcManaged = this.FindFunction(__name_SpawnMoveDemonBlast, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BossCanTakeGooHit;
    /// <summary>
    /// Function: BossCanTakeGooHit
    /// </summary>
    public unsafe override bool BossCanTakeGooHit()
    {
        if (__name_BossCanTakeGooHit.Index == 0) __name_BossCanTakeGooHit = new("BossCanTakeGooHit");
        var funcManaged = this.FindFunction(__name_BossCanTakeGooHit, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DamageCollisionWith;
    /// <summary>
    /// Function: DamageCollisionWith
    /// </summary>
    public unsafe override void DamageCollisionWith(BmSDK.BmGame.RPawnCombat OtherPawn, System.Numerics.Vector3 DamageDir = default)
    {
        if (__name_DamageCollisionWith.Index == 0) __name_DamageCollisionWith = new("DamageCollisionWith");
        var funcManaged = this.FindFunction(__name_DamageCollisionWith, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OtherPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageDir, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CanDodgeAttack;
    /// <summary>
    /// Function: CanDodgeAttack
    /// </summary>
    public unsafe override bool CanDodgeAttack(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class dmgType, bool bFar)
    {
        if (__name_CanDodgeAttack.Index == 0) __name_CanDodgeAttack = new("CanDodgeAttack");
        var funcManaged = this.FindFunction(__name_CanDodgeAttack, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFar, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_OverrideHarpoonHit;
    /// <summary>
    /// Function: OverrideHarpoonHit
    /// </summary>
    public unsafe override bool OverrideHarpoonHit(BmSDK.BmGame.RPawnPlayer PlayerPawn)
    {
        if (__name_OverrideHarpoonHit.Index == 0) __name_OverrideHarpoonHit = new("OverrideHarpoonHit");
        var funcManaged = this.FindFunction(__name_OverrideHarpoonHit, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_IsVulnerableToStunStrike;
    /// <summary>
    /// Function: IsVulnerableToStunStrike
    /// </summary>
    public unsafe override bool IsVulnerableToStunStrike()
    {
        if (__name_IsVulnerableToStunStrike.Index == 0) __name_IsVulnerableToStunStrike = new("IsVulnerableToStunStrike");
        var funcManaged = this.FindFunction(__name_IsVulnerableToStunStrike, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsBoss;
    /// <summary>
    /// Function: IsBoss
    /// </summary>
    public unsafe override bool IsBoss()
    {
        if (__name_IsBoss.Index == 0) __name_IsBoss = new("IsBoss");
        var funcManaged = this.FindFunction(__name_IsBoss, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_HitByBatarang;
    /// <summary>
    /// Function: HitByBatarang
    /// </summary>
    public unsafe override BmSDK.BmGame.RPawnCombat.DamageResult HitByBatarang(int Damage, BmSDK.Engine.Controller InstigatedBy, System.Numerics.Vector3 HitLocation, System.Numerics.Vector3 Momentum, BmSDK.Class DamageType, BmSDK.Engine.Actor.FTraceHitInfo HitInfo = default, BmSDK.Engine.Actor DamageCauser = default)
    {
        if (__name_HitByBatarang.Index == 0) __name_HitByBatarang = new("HitByBatarang");
        var funcManaged = this.FindFunction(__name_HitByBatarang, false);
        byte* paramsPtr = stackalloc byte[77];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Damage, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(InstigatedBy, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Momentum, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 32);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitInfo, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageCauser, paramsPtr + 72);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.DamageResult>(paramsPtr + 76);
    }

    private static BmSDK.FName __name_CanBeHitInCombat;
    /// <summary>
    /// Function: CanBeHitInCombat
    /// </summary>
    public unsafe override bool CanBeHitInCombat(BmSDK.BmGame.RDamageType DamageType)
    {
        if (__name_CanBeHitInCombat.Index == 0) __name_CanBeHitInCombat = new("CanBeHitInCombat");
        var funcManaged = this.FindFunction(__name_CanBeHitInCombat, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_ShouldMagBlastLockOn;
    /// <summary>
    /// Function: ShouldMagBlastLockOn
    /// </summary>
    public unsafe override bool ShouldMagBlastLockOn()
    {
        if (__name_ShouldMagBlastLockOn.Index == 0) __name_ShouldMagBlastLockOn = new("ShouldMagBlastLockOn");
        var funcManaged = this.FindFunction(__name_ShouldMagBlastLockOn, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetTargetPriority;
    /// <summary>
    /// Function: GetTargetPriority
    /// </summary>
    public unsafe override float GetTargetPriority(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.Class dmgType)
    {
        if (__name_GetTargetPriority.Index == 0) __name_GetTargetPriority = new("GetTargetPriority");
        var funcManaged = this.FindFunction(__name_GetTargetPriority, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_IsBatarangable;
    /// <summary>
    /// Function: IsBatarangable
    /// </summary>
    public unsafe override bool IsBatarangable()
    {
        if (__name_IsBatarangable.Index == 0) __name_IsBatarangable = new("IsBatarangable");
        var funcManaged = this.FindFunction(__name_IsBatarangable, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ModifyDamageAmount;
    /// <summary>
    /// Function: ModifyDamageAmount
    /// </summary>
    public unsafe override void ModifyDamageAmount(BmSDK.Class dmgType, out float DmgAmount)
    {
        if (__name_ModifyDamageAmount.Index == 0) __name_ModifyDamageAmount = new("ModifyDamageAmount");
        var funcManaged = this.FindFunction(__name_ModifyDamageAmount, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DmgAmount = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        return;
    }

    private static BmSDK.FName __name_Defeated;
    /// <summary>
    /// Function: Defeated
    /// </summary>
    public unsafe virtual void Defeated()
    {
        if (__name_Defeated.Index == 0) __name_Defeated = new("Defeated");
        var funcManaged = this.FindFunction(__name_Defeated, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Destroyed;
    /// <summary>
    /// Function: Destroyed
    /// </summary>
    public unsafe override void Destroyed()
    {
        if (__name_Destroyed.Index == 0) __name_Destroyed = new("Destroyed");
        var funcManaged = this.FindFunction(__name_Destroyed, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Died;
    /// <summary>
    /// Function: Died
    /// </summary>
    public unsafe override bool Died(BmSDK.Engine.Controller Killer, BmSDK.Class DamageType, System.Numerics.Vector3 HitLocation)
    {
        if (__name_Died.Index == 0) __name_Died = new("Died");
        var funcManaged = this.FindFunction(__name_Died, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Killer, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLocation, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 20);
    }

    private static BmSDK.FName __name_CreateWeapon;
    /// <summary>
    /// Function: CreateWeapon
    /// </summary>
    public unsafe override BmSDK.BmGame.RBMWeapon CreateWeapon()
    {
        if (__name_CreateWeapon.Index == 0) __name_CreateWeapon = new("CreateWeapon");
        var funcManaged = this.FindFunction(__name_CreateWeapon, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMWeapon>(paramsPtr + 0);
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

    private static BmSDK.FName __name_IsRasHit;
    /// <summary>
    /// Function: IsRasHit
    /// </summary>
    public unsafe override bool IsRasHit()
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
    public unsafe override void HitSwordWall()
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
    public unsafe override void ShieldTurnToProtect()
    {
        if (__name_ShieldTurnToProtect.Index == 0) __name_ShieldTurnToProtect = new("ShieldTurnToProtect");
        var funcManaged = this.FindFunction(__name_ShieldTurnToProtect, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnFuryAttackWithSmokeBomb;
    /// <summary>
    /// Function: SpawnFuryAttackWithSmokeBomb
    /// </summary>
    public unsafe virtual void SpawnFuryAttackWithSmokeBomb()
    {
        if (__fn_SpawnFuryAttackWithSmokeBomb?.IsValid != true) __fn_SpawnFuryAttackWithSmokeBomb = this.FindFunction("SpawnFuryAttackWithSmokeBomb", true);
        var funcManaged = __fn_SpawnFuryAttackWithSmokeBomb;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetBatmanMovement;
    /// <summary>
    /// Function: GetBatmanMovement
    /// </summary>
    public unsafe override BmSDK.BmGame.RPawnBossRasBase.EBatmanMovement GetBatmanMovement()
    {
        if (__name_GetBatmanMovement.Index == 0) __name_GetBatmanMovement = new("GetBatmanMovement");
        var funcManaged = this.FindFunction(__name_GetBatmanMovement, false);
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase.EBatmanMovement>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OnFinishGettingUpFromRagdoll;
    /// <summary>
    /// Function: OnFinishGettingUpFromRagdoll
    /// </summary>
    public unsafe override void OnFinishGettingUpFromRagdoll()
    {
        if (__name_OnFinishGettingUpFromRagdoll.Index == 0) __name_OnFinishGettingUpFromRagdoll = new("OnFinishGettingUpFromRagdoll");
        var funcManaged = this.FindFunction(__name_OnFinishGettingUpFromRagdoll, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartClone;
    /// <summary>
    /// Function: StartClone
    /// </summary>
    public unsafe virtual void StartClone()
    {
        if (__fn_StartClone?.IsValid != true) __fn_StartClone = this.FindFunction("StartClone", true);
        var funcManaged = __fn_StartClone;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasNorMo;
    /// <summary>
    /// Function: RasNorMo
    /// </summary>
    public unsafe virtual void RasNorMo()
    {
        if (__fn_RasNorMo?.IsValid != true) __fn_RasNorMo = this.FindFunction("RasNorMo", true);
        var funcManaged = __fn_RasNorMo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasSlowMoLo;
    /// <summary>
    /// Function: RasSlowMoLo
    /// </summary>
    public unsafe virtual void RasSlowMoLo()
    {
        if (__fn_RasSlowMoLo?.IsValid != true) __fn_RasSlowMoLo = this.FindFunction("RasSlowMoLo", true);
        var funcManaged = __fn_RasSlowMoLo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasSlowMoMid;
    /// <summary>
    /// Function: RasSlowMoMid
    /// </summary>
    public unsafe virtual void RasSlowMoMid()
    {
        if (__fn_RasSlowMoMid?.IsValid != true) __fn_RasSlowMoMid = this.FindFunction("RasSlowMoMid", true);
        var funcManaged = __fn_RasSlowMoMid;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RasSlowMoHi;
    /// <summary>
    /// Function: RasSlowMoHi
    /// </summary>
    public unsafe virtual void RasSlowMoHi()
    {
        if (__fn_RasSlowMoHi?.IsValid != true) __fn_RasSlowMoHi = this.FindFunction("RasSlowMoHi", true);
        var funcManaged = __fn_RasSlowMoHi;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnClones;
    /// <summary>
    /// Function: SpawnClones
    /// </summary>
    public unsafe virtual void SpawnClones()
    {
        if (__fn_SpawnClones?.IsValid != true) __fn_SpawnClones = this.FindFunction("SpawnClones", true);
        var funcManaged = __fn_SpawnClones;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Hidden;
    /// <summary>
    /// Function: Hidden
    /// </summary>
    public unsafe override void Hidden()
    {
        if (__name_Hidden.Index == 0) __name_Hidden = new("Hidden");
        var funcManaged = this.FindFunction(__name_Hidden, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HeavyLand;
    /// <summary>
    /// Function: HeavyLand
    /// </summary>
    public unsafe virtual void HeavyLand()
    {
        if (__fn_HeavyLand?.IsValid != true) __fn_HeavyLand = this.FindFunction("HeavyLand", true);
        var funcManaged = __fn_HeavyLand;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryBranch;
    /// <summary>
    /// Function: TryBranch
    /// </summary>
    public unsafe virtual void TryBranch()
    {
        if (__fn_TryBranch?.IsValid != true) __fn_TryBranch = this.FindFunction("TryBranch", true);
        var funcManaged = __fn_TryBranch;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Sliced;
    /// <summary>
    /// Function: Sliced
    /// </summary>
    public unsafe virtual void Sliced()
    {
        if (__fn_Sliced?.IsValid != true) __fn_Sliced = this.FindFunction("Sliced", true);
        var funcManaged = __fn_Sliced;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Disappear;
    /// <summary>
    /// Function: Disappear
    /// </summary>
    public unsafe virtual void Disappear()
    {
        if (__fn_Disappear?.IsValid != true) __fn_Disappear = this.FindFunction("Disappear", true);
        var funcManaged = __fn_Disappear;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_RemoveSpectral;
    /// <summary>
    /// Function: RemoveSpectral
    /// </summary>
    public unsafe virtual void RemoveSpectral()
    {
        if (__fn_RemoveSpectral?.IsValid != true) __fn_RemoveSpectral = this.FindFunction("RemoveSpectral", true);
        var funcManaged = __fn_RemoveSpectral;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideToFuryAttack;
    /// <summary>
    /// Function: HideToFuryAttack
    /// </summary>
    public unsafe virtual void HideToFuryAttack()
    {
        if (__fn_HideToFuryAttack?.IsValid != true) __fn_HideToFuryAttack = this.FindFunction("HideToFuryAttack", true);
        var funcManaged = __fn_HideToFuryAttack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Drop;
    /// <summary>
    /// Function: Drop
    /// </summary>
    public unsafe override BmSDK.BmGame.RBMCombatThrownObject Drop()
    {
        if (__name_Drop.Index == 0) __name_Drop = new("Drop");
        var funcManaged = this.FindFunction(__name_Drop, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMCombatThrownObject>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_Disarm;
    /// <summary>
    /// Function: Disarm
    /// </summary>
    public unsafe override void Disarm()
    {
        if (__name_Disarm.Index == 0) __name_Disarm = new("Disarm");
        var funcManaged = this.FindFunction(__name_Disarm, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ActivateShield;
    /// <summary>
    /// Function: ActivateShield
    /// </summary>
    public unsafe override void ActivateShield(bool bMultiGaps)
    {
        if (__name_ActivateShield.Index == 0) __name_ActivateShield = new("ActivateShield");
        var funcManaged = this.FindFunction(__name_ActivateShield, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMultiGaps, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: Shield
    /// </summary>
    public unsafe BmSDK.BmScript.RShield_Ras Shield
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RShield_Ras>(Ptr + 3896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3896); }
    }

    /// <summary>
    /// FloatProperty: SwordRot
    /// </summary>
    public unsafe float SwordRot
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3900); }
    }

    /// <summary>
    /// FloatProperty: SwordOri
    /// </summary>
    public unsafe float SwordOri
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3904); }
    }

    /// <summary>
    /// FloatProperty: SwordScale
    /// </summary>
    public unsafe float SwordScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3908); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3908); }
    }

    /// <summary>
    /// ObjectProperty: AuraFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem AuraFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3912); }
    }

    /// <summary>
    /// ObjectProperty: ConstantSandTailFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem ConstantSandTailFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 3916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3916); }
    }

    /// <summary>
    /// ComponentProperty: AuraFXComp
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent AuraFXComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3920); }
    }

    /// <summary>
    /// ComponentProperty: ConstantSandTailFxComp
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent ConstantSandTailFxComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3924); }
    }

    /// <summary>
    /// ObjectProperty: PrecursorFxEmitter
    /// </summary>
    public unsafe BmSDK.BmGame.REmitter PrecursorFxEmitter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.REmitter>(Ptr + 3928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3928); }
    }

    /// <summary>
    /// ObjectProperty: SandFieldFxEmitter
    /// </summary>
    public unsafe BmSDK.BmGame.REmitter SandFieldFxEmitter
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.REmitter>(Ptr + 3932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3932); }
    }

    /// <summary>
    /// ArrayProperty: SandTrail
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.ParticleSystemComponent> SandTrail
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.ParticleSystemComponent>>(Ptr + 3936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3936); }
    }

    /// <summary>
    /// ArrayProperty: SandTrailBone
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.FName> SandTrailBone
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 3948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3948); }
    }

    /// <summary>
    /// BoolProperty: bForceBeatdown
    /// </summary>
    public unsafe bool bForceBeatdown
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3960); }
    }

    /// <summary>
    /// BoolProperty: bIsHideDone
    /// </summary>
    public unsafe bool bIsHideDone
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3960); }
    }

    /// <summary>
    /// BoolProperty: bGettingUpToMano
    /// </summary>
    public unsafe bool bGettingUpToMano
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3960); }
    }

    /// <summary>
    /// BoolProperty: bBeatdownKillPending
    /// </summary>
    public unsafe bool bBeatdownKillPending
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3960); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 3960); }
    }

    /// <summary>
    /// NameProperty: DoneHideFunc
    /// </summary>
    public unsafe BmSDK.FName DoneHideFunc
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 3964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3964); }
    }

    /// <summary>
    /// FloatProperty: DesintegrateVal
    /// </summary>
    public unsafe float DesintegrateVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3972); }
    }

    /// <summary>
    /// ObjectProperty: SandMaterialHead
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant SandMaterialHead
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3976); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3976); }
    }

    /// <summary>
    /// ObjectProperty: SandMaterialChest
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant SandMaterialChest
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3980); }
    }

    /// <summary>
    /// ObjectProperty: SandMaterialLegs
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant SandMaterialLegs
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3984); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3984); }
    }

    /// <summary>
    /// ObjectProperty: SandMaterialFins
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant SandMaterialFins
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 3988); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3988); }
    }

    /// <summary>
    /// ComponentProperty: SandMesh
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent SandMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 3992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3992); }
    }

    /// <summary>
    /// FloatProperty: FuryCamDistOffset
    /// </summary>
    public unsafe float FuryCamDistOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3996); }
    }

    /// <summary>
    /// FloatProperty: FuryCamSideOffset
    /// </summary>
    public unsafe float FuryCamSideOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4000); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4000); }
    }

    /// <summary>
    /// FloatProperty: FuryCamHeightOffset
    /// </summary>
    public unsafe float FuryCamHeightOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4004); }
    }

    /// <summary>
    /// FloatProperty: HideDuration
    /// </summary>
    public unsafe float HideDuration
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4008); }
    }

    /// <summary>
    /// IntProperty: LastChargeSpeech
    /// </summary>
    public unsafe int LastChargeSpeech
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4012); }
    }

    /// <summary>
    /// IntProperty: LastChopSpeech
    /// </summary>
    public unsafe int LastChopSpeech
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4016); }
    }

    /// <summary>
    /// IntProperty: LastHostageTaunt
    /// </summary>
    public unsafe int LastHostageTaunt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4020); }
    }
}
