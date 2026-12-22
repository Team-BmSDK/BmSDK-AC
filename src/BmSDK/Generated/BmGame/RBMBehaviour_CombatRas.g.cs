#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmGame;

/// <summary>
/// Class: RBMBehaviour_CombatRas<br/>
/// (size = 880)
/// (flags = 134226066)
/// </summary>
public partial class RBMBehaviour_CombatRas : BmSDK.BmGame.RBMBehaviour_CombatAI, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmGame.RBMBehaviour_CombatRas", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RBMBehaviour_CombatRas.
    /// </summary>
    public static RBMBehaviour_CombatRas DefaultObject => (RBMBehaviour_CombatRas)StaticClass().DefaultObject;

    internal RBMBehaviour_CombatRas() { }

    /// <summary>
    /// Constructs a new RBMBehaviour_CombatRas
    /// </summary>
    public RBMBehaviour_CombatRas(BmSDK.GameObject Outer, string Name = null, BmSDK.GameObject.EObjectFlags SetFlags = 0, RBMBehaviour_CombatRas Template = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => ConstructObjectInternal(StaticClass(), Outer, Name, SetFlags, Template)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RBMBehaviour_CombatRas(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RBMBehaviour_CombatRas>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_HitFinal;
    /// <summary>
    /// Function: HitFinal
    /// </summary>
    public unsafe virtual void HitFinal(out BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo)
    {
        if (__fn_HitFinal?.IsValid != true) __fn_HitFinal = this.FindFunction("HitFinal", true);
        var funcManaged = __fn_HitFinal;
        byte* paramsPtr = stackalloc byte[244];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DmgInfo = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnCombat.FDamageInfo>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateTaunt;
    /// <summary>
    /// Function: UpdateTaunt
    /// </summary>
    public unsafe virtual void UpdateTaunt(float DeltaTime)
    {
        if (__fn_UpdateTaunt?.IsValid != true) __fn_UpdateTaunt = this.FindFunction("UpdateTaunt", true);
        var funcManaged = __fn_UpdateTaunt;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ResetTimeTillTaunt;
    /// <summary>
    /// Function: ResetTimeTillTaunt
    /// </summary>
    public unsafe virtual void ResetTimeTillTaunt()
    {
        if (__fn_ResetTimeTillTaunt?.IsValid != true) __fn_ResetTimeTillTaunt = this.FindFunction("ResetTimeTillTaunt", true);
        var funcManaged = __fn_ResetTimeTillTaunt;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetRasLevitateLocation;
    /// <summary>
    /// Function: GetRasLevitateLocation
    /// </summary>
    public unsafe virtual System.Numerics.Vector3 GetRasLevitateLocation()
    {
        if (__fn_GetRasLevitateLocation?.IsValid != true) __fn_GetRasLevitateLocation = this.FindFunction("GetRasLevitateLocation", true);
        var funcManaged = __fn_GetRasLevitateLocation;
        byte* paramsPtr = stackalloc byte[36];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_StartAppear;
    /// <summary>
    /// Function: StartAppear
    /// </summary>
    public unsafe virtual void StartAppear()
    {
        if (__fn_StartAppear?.IsValid != true) __fn_StartAppear = this.FindFunction("StartAppear", true);
        var funcManaged = __fn_StartAppear;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BuildSwordCluster;
    /// <summary>
    /// Function: BuildSwordCluster
    /// </summary>
    public unsafe virtual void BuildSwordCluster(int NumBlades, System.Numerics.Vector3 SpawnPos, System.Numerics.Vector3 FenceVec, System.Numerics.Vector3 MoveDir)
    {
        if (__fn_BuildSwordCluster?.IsValid != true) __fn_BuildSwordCluster = this.FindFunction("BuildSwordCluster", true);
        var funcManaged = __fn_BuildSwordCluster;
        byte* paramsPtr = stackalloc byte[60];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NumBlades, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SpawnPos, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FenceVec, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MoveDir, paramsPtr + 28);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SelectSlot;
    /// <summary>
    /// Function: SelectSlot
    /// </summary>
    public unsafe virtual int SelectSlot(int Min, int Max, int Exclude)
    {
        if (__fn_SelectSlot?.IsValid != true) __fn_SelectSlot = this.FindFunction("SelectSlot", true);
        var funcManaged = __fn_SelectSlot;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Min, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Max, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Exclude, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<int>(paramsPtr + 12);
    }

    private static BmSDK.Function __fn_LaunchSwordCluster;
    /// <summary>
    /// Function: LaunchSwordCluster
    /// </summary>
    public unsafe virtual void LaunchSwordCluster()
    {
        if (__fn_LaunchSwordCluster?.IsValid != true) __fn_LaunchSwordCluster = this.FindFunction("LaunchSwordCluster", true);
        var funcManaged = __fn_LaunchSwordCluster;
        byte* paramsPtr = stackalloc byte[41];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateClusterLevel;
    /// <summary>
    /// Function: UpdateClusterLevel
    /// </summary>
    public unsafe virtual void UpdateClusterLevel()
    {
        if (__fn_UpdateClusterLevel?.IsValid != true) __fn_UpdateClusterLevel = this.FindFunction("UpdateClusterLevel", true);
        var funcManaged = __fn_UpdateClusterLevel;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetNextSwordAttackTime;
    /// <summary>
    /// Function: GetNextSwordAttackTime
    /// </summary>
    public unsafe virtual float GetNextSwordAttackTime()
    {
        if (__fn_GetNextSwordAttackTime?.IsValid != true) __fn_GetNextSwordAttackTime = this.FindFunction("GetNextSwordAttackTime", true);
        var funcManaged = __fn_GetNextSwordAttackTime;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_UpdateSwordAttack;
    /// <summary>
    /// Function: UpdateSwordAttack
    /// </summary>
    public unsafe virtual void UpdateSwordAttack(float DeltaTime)
    {
        if (__fn_UpdateSwordAttack?.IsValid != true) __fn_UpdateSwordAttack = this.FindFunction("UpdateSwordAttack", true);
        var funcManaged = __fn_UpdateSwordAttack;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AttackTargetPawn;
    /// <summary>
    /// Function: AttackTargetPawn
    /// </summary>
    public unsafe override bool AttackTargetPawn()
    {
        if (__name_AttackTargetPawn.Index == 0) __name_AttackTargetPawn = new("AttackTargetPawn");
        var funcManaged = this.FindFunction(__name_AttackTargetPawn, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_ShouldMagBlastLockOn;
    /// <summary>
    /// Function: ShouldMagBlastLockOn
    /// </summary>
    public unsafe virtual bool ShouldMagBlastLockOn()
    {
        if (__name_ShouldMagBlastLockOn.Index == 0) __name_ShouldMagBlastLockOn = new("ShouldMagBlastLockOn");
        var funcManaged = this.FindFunction(__name_ShouldMagBlastLockOn, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsBatarangable;
    /// <summary>
    /// Function: IsBatarangable
    /// </summary>
    public unsafe virtual bool IsBatarangable()
    {
        if (__name_IsBatarangable.Index == 0) __name_IsBatarangable = new("IsBatarangable");
        var funcManaged = this.FindFunction(__name_IsBatarangable, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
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

    private static BmSDK.FName __name_GotoCombatState;
    /// <summary>
    /// Function: GotoCombatState
    /// </summary>
    public unsafe override void GotoCombatState()
    {
        if (__name_GotoCombatState.Index == 0) __name_GotoCombatState = new("GotoCombatState");
        var funcManaged = this.FindFunction(__name_GotoCombatState, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_HasClearPathToCombat;
    /// <summary>
    /// Function: HasClearPathToCombat
    /// </summary>
    public unsafe override bool HasClearPathToCombat(bool bForceCheck = default, bool bDefaultValue = default, bool bForceCheckOnActualPosition = default)
    {
        if (__name_HasClearPathToCombat.Index == 0) __name_HasClearPathToCombat = new("HasClearPathToCombat");
        var funcManaged = this.FindFunction(__name_HasClearPathToCombat, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceCheck, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bDefaultValue, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceCheckOnActualPosition, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 12);
    }

    private static BmSDK.FName __name_CanRedirect;
    /// <summary>
    /// Function: CanRedirect
    /// </summary>
    public unsafe virtual bool CanRedirect()
    {
        if (__name_CanRedirect.Index == 0) __name_CanRedirect = new("CanRedirect");
        var funcManaged = this.FindFunction(__name_CanRedirect, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_DamagedBy;
    /// <summary>
    /// Function: DamagedBy
    /// </summary>
    public unsafe virtual bool DamagedBy(BmSDK.BmGame.RPawnCombat.FDamageInfo DmgInfo)
    {
        if (__name_DamagedBy.Index == 0) __name_DamagedBy = new("DamagedBy");
        var funcManaged = this.FindFunction(__name_DamagedBy, false);
        byte* paramsPtr = stackalloc byte[248];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DmgInfo, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 244);
    }

    private static BmSDK.Function __fn_ModifyDamageAmount;
    /// <summary>
    /// Function: ModifyDamageAmount
    /// </summary>
    public unsafe virtual void ModifyDamageAmount(BmSDK.Class dmgType, out float DmgAmount)
    {
        if (__fn_ModifyDamageAmount?.IsValid != true) __fn_ModifyDamageAmount = this.FindFunction("ModifyDamageAmount", true);
        var funcManaged = __fn_ModifyDamageAmount;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        DmgAmount = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
        return;
    }

    private static BmSDK.Function __fn_BossCanTakeGooHit;
    /// <summary>
    /// Function: BossCanTakeGooHit
    /// </summary>
    public unsafe virtual bool BossCanTakeGooHit()
    {
        if (__fn_BossCanTakeGooHit?.IsValid != true) __fn_BossCanTakeGooHit = this.FindFunction("BossCanTakeGooHit", true);
        var funcManaged = __fn_BossCanTakeGooHit;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_IsCurrentCombatant;
    /// <summary>
    /// Function: IsCurrentCombatant
    /// </summary>
    public unsafe override bool IsCurrentCombatant()
    {
        if (__name_IsCurrentCombatant.Index == 0) __name_IsCurrentCombatant = new("IsCurrentCombatant");
        var funcManaged = this.FindFunction(__name_IsCurrentCombatant, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetTargetPriority;
    /// <summary>
    /// Function: GetTargetPriority
    /// </summary>
    public unsafe virtual float GetTargetPriority(BmSDK.Class dmgType)
    {
        if (__name_GetTargetPriority.Index == 0) __name_GetTargetPriority = new("GetTargetPriority");
        var funcManaged = this.FindFunction(__name_GetTargetPriority, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(dmgType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_HitByBatarang;
    /// <summary>
    /// Function: HitByBatarang
    /// </summary>
    public unsafe virtual bool HitByBatarang()
    {
        if (__fn_HitByBatarang?.IsValid != true) __fn_HitByBatarang = this.FindFunction("HitByBatarang", true);
        var funcManaged = __fn_HitByBatarang;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_OverrideHarpoonHit;
    /// <summary>
    /// Function: OverrideHarpoonHit
    /// </summary>
    public unsafe virtual bool OverrideHarpoonHit(BmSDK.BmGame.RPawnPlayer PlayerPawn)
    {
        if (__fn_OverrideHarpoonHit?.IsValid != true) __fn_OverrideHarpoonHit = this.FindFunction("OverrideHarpoonHit", true);
        var funcManaged = __fn_OverrideHarpoonHit;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_OnActivate;
    /// <summary>
    /// Function: OnActivate
    /// </summary>
    public unsafe override void OnActivate()
    {
        if (__name_OnActivate.Index == 0) __name_OnActivate = new("OnActivate");
        var funcManaged = this.FindFunction(__name_OnActivate, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayTaunt;
    /// <summary>
    /// Function: PlayTaunt
    /// </summary>
    public unsafe virtual void PlayTaunt()
    {
        if (__name_PlayTaunt.Index == 0) __name_PlayTaunt = new("PlayTaunt");
        var funcManaged = this.FindFunction(__name_PlayTaunt, false);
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

    private static BmSDK.FName __name_CheckEndPhase;
    /// <summary>
    /// Function: CheckEndPhase
    /// </summary>
    public unsafe virtual void CheckEndPhase()
    {
        if (__name_CheckEndPhase.Index == 0) __name_CheckEndPhase = new("CheckEndPhase");
        var funcManaged = this.FindFunction(__name_CheckEndPhase, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_TryDisarmByMagneticBlast;
    /// <summary>
    /// Function: TryDisarmByMagneticBlast
    /// </summary>
    public unsafe virtual void TryDisarmByMagneticBlast(System.Numerics.Vector3 Impulse, BmSDK.BmGame.RPawnCombat Attacker, BmSDK.BmGame.RMagneticBlastReceiver Receiver, bool bSuccessfulDisarm)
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
    public unsafe virtual void SpawnSwordAttack()
    {
        if (__name_SpawnSwordAttack.Index == 0) __name_SpawnSwordAttack = new("SpawnSwordAttack");
        var funcManaged = this.FindFunction(__name_SpawnSwordAttack, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OnChargeAttackComplete;
    /// <summary>
    /// Function: OnChargeAttackComplete
    /// </summary>
    public unsafe virtual void OnChargeAttackComplete()
    {
        if (__name_OnChargeAttackComplete.Index == 0) __name_OnChargeAttackComplete = new("OnChargeAttackComplete");
        var funcManaged = this.FindFunction(__name_OnChargeAttackComplete, false);
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.FName __name_SpawnDemonBlast;
    /// <summary>
    /// Function: SpawnDemonBlast
    /// </summary>
    public unsafe virtual void SpawnDemonBlast()
    {
        if (__name_SpawnDemonBlast.Index == 0) __name_SpawnDemonBlast = new("SpawnDemonBlast");
        var funcManaged = this.FindFunction(__name_SpawnDemonBlast, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DamageCollisionWith;
    /// <summary>
    /// Function: DamageCollisionWith
    /// </summary>
    public unsafe virtual void DamageCollisionWith(BmSDK.BmGame.RPawnCombat OtherPawn)
    {
        if (__name_DamageCollisionWith.Index == 0) __name_DamageCollisionWith = new("DamageCollisionWith");
        var funcManaged = this.FindFunction(__name_DamageCollisionWith, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OtherPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Enum: ESwordClusterLevel
    /// </summary>
    public enum ESwordClusterLevel : byte
    {
        SCL_Easy = 0,
        SCL_Medium = 1,
        SCL_Hard = 2,
        SCL_MAX = 3,
    }

    /// <summary>
    /// FloatProperty: TimeInState
    /// </summary>
    public unsafe float TimeInState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 764); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 764); }
    }

    /// <summary>
    /// BoolProperty: bHintActive
    /// </summary>
    public unsafe bool bHintActive
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 768); }
    }

    /// <summary>
    /// BoolProperty: bExitedPoweredUpState
    /// </summary>
    public unsafe bool bExitedPoweredUpState
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 768); }
    }

    /// <summary>
    /// BoolProperty: bShouldDoRasAttack
    /// </summary>
    public unsafe bool bShouldDoRasAttack
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 768); }
    }

    /// <summary>
    /// BoolProperty: bSwordAttackOn
    /// </summary>
    public unsafe bool bSwordAttackOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 768); }
    }

    /// <summary>
    /// BoolProperty: bForceMiddleSwordCluster
    /// </summary>
    public unsafe bool bForceMiddleSwordCluster
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768) & 16) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 768); var newMask = value ? (currentMask | 16) : (currentMask & ~16); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 768); }
    }

    /// <summary>
    /// ObjectProperty: RasPawn
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnBossRasBase RasPawn
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase>(Ptr + 772); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 772); }
    }

    /// <summary>
    /// ObjectProperty: RasBossController
    /// </summary>
    public unsafe BmSDK.BmGame.RSeqAct_RasBossLogicBase RasBossController
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RSeqAct_RasBossLogicBase>(Ptr + 776); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 776); }
    }

    /// <summary>
    /// StructProperty: AnimId
    /// </summary>
    public unsafe ref BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId AnimId
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmGame.RAnimUtil_PosePlayer.FTransitionId>(Ptr + 780);

    /// <summary>
    /// FloatProperty: DemonBlastTimer
    /// </summary>
    public unsafe float DemonBlastTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 784); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 784); }
    }

    /// <summary>
    /// FloatProperty: LastDamageTime
    /// </summary>
    public unsafe float LastDamageTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 788); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 788); }
    }

    /// <summary>
    /// FloatProperty: ElectricDamageRange
    /// </summary>
    public unsafe float ElectricDamageRange
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 792); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 792); }
    }

    /// <summary>
    /// IntProperty: NumSuccessfulHits
    /// </summary>
    public unsafe int NumSuccessfulHits
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 796); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 796); }
    }

    /// <summary>
    /// ArrayProperty: AttackUsage
    /// </summary>
    public unsafe BmSDK.TArray<int> AttackUsage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<int>>(Ptr + 800); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 800); }
    }

    /// <summary>
    /// FloatProperty: StartManoTimer
    /// </summary>
    public unsafe float StartManoTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 812); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 812); }
    }

    /// <summary>
    /// FloatProperty: TillNextSwordAttack
    /// </summary>
    public unsafe float TillNextSwordAttack
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 816); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 816); }
    }

    /// <summary>
    /// FloatProperty: SwordAttackTimer
    /// </summary>
    public unsafe float SwordAttackTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 820); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 820); }
    }

    /// <summary>
    /// FloatProperty: SwordClusterOffset
    /// </summary>
    public unsafe float SwordClusterOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 824); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 824); }
    }

    /// <summary>
    /// FloatProperty: BladeOffset
    /// </summary>
    public unsafe float BladeOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 828); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 828); }
    }

    /// <summary>
    /// IntProperty: AttacksSinceChop
    /// </summary>
    public unsafe int AttacksSinceChop
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 832); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 832); }
    }

    /// <summary>
    /// FloatProperty: TimeTillBurstOut
    /// </summary>
    public unsafe float TimeTillBurstOut
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 836); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 836); }
    }

    /// <summary>
    /// FloatProperty: TimeTillSpawnSpectral
    /// </summary>
    public unsafe float TimeTillSpawnSpectral
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 840); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 840); }
    }

    /// <summary>
    /// FloatProperty: TimeTillSpawnShield
    /// </summary>
    public unsafe float TimeTillSpawnShield
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 844); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 844); }
    }

    /// <summary>
    /// FloatProperty: DamageAmountREC
    /// </summary>
    public unsafe float DamageAmountREC
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 848); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 848); }
    }

    /// <summary>
    /// FloatProperty: DamageAmountFreeze
    /// </summary>
    public unsafe float DamageAmountFreeze
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 852); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 852); }
    }

    /// <summary>
    /// FloatProperty: DamageTolerence
    /// </summary>
    public unsafe float DamageTolerence
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 856); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 856); }
    }

    /// <summary>
    /// FloatProperty: TimeTillTaunt
    /// </summary>
    public unsafe float TimeTillTaunt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 860); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 860); }
    }

    /// <summary>
    /// IntProperty: LastTaunt
    /// </summary>
    public unsafe int LastTaunt
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 864); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 864); }
    }

    /// <summary>
    /// FloatProperty: MaxDamageTolerence
    /// </summary>
    public unsafe float MaxDamageTolerence
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 868); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 868); }
    }

    /// <summary>
    /// ByteProperty: SwordClusterLevel
    /// </summary>
    public unsafe BmSDK.BmGame.RBMBehaviour_CombatRas.ESwordClusterLevel SwordClusterLevel
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMBehaviour_CombatRas.ESwordClusterLevel>(Ptr + 872); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 872); }
    }

    /// <summary>
    /// IntProperty: NumTimesHitGiantRas
    /// </summary>
    public unsafe int NumTimesHitGiantRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 876); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 876); }
    }
}
