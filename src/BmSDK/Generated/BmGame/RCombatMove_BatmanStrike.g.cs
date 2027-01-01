namespace BmSDK.BmGame;

public partial class RCombatMove_BatmanStrike : BmSDK.BmGame.RCombatMove_BatmanAttack, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RCombatMove_BatmanStrike", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RCombatMove_BatmanStrike.
    /// </summary>
    public static RCombatMove_BatmanStrike DefaultObject => (RCombatMove_BatmanStrike)StaticClass().DefaultObject;

    internal RCombatMove_BatmanStrike() { }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RCombatMove_BatmanStrike(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCombatMove_BatmanStrike>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CanForceSlowStrike;
    public unsafe virtual bool CanForceSlowStrike()
    {
        if (__name_CanForceSlowStrike.Index == 0) __name_CanForceSlowStrike = new("CanForceSlowStrike");
        var funcManaged = this.FindFunction(__name_CanForceSlowStrike, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanPerformWeaponDestroy;
    public unsafe override bool CanPerformWeaponDestroy()
    {
        if (__name_CanPerformWeaponDestroy.Index == 0) __name_CanPerformWeaponDestroy = new("CanPerformWeaponDestroy");
        var funcManaged = this.FindFunction(__name_CanPerformWeaponDestroy, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanPerformPrimaryGroupMove;
    public unsafe override bool CanPerformPrimaryGroupMove()
    {
        if (__name_CanPerformPrimaryGroupMove.Index == 0) __name_CanPerformPrimaryGroupMove = new("CanPerformPrimaryGroupMove");
        var funcManaged = this.FindFunction(__name_CanPerformPrimaryGroupMove, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanPerformTakedownWithStun;
    public unsafe override bool CanPerformTakedownWithStun()
    {
        if (__name_CanPerformTakedownWithStun.Index == 0) __name_CanPerformTakedownWithStun = new("CanPerformTakedownWithStun");
        var funcManaged = this.FindFunction(__name_CanPerformTakedownWithStun, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanPerformTakedownWithCounter;
    public unsafe override bool CanPerformTakedownWithCounter()
    {
        if (__name_CanPerformTakedownWithCounter.Index == 0) __name_CanPerformTakedownWithCounter = new("CanPerformTakedownWithCounter");
        var funcManaged = this.FindFunction(__name_CanPerformTakedownWithCounter, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ExitMove;
    public unsafe override void ExitMove()
    {
        if (__name_ExitMove.Index == 0) __name_ExitMove = new("ExitMove");
        var funcManaged = this.FindFunction(__name_ExitMove, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetHitReactionLocation;
    public unsafe override System.Numerics.Vector3 GetHitReactionLocation()
    {
        if (__name_GetHitReactionLocation.Index == 0) __name_GetHitReactionLocation = new("GetHitReactionLocation");
        var funcManaged = this.FindFunction(__name_GetHitReactionLocation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetHitReactionDirection;
    public unsafe override System.Numerics.Vector3 GetHitReactionDirection(BmSDK.BmGame.RPawnVillain HitPawn)
    {
        if (__name_GetHitReactionDirection.Index == 0) __name_GetHitReactionDirection = new("GetHitReactionDirection");
        var funcManaged = this.FindFunction(__name_GetHitReactionDirection, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_ShouldTrackTargetThisFrame;
    public unsafe virtual bool ShouldTrackTargetThisFrame()
    {
        if (__name_ShouldTrackTargetThisFrame.Index == 0) __name_ShouldTrackTargetThisFrame = new("ShouldTrackTargetThisFrame");
        var funcManaged = this.FindFunction(__name_ShouldTrackTargetThisFrame, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_PlayStrike;
    public unsafe virtual void PlayStrike(bool bQueue, bool bSimulated)
    {
        if (__name_PlayStrike.Index == 0) __name_PlayStrike = new("PlayStrike");
        var funcManaged = this.FindFunction(__name_PlayStrike, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bQueue, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSimulated, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayedQueuedStrikeAnimSimulated;
    public unsafe virtual void PlayedQueuedStrikeAnimSimulated(BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId QueuedAnimID)
    {
        if (__name_PlayedQueuedStrikeAnimSimulated.Index == 0) __name_PlayedQueuedStrikeAnimSimulated = new("PlayedQueuedStrikeAnimSimulated");
        var funcManaged = this.FindFunction(__name_PlayedQueuedStrikeAnimSimulated, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QueuedAnimID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayedQueuedStrikeAnim;
    public unsafe virtual void PlayedQueuedStrikeAnim(BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId QueuedAnimID)
    {
        if (__name_PlayedQueuedStrikeAnim.Index == 0) __name_PlayedQueuedStrikeAnim = new("PlayedQueuedStrikeAnim");
        var funcManaged = this.FindFunction(__name_PlayedQueuedStrikeAnim, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(QueuedAnimID, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetStrikeAnimSet;
    public unsafe virtual BmSDK.Engine.AnimSet GetStrikeAnimSet()
    {
        if (__name_GetStrikeAnimSet.Index == 0) __name_GetStrikeAnimSet = new("GetStrikeAnimSet");
        var funcManaged = this.FindFunction(__name_GetStrikeAnimSet, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_PreventedWalkingOverLedge;
    public unsafe override void PreventedWalkingOverLedge(BmSDK.BmGame.RPawnCombat PawnAtLedge)
    {
        if (__name_PreventedWalkingOverLedge.Index == 0) __name_PreventedWalkingOverLedge = new("PreventedWalkingOverLedge");
        var funcManaged = this.FindFunction(__name_PreventedWalkingOverLedge, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PawnAtLedge, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetStrikeDurationScale;
    public unsafe virtual float GetStrikeDurationScale()
    {
        if (__name_GetStrikeDurationScale.Index == 0) __name_GetStrikeDurationScale = new("GetStrikeDurationScale");
        var funcManaged = this.FindFunction(__name_GetStrikeDurationScale, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetStrikeTargetLocation;
    public unsafe virtual System.Numerics.Vector3 GetStrikeTargetLocation()
    {
        if (__name_GetStrikeTargetLocation.Index == 0) __name_GetStrikeTargetLocation = new("GetStrikeTargetLocation");
        var funcManaged = this.FindFunction(__name_GetStrikeTargetLocation, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopCapeAnim;
    public unsafe virtual void StopCapeAnim()
    {
        if (__fn_StopCapeAnim?.IsValid != true) __fn_StopCapeAnim = this.FindFunction("StopCapeAnim", true);
        var funcManaged = __fn_StopCapeAnim;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayCapeAnim;
    public unsafe virtual void PlayCapeAnim()
    {
        if (__name_PlayCapeAnim.Index == 0) __name_PlayCapeAnim = new("PlayCapeAnim");
        var funcManaged = this.FindFunction(__name_PlayCapeAnim, false);
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetTrailPS;
    public unsafe virtual BmSDK.Engine.ParticleSystem GetTrailPS()
    {
        if (__name_GetTrailPS.Index == 0) __name_GetTrailPS = new("GetTrailPS");
        var funcManaged = this.FindFunction(__name_GetTrailPS, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopTrail;
    public unsafe virtual void StopTrail()
    {
        if (__fn_StopTrail?.IsValid != true) __fn_StopTrail = this.FindFunction("StopTrail", true);
        var funcManaged = __fn_StopTrail;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartTrail;
    public unsafe virtual void StartTrail()
    {
        if (__fn_StartTrail?.IsValid != true) __fn_StartTrail = this.FindFunction("StartTrail", true);
        var funcManaged = __fn_StartTrail;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetImpactPS;
    public unsafe virtual BmSDK.Engine.ParticleSystem GetImpactPS(BmSDK.BmGame.RPawnCombat.DamageResult DmgResult, BmSDK.BmGame.RPawnCombat HitPawn)
    {
        if (__name_GetImpactPS.Index == 0) __name_GetImpactPS = new("GetImpactPS");
        var funcManaged = this.FindFunction(__name_GetImpactPS, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgResult, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPawn, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_SpawnHitParticles;
    public unsafe virtual void SpawnHitParticles(BmSDK.BmGame.RPawnCombat.DamageResult DmgResult, BmSDK.BmGame.RPawnCombat HitPawn)
    {
        if (__fn_SpawnHitParticles?.IsValid != true) __fn_SpawnHitParticles = this.FindFunction("SpawnHitParticles", true);
        var funcManaged = __fn_SpawnHitParticles;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgResult, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPawn, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayBlockedFX;
    public unsafe virtual void PlayBlockedFX()
    {
        if (__fn_PlayBlockedFX?.IsValid != true) __fn_PlayBlockedFX = this.FindFunction("PlayBlockedFX", true);
        var funcManaged = __fn_PlayBlockedFX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_PlayHitFX;
    public unsafe virtual void PlayHitFX(float FXScale)
    {
        if (__fn_PlayHitFX?.IsValid != true) __fn_PlayHitFX = this.FindFunction("PlayHitFX", true);
        var funcManaged = __fn_PlayHitFX;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FXScale, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ProcessDamageResult;
    public unsafe virtual void ProcessDamageResult(BmSDK.BmGame.RPawnCombat.DamageResult DmgResult, BmSDK.BmGame.RPawnCombat DamageReceiver)
    {
        if (__name_ProcessDamageResult.Index == 0) __name_ProcessDamageResult = new("ProcessDamageResult");
        var funcManaged = this.FindFunction(__name_ProcessDamageResult, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgResult, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DoHitPawnSimulated;
    public unsafe virtual void DoHitPawnSimulated(BmSDK.BmGame.RPawnCombat DamageReceiver, float DmgAmount)
    {
        if (__fn_DoHitPawnSimulated?.IsValid != true) __fn_DoHitPawnSimulated = this.FindFunction("DoHitPawnSimulated", true);
        var funcManaged = __fn_DoHitPawnSimulated;
        byte* paramsPtr = stackalloc byte[276];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgAmount, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DoHitPawn;
    public unsafe virtual void DoHitPawn(BmSDK.BmGame.RPawnCombat DamageReceiver)
    {
        if (__name_DoHitPawn.Index == 0) __name_DoHitPawn = new("DoHitPawn");
        var funcManaged = this.FindFunction(__name_DoHitPawn, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayImpactSound;
    public unsafe virtual void PlayImpactSound(BmSDK.BmGame.RPawnCombat DamageReceiver, BmSDK.BmGame.RPawnCombat.DamageResult DmgResult)
    {
        if (__name_PlayImpactSound.Index == 0) __name_PlayImpactSound = new("PlayImpactSound");
        var funcManaged = this.FindFunction(__name_PlayImpactSound, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgResult, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayFirstHitSound;
    public unsafe virtual void PlayFirstHitSound(BmSDK.BmGame.RPawnCombat DamageReceiver)
    {
        if (__name_PlayFirstHitSound.Index == 0) __name_PlayFirstHitSound = new("PlayFirstHitSound");
        var funcManaged = this.FindFunction(__name_PlayFirstHitSound, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamagePawn;
    public unsafe virtual BmSDK.BmGame.RPawnCombat.DamageResult DamagePawn(BmSDK.BmGame.RPawnCombat DamageReceiver)
    {
        if (__name_DamagePawn.Index == 0) __name_DamagePawn = new("DamagePawn");
        var funcManaged = this.FindFunction(__name_DamagePawn, false);
        byte* paramsPtr = stackalloc byte[264];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.DamageResult>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_SetDamageInfo;
    public unsafe virtual BmSDK.BmGame.RPawnCombat.FDamageInfo SetDamageInfo(BmSDK.BmGame.RPawnCombat DamageReceiver, float DmgAmount)
    {
        if (__name_SetDamageInfo.Index == 0) __name_SetDamageInfo = new("SetDamageInfo");
        var funcManaged = this.FindFunction(__name_SetDamageInfo, false);
        byte* paramsPtr = stackalloc byte[496];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgAmount, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.FDamageInfo>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_ShouldIncCombo;
    public unsafe virtual bool ShouldIncCombo(out int ComboIncrease, out int SpecialMoveCountIncrease)
    {
        if (__name_ShouldIncCombo.Index == 0) __name_ShouldIncCombo = new("ShouldIncCombo");
        var funcManaged = this.FindFunction(__name_ShouldIncCombo, false);
        byte* paramsPtr = stackalloc byte[16];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ComboIncrease);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ComboIncrease, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out SpecialMoveCountIncrease);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecialMoveCountIncrease, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ComboIncrease = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        SpecialMoveCountIncrease = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_GetComboIncrease;
    public unsafe virtual void GetComboIncrease(out int ComboIncrease, out int SpecialMoveCountIncrease)
    {
        if (__name_GetComboIncrease.Index == 0) __name_GetComboIncrease = new("GetComboIncrease");
        var funcManaged = this.FindFunction(__name_GetComboIncrease, false);
        byte* paramsPtr = stackalloc byte[8];
        System.Runtime.CompilerServices.Unsafe.SkipInit(out ComboIncrease);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ComboIncrease, paramsPtr + 0);
        System.Runtime.CompilerServices.Unsafe.SkipInit(out SpecialMoveCountIncrease);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpecialMoveCountIncrease, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        ComboIncrease = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
        SpecialMoveCountIncrease = BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_NotifyDeathCutsceneOfStrike;
    public unsafe virtual void NotifyDeathCutsceneOfStrike()
    {
        if (__fn_NotifyDeathCutsceneOfStrike?.IsValid != true) __fn_NotifyDeathCutsceneOfStrike = this.FindFunction("NotifyDeathCutsceneOfStrike", true);
        var funcManaged = __fn_NotifyDeathCutsceneOfStrike;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetDamageAmount;
    public unsafe virtual float GetDamageAmount(BmSDK.BmGame.RPawnCombat DamageReceiver)
    {
        if (__name_GetDamageAmount.Index == 0) __name_GetDamageAmount = new("GetDamageAmount");
        var funcManaged = this.FindFunction(__name_GetDamageAmount, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageReceiver, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_UpdateTargetAnimForFinalBlow;
    public unsafe virtual void UpdateTargetAnimForFinalBlow()
    {
        if (__fn_UpdateTargetAnimForFinalBlow?.IsValid != true) __fn_UpdateTargetAnimForFinalBlow = this.FindFunction("UpdateTargetAnimForFinalBlow", true);
        var funcManaged = __fn_UpdateTargetAnimForFinalBlow;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_UpdateSlowMo;
    public unsafe virtual void UpdateSlowMo(float DeltaTime)
    {
        if (__name_UpdateSlowMo.Index == 0) __name_UpdateSlowMo = new("UpdateSlowMo");
        var funcManaged = this.FindFunction(__name_UpdateSlowMo, false);
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetStartFinalBlowTime;
    public unsafe virtual float GetStartFinalBlowTime()
    {
        if (__fn_GetStartFinalBlowTime?.IsValid != true) __fn_GetStartFinalBlowTime = this.FindFunction("GetStartFinalBlowTime", true);
        var funcManaged = __fn_GetStartFinalBlowTime;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetEndSlowMoTime;
    public unsafe virtual float GetEndSlowMoTime()
    {
        if (__name_GetEndSlowMoTime.Index == 0) __name_GetEndSlowMoTime = new("GetEndSlowMoTime");
        var funcManaged = this.FindFunction(__name_GetEndSlowMoTime, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetStartSlowMoTime;
    public unsafe virtual float GetStartSlowMoTime()
    {
        if (__name_GetStartSlowMoTime.Index == 0) __name_GetStartSlowMoTime = new("GetStartSlowMoTime");
        var funcManaged = this.FindFunction(__name_GetStartSlowMoTime, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StopSlowMo;
    public unsafe virtual void StopSlowMo()
    {
        if (__fn_StopSlowMo?.IsValid != true) __fn_StopSlowMo = this.FindFunction("StopSlowMo", true);
        var funcManaged = __fn_StopSlowMo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldSlowMo;
    public unsafe virtual bool ShouldSlowMo()
    {
        if (__name_ShouldSlowMo.Index == 0) __name_ShouldSlowMo = new("ShouldSlowMo");
        var funcManaged = this.FindFunction(__name_ShouldSlowMo, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_IsSliding;
    public unsafe virtual bool IsSliding()
    {
        if (__fn_IsSliding?.IsValid != true) __fn_IsSliding = this.FindFunction("IsSliding", true);
        var funcManaged = __fn_IsSliding;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetHitImpactForce;
    public unsafe virtual System.Numerics.Vector3 GetHitImpactForce(BmSDK.BmGame.RPawnCombat HitPawn)
    {
        if (__fn_GetHitImpactForce?.IsValid != true) __fn_GetHitImpactForce = this.FindFunction("GetHitImpactForce", true);
        var funcManaged = __fn_GetHitImpactForce;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_GetDamageDirection;
    public unsafe virtual System.Numerics.Vector3 GetDamageDirection(BmSDK.BmGame.RPawnCombat HitPawn)
    {
        if (__name_GetDamageDirection.Index == 0) __name_GetDamageDirection = new("GetDamageDirection");
        var funcManaged = this.FindFunction(__name_GetDamageDirection, false);
        byte* paramsPtr = stackalloc byte[64];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_GetDamagePower;
    public unsafe virtual float GetDamagePower()
    {
        if (__name_GetDamagePower.Index == 0) __name_GetDamagePower = new("GetDamagePower");
        var funcManaged = this.FindFunction(__name_GetDamagePower, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetDamageCollisionProjection;
    public unsafe virtual System.Numerics.Vector3 GetDamageCollisionProjection()
    {
        if (__fn_GetDamageCollisionProjection?.IsValid != true) __fn_GetDamageCollisionProjection = this.FindFunction("GetDamageCollisionProjection", true);
        var funcManaged = __fn_GetDamageCollisionProjection;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetDamageCollisionRadius;
    public unsafe virtual float GetDamageCollisionRadius()
    {
        if (__fn_GetDamageCollisionRadius?.IsValid != true) __fn_GetDamageCollisionRadius = this.FindFunction("GetDamageCollisionRadius", true);
        var funcManaged = __fn_GetDamageCollisionRadius;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetHitBone;
    public unsafe virtual BmSDK.FName GetHitBone()
    {
        if (__fn_GetHitBone?.IsValid != true) __fn_GetHitBone = this.FindFunction("GetHitBone", true);
        var funcManaged = __fn_GetHitBone;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetDamageBone;
    public unsafe virtual BmSDK.FName GetDamageBone()
    {
        if (__fn_GetDamageBone?.IsValid != true) __fn_GetDamageBone = this.FindFunction("GetDamageBone", true);
        var funcManaged = __fn_GetDamageBone;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetImpactBoneEnum;
    public unsafe virtual BmSDK.BmGame.RPawnPlayerCombat.BoneNameList GetImpactBoneEnum()
    {
        if (__fn_GetImpactBoneEnum?.IsValid != true) __fn_GetImpactBoneEnum = this.FindFunction("GetImpactBoneEnum", true);
        var funcManaged = __fn_GetImpactBoneEnum;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayerCombat.BoneNameList>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetDamageBoneEnum;
    public unsafe virtual BmSDK.BmGame.RPawnPlayerCombat.BoneNameList GetDamageBoneEnum()
    {
        if (__fn_GetDamageBoneEnum?.IsValid != true) __fn_GetDamageBoneEnum = this.FindFunction("GetDamageBoneEnum", true);
        var funcManaged = __fn_GetDamageBoneEnum;
        byte* paramsPtr = stackalloc byte[1];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayerCombat.BoneNameList>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetValidTargetStrikeRange;
    public unsafe virtual BmSDK.BmGame.RPawnPlayerCombat.StrikeRange GetValidTargetStrikeRange()
    {
        if (__name_GetValidTargetStrikeRange.Index == 0) __name_GetValidTargetStrikeRange = new("GetValidTargetStrikeRange");
        var funcManaged = this.FindFunction(__name_GetValidTargetStrikeRange, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayerCombat.StrikeRange>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetStrikeAnim;
    public unsafe virtual BmSDK.FName GetStrikeAnim()
    {
        if (__name_GetStrikeAnim.Index == 0) __name_GetStrikeAnim = new("GetStrikeAnim");
        var funcManaged = this.FindFunction(__name_GetStrikeAnim, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_GetStrikeTimeUntilImpact;
    public unsafe virtual float GetStrikeTimeUntilImpact()
    {
        if (__fn_GetStrikeTimeUntilImpact?.IsValid != true) __fn_GetStrikeTimeUntilImpact = this.FindFunction("GetStrikeTimeUntilImpact", true);
        var funcManaged = __fn_GetStrikeTimeUntilImpact;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_CanBeStruckBy;
    public unsafe override bool CanBeStruckBy(BmSDK.BmGame.RPawnCombat Attacker, BmSDK.BmGame.RPawnCombat Defender)
    {
        if (__name_CanBeStruckBy.Index == 0) __name_CanBeStruckBy = new("CanBeStruckBy");
        var funcManaged = this.FindFunction(__name_CanBeStruckBy, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Attacker, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Defender, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_CanReceiveAttackFromPawn;
    public unsafe override bool CanReceiveAttackFromPawn(BmSDK.BmGame.RPawnCombat TestPawn, BmSDK.BmGame.RPawnCombat NewAttacker)
    {
        if (__name_CanReceiveAttackFromPawn.Index == 0) __name_CanReceiveAttackFromPawn = new("CanReceiveAttackFromPawn");
        var funcManaged = this.FindFunction(__name_CanReceiveAttackFromPawn, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestPawn, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewAttacker, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.FName __name_CanPerformNextComboMove;
    public unsafe override bool CanPerformNextComboMove(bool bSpecialMove = default, bool bStrike = default)
    {
        if (__name_CanPerformNextComboMove.Index == 0) __name_CanPerformNextComboMove = new("CanPerformNextComboMove");
        var funcManaged = this.FindFunction(__name_CanPerformNextComboMove, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bSpecialMove, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bStrike, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    private static BmSDK.Function __fn_DisallowEarlyExit;
    public unsafe virtual void DisallowEarlyExit()
    {
        if (__fn_DisallowEarlyExit?.IsValid != true) __fn_DisallowEarlyExit = this.FindFunction("DisallowEarlyExit", true);
        var funcManaged = __fn_DisallowEarlyExit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowEarlyExit;
    public unsafe virtual void AllowEarlyExit()
    {
        if (__fn_AllowEarlyExit?.IsValid != true) __fn_AllowEarlyExit = this.FindFunction("AllowEarlyExit", true);
        var funcManaged = __fn_AllowEarlyExit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllowMovementExit;
    public unsafe override void AllowMovementExit()
    {
        if (__name_AllowMovementExit.Index == 0) __name_AllowMovementExit = new("AllowMovementExit");
        var funcManaged = this.FindFunction(__name_AllowMovementExit, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_BotTryNextStrike;
    public unsafe virtual void BotTryNextStrike()
    {
        if (__name_BotTryNextStrike.Index == 0) __name_BotTryNextStrike = new("BotTryNextStrike");
        var funcManaged = this.FindFunction(__name_BotTryNextStrike, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AllowNextNonStrikeMove;
    public unsafe virtual void AllowNextNonStrikeMove()
    {
        if (__fn_AllowNextNonStrikeMove?.IsValid != true) __fn_AllowNextNonStrikeMove = this.FindFunction("AllowNextNonStrikeMove", true);
        var funcManaged = __fn_AllowNextNonStrikeMove;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AllowNextStrike;
    public unsafe override void AllowNextStrike()
    {
        if (__name_AllowNextStrike.Index == 0) __name_AllowNextStrike = new("AllowNextStrike");
        var funcManaged = this.FindFunction(__name_AllowNextStrike, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DisableMotionBlur;
    public unsafe virtual void DisableMotionBlur()
    {
        if (__name_DisableMotionBlur.Index == 0) __name_DisableMotionBlur = new("DisableMotionBlur");
        var funcManaged = this.FindFunction(__name_DisableMotionBlur, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_EnableMotionBlur;
    public unsafe virtual void EnableMotionBlur()
    {
        if (__name_EnableMotionBlur.Index == 0) __name_EnableMotionBlur = new("EnableMotionBlur");
        var funcManaged = this.FindFunction(__name_EnableMotionBlur, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DamageCollisionDeactivated;
    public unsafe virtual void DamageCollisionDeactivated()
    {
        if (__fn_DamageCollisionDeactivated?.IsValid != true) __fn_DamageCollisionDeactivated = this.FindFunction("DamageCollisionDeactivated", true);
        var funcManaged = __fn_DamageCollisionDeactivated;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ForceHitTarget;
    public unsafe virtual void ForceHitTarget()
    {
        if (__name_ForceHitTarget.Index == 0) __name_ForceHitTarget = new("ForceHitTarget");
        var funcManaged = this.FindFunction(__name_ForceHitTarget, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartPreImpact;
    public unsafe virtual void StartPreImpact()
    {
        if (__fn_StartPreImpact?.IsValid != true) __fn_StartPreImpact = this.FindFunction("StartPreImpact", true);
        var funcManaged = __fn_StartPreImpact;
        byte* paramsPtr = stackalloc byte[245];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartImpact;
    public unsafe virtual void StartImpact()
    {
        if (__fn_StartImpact?.IsValid != true) __fn_StartImpact = this.FindFunction("StartImpact", true);
        var funcManaged = __fn_StartImpact;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_StrikeContact;
    public unsafe override void StrikeContact(bool bPreStrike)
    {
        if (__name_StrikeContact.Index == 0) __name_StrikeContact = new("StrikeContact");
        var funcManaged = this.FindFunction(__name_StrikeContact, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPreStrike, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CombatAnimHit;
    public unsafe virtual void CombatAnimHit()
    {
        if (__fn_CombatAnimHit?.IsValid != true) __fn_CombatAnimHit = this.FindFunction("CombatAnimHit", true);
        var funcManaged = __fn_CombatAnimHit;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldStartFinalBlowCam;
    public unsafe virtual bool ShouldStartFinalBlowCam()
    {
        if (__name_ShouldStartFinalBlowCam.Index == 0) __name_ShouldStartFinalBlowCam = new("ShouldStartFinalBlowCam");
        var funcManaged = this.FindFunction(__name_ShouldStartFinalBlowCam, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DoCameraAssistance;
    public unsafe override bool DoCameraAssistance(float delayTime = default, bool bCheckTarget = default, System.Numerics.Vector3 TestOffset = default, BmSDK.BmGame.RGameInfo.CameraLookAtSpeed LookAtSpeed = default, BmSDK.Engine.Actor ForceTarget = default)
    {
        if (__name_DoCameraAssistance.Index == 0) __name_DoCameraAssistance = new("DoCameraAssistance");
        var funcManaged = this.FindFunction(__name_DoCameraAssistance, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(delayTime, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCheckTarget, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestOffset, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(LookAtSpeed, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceTarget, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 28);
    }

    private static BmSDK.Function __fn_HaveClearPathToTarget;
    public unsafe virtual bool HaveClearPathToTarget()
    {
        if (__fn_HaveClearPathToTarget?.IsValid != true) __fn_HaveClearPathToTarget = this.FindFunction("HaveClearPathToTarget", true);
        var funcManaged = __fn_HaveClearPathToTarget;
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GotoFirstState;
    public unsafe virtual void GotoFirstState()
    {
        if (__name_GotoFirstState.Index == 0) __name_GotoFirstState = new("GotoFirstState");
        var funcManaged = this.FindFunction(__name_GotoFirstState, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_NoTargetClearCombo;
    public unsafe virtual void NoTargetClearCombo()
    {
        if (__fn_NoTargetClearCombo?.IsValid != true) __fn_NoTargetClearCombo = this.FindFunction("NoTargetClearCombo", true);
        var funcManaged = __fn_NoTargetClearCombo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Initialise;
    public unsafe override void Initialise()
    {
        if (__name_Initialise.Index == 0) __name_Initialise = new("Initialise");
        var funcManaged = this.FindFunction(__name_Initialise, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ShouldSetEnvironmentalInfo;
    public unsafe virtual bool ShouldSetEnvironmentalInfo(BmSDK.BmGame.RPawnPlayerCombat.StrikeStrength Strength)
    {
        if (__name_ShouldSetEnvironmentalInfo.Index == 0) __name_ShouldSetEnvironmentalInfo = new("ShouldSetEnvironmentalInfo");
        var funcManaged = this.FindFunction(__name_ShouldSetEnvironmentalInfo, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Strength, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_PreFindStrikeInfo;
    public unsafe virtual void PreFindStrikeInfo()
    {
        if (__name_PreFindStrikeInfo.Index == 0) __name_PreFindStrikeInfo = new("PreFindStrikeInfo");
        var funcManaged = this.FindFunction(__name_PreFindStrikeInfo, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TryToFindTarget;
    public unsafe virtual void TryToFindTarget()
    {
        if (__name_TryToFindTarget.Index == 0) __name_TryToFindTarget = new("TryToFindTarget");
        var funcManaged = this.FindFunction(__name_TryToFindTarget, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetNoTargetDir;
    public unsafe virtual void SetNoTargetDir()
    {
        if (__name_SetNoTargetDir.Index == 0) __name_SetNoTargetDir = new("SetNoTargetDir");
        var funcManaged = this.FindFunction(__name_SetNoTargetDir, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Reset;
    public unsafe override void Reset()
    {
        if (__name_Reset.Index == 0) __name_Reset = new("Reset");
        var funcManaged = this.FindFunction(__name_Reset, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetEnvironmentInfo;
    public unsafe virtual void SetEnvironmentInfo()
    {
        if (__fn_SetEnvironmentInfo?.IsValid != true) __fn_SetEnvironmentInfo = this.FindFunction("SetEnvironmentInfo", true);
        var funcManaged = __fn_SetEnvironmentInfo;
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

    private static BmSDK.Function __fn_CanHitPawn;
    public unsafe virtual bool CanHitPawn(BmSDK.BmGame.RPawnCombat TargetPawn)
    {
        if (__fn_CanHitPawn?.IsValid != true) __fn_CanHitPawn = this.FindFunction("CanHitPawn", true);
        var funcManaged = __fn_CanHitPawn;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPawn, paramsPtr + 0);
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

    private static BmSDK.FName __name_SetStrikeInfo;
    public unsafe virtual int SetStrikeInfo()
    {
        if (__name_SetStrikeInfo.Index == 0) __name_SetStrikeInfo = new("SetStrikeInfo");
        var funcManaged = this.FindFunction(__name_SetStrikeInfo, false);
        byte* paramsPtr = stackalloc byte[4];
        var oldFlags = funcManaged.FunctionFlags;
        var oldNative = funcManaged.iNative;
        funcManaged.FunctionFlags &= ~BmSDK.Function.EFunctionFlags.FUNC_Native;
        funcManaged.FunctionFlags |= BmSDK.Function.EFunctionFlags.FUNC_Defined;
        funcManaged.iNative = 0;
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        funcManaged.iNative = oldNative;
        funcManaged.FunctionFlags = oldFlags;
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 0);
    }

    public unsafe BmSDK.Class StrikeDmgType
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(Ptr + 492); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 492); }
    }

    public unsafe ref System.Numerics.Vector3 TargetDir
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 496);

    public unsafe BmSDK.BmGame.RPawnVillain PrevTarget
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnVillain>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    public unsafe bool bTargetSet
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bQueuedStrike
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bDisallowEarlyExit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bIncreasedCombo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bCanBeStruck
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bCanStartNextNonStrikeMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 32) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 32) : (currentMask & ~32); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bSlowMo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 64) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 64) : (currentMask & ~64); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bFinalBlow
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 128) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 128) : (currentMask & ~128); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bSpawnFinalBlowCam
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 256) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 256) : (currentMask & ~256); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bFinalBlowSpawned
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 512) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 512) : (currentMask & ~512); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bSpawnFinalBlowNextFrame
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 1024) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 1024) : (currentMask & ~1024); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bOverrideTargetStrike
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 2048) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 2048) : (currentMask & ~2048); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bForceQuickStrike
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 4096) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 4096) : (currentMask & ~4096); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bForceSlowStrike
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 8192) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 8192) : (currentMask & ~8192); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bPreStrikeHit
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 16384) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 16384) : (currentMask & ~16384); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bNotifiedDeathCutscene
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 32768) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 32768) : (currentMask & ~32768); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bDoSlowMo
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 65536) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 65536) : (currentMask & ~65536); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bDoSlowMoSFX
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 131072) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 131072) : (currentMask & ~131072); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bBatmanIsInRelativeTransition
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 262144) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 262144) : (currentMask & ~262144); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bEnvMove
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 524288) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 524288) : (currentMask & ~524288); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe bool bCanShowTutorial
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512) & 1048576) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 512); var newMask = value ? (currentMask | 1048576) : (currentMask & ~1048576); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 512); }
    }

    public unsafe float SlowMoTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 516); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 516); }
    }

    public unsafe BmSDK.BmGame.RPawnCombat.TargetStrikeResponse TargetResponse
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.TargetStrikeResponse>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    public unsafe float StrikeDamageAmount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    public unsafe BmSDK.TArray<BmSDK.Engine.Actor> HitTargets
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.Actor>>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    public unsafe ref BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct ImpactScreenShake
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RBMScreenShakeModifier.FBMScreenShakeStruct>(Ptr + 540);

    public unsafe ref BmSDK.BmGame.RPawnPlayerCombat.FStrikeInfo StrikeInfo
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayerCombat.FStrikeInfo>(Ptr + 684);

    public unsafe ref BmSDK.BmGame.RPawnPlayerCombat.FStrikeInfo PrevStrikeInfo
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RPawnPlayerCombat.FStrikeInfo>(Ptr + 808);

    public unsafe float StrikeContactTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 932); }
    }

    public unsafe BmSDK.Engine.ParticleSystemComponent StrikeTrail
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 936); }
    }

    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId BatmanStrikeID
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 940);

    public unsafe BmSDK.Engine.AnimSequence StrikeAnimSequence
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSequence>(Ptr + 944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 944); }
    }

    public unsafe float StunRadius
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 948); }
    }

    public unsafe float ChapterNumber
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 952); }
    }

    public unsafe int ComboLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 956); }
    }

    public unsafe ref System.Numerics.Vector3 TargetHitReactionLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 960);

    public unsafe BmSDK.FName ForceStrikeByName
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(Ptr + 972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 972); }
    }

    public unsafe ref System.Numerics.Vector3 EnvMoveLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 980);

    public unsafe ref System.Numerics.Vector3 EnvMoveNormal
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 992);

    public unsafe int CapeStateChangeIndex
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1004); }
    }

    public unsafe int ThirdTimeSinceUseThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1008); }
    }

    public unsafe int SecondTimeSinceUseThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1012); }
    }

    public unsafe int FirstTimeSinceUseThresh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1016); }
    }

    public unsafe int ThirdTimeSinceUseScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1020); }
    }

    public unsafe int SecondTimeSinceUseScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1024); }
    }

    public unsafe int FirstTimeSinceUseScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1028); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1028); }
    }

    public unsafe int CorrectRangeScore
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 1032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 1032); }
    }
}
