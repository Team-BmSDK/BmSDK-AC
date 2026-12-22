#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnPlayerBatmanWithSword<br/>
/// (size = 6160)
/// (flags = 10486326)
/// </summary>
public partial class RPawnPlayerBatmanWithSword : BmSDK.BmScript.RPawnPlayerBm, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnPlayerBatmanWithSword", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnPlayerBatmanWithSword.
    /// </summary>
    public static RPawnPlayerBatmanWithSword DefaultObject => (RPawnPlayerBatmanWithSword)StaticClass().DefaultObject;

    internal RPawnPlayerBatmanWithSword() { }

    /// <summary>
    /// Constructs a new RPawnPlayerBatmanWithSword
    /// </summary>
    public RPawnPlayerBatmanWithSword(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnPlayerBatmanWithSword(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBatmanWithSword>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_SpawnWeaponDestroy;
    /// <summary>
    /// Function: SpawnWeaponDestroy
    /// </summary>
    public unsafe override void SpawnWeaponDestroy(BmSDK.BmGame.RPawnVillain TargetPawn)
    {
        if (__name_SpawnWeaponDestroy.Index == 0) __name_SpawnWeaponDestroy = new("SpawnWeaponDestroy");
        var funcManaged = this.FindFunction(__name_SpawnWeaponDestroy, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SpawnFailMove;
    /// <summary>
    /// Function: SpawnFailMove
    /// </summary>
    public unsafe override void SpawnFailMove(BmSDK.FName FailAnim, bool bCanBecomeThrow = default, bool bCanBecomeTakedown = default, bool bCanBecomeFloorTakedown = default, bool bCanBecomeWeaponDestroy = default, BmSDK.FName FailCapeState = default)
    {
        if (__name_SpawnFailMove.Index == 0) __name_SpawnFailMove = new("SpawnFailMove");
        var funcManaged = this.FindFunction(__name_SpawnFailMove, false);
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FailAnim, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanBecomeThrow, paramsPtr + 8);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanBecomeTakedown, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanBecomeFloorTakedown, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bCanBecomeWeaponDestroy, paramsPtr + 20);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FailCapeState, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetProjectileCounterClass;
    /// <summary>
    /// Function: GetProjectileCounterClass
    /// </summary>
    public unsafe override BmSDK.Class GetProjectileCounterClass()
    {
        if (__name_GetProjectileCounterClass.Index == 0) __name_GetProjectileCounterClass = new("GetProjectileCounterClass");
        var funcManaged = this.FindFunction(__name_GetProjectileCounterClass, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetFailMovementStance;
    /// <summary>
    /// Function: GetFailMovementStance
    /// </summary>
    public unsafe override BmSDK.FName GetFailMovementStance()
    {
        if (__name_GetFailMovementStance.Index == 0) __name_GetFailMovementStance = new("GetFailMovementStance");
        var funcManaged = this.FindFunction(__name_GetFailMovementStance, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetHitReactionMovementPose;
    /// <summary>
    /// Function: GetHitReactionMovementPose
    /// </summary>
    public unsafe override BmSDK.FName GetHitReactionMovementPose()
    {
        if (__name_GetHitReactionMovementPose.Index == 0) __name_GetHitReactionMovementPose = new("GetHitReactionMovementPose");
        var funcManaged = this.FindFunction(__name_GetHitReactionMovementPose, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetRedirectMovementPose;
    /// <summary>
    /// Function: GetRedirectMovementPose
    /// </summary>
    public unsafe override BmSDK.FName GetRedirectMovementPose()
    {
        if (__name_GetRedirectMovementPose.Index == 0) __name_GetRedirectMovementPose = new("GetRedirectMovementPose");
        var funcManaged = this.FindFunction(__name_GetRedirectMovementPose, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetEvadeMovementStance;
    /// <summary>
    /// Function: GetEvadeMovementStance
    /// </summary>
    public unsafe override BmSDK.FName GetEvadeMovementStance()
    {
        if (__name_GetEvadeMovementStance.Index == 0) __name_GetEvadeMovementStance = new("GetEvadeMovementStance");
        var funcManaged = this.FindFunction(__name_GetEvadeMovementStance, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpawnComboTakeDown;
    /// <summary>
    /// Function: SpawnComboTakeDown
    /// </summary>
    public unsafe override void SpawnComboTakeDown(BmSDK.BmGame.RPawnVillain TargetPawn)
    {
        if (__name_SpawnComboTakeDown.Index == 0) __name_SpawnComboTakeDown = new("SpawnComboTakeDown");
        var funcManaged = this.FindFunction(__name_SpawnComboTakeDown, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TargetPawn, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_Bump;
    /// <summary>
    /// Function: Bump
    /// </summary>
    public unsafe override void Bump(BmSDK.Engine.Actor Other, BmSDK.Engine.PrimitiveComponent OtherComp, System.Numerics.Vector3 HitNormal)
    {
        if (__name_Bump.Index == 0) __name_Bump = new("Bump");
        var funcManaged = this.FindFunction(__name_Bump, false);
        byte* paramsPtr = stackalloc byte[20];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Other, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OtherComp, paramsPtr + 4);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitNormal, paramsPtr + 8);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddMovementMovesToWeaponConfig;
    /// <summary>
    /// Function: AddMovementMovesToWeaponConfig
    /// </summary>
    public unsafe override void AddMovementMovesToWeaponConfig(BmSDK.BmGame.RWeaponConfig WeaponConfig)
    {
        if (__name_AddMovementMovesToWeaponConfig.Index == 0) __name_AddMovementMovesToWeaponConfig = new("AddMovementMovesToWeaponConfig");
        var funcManaged = this.FindFunction(__name_AddMovementMovesToWeaponConfig, false);
        byte* paramsPtr = stackalloc byte[464];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponConfig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_CreateUnarmedWeaponConfig;
    /// <summary>
    /// Function: CreateUnarmedWeaponConfig
    /// </summary>
    public unsafe override BmSDK.BmGame.RWeaponConfig CreateUnarmedWeaponConfig()
    {
        if (__name_CreateUnarmedWeaponConfig.Index == 0) __name_CreateUnarmedWeaponConfig = new("CreateUnarmedWeaponConfig");
        var funcManaged = this.FindFunction(__name_CreateUnarmedWeaponConfig, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CreateSwordWeaponConfig;
    /// <summary>
    /// Function: CreateSwordWeaponConfig
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RWeaponConfig CreateSwordWeaponConfig()
    {
        if (__fn_CreateSwordWeaponConfig?.IsValid != true) __fn_CreateSwordWeaponConfig = this.FindFunction("CreateSwordWeaponConfig", true);
        var funcManaged = __fn_CreateSwordWeaponConfig;
        byte* paramsPtr = stackalloc byte[1644];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_HideSword;
    /// <summary>
    /// Function: HideSword
    /// </summary>
    public unsafe virtual void HideSword()
    {
        if (__fn_HideSword?.IsValid != true) __fn_HideSword = this.FindFunction("HideSword", true);
        var funcManaged = __fn_HideSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ShowSword;
    /// <summary>
    /// Function: ShowSword
    /// </summary>
    public unsafe virtual void ShowSword()
    {
        if (__fn_ShowSword?.IsValid != true) __fn_ShowSword = this.FindFunction("ShowSword", true);
        var funcManaged = __fn_ShowSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeInitAttackMoveWeapons;
    /// <summary>
    /// Function: DeInitAttackMoveWeapons
    /// </summary>
    public unsafe override void DeInitAttackMoveWeapons()
    {
        if (__name_DeInitAttackMoveWeapons.Index == 0) __name_DeInitAttackMoveWeapons = new("DeInitAttackMoveWeapons");
        var funcManaged = this.FindFunction(__name_DeInitAttackMoveWeapons, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_InitAttackMoveWeapons;
    /// <summary>
    /// Function: InitAttackMoveWeapons
    /// </summary>
    public unsafe override void InitAttackMoveWeapons(bool bMirrored)
    {
        if (__name_InitAttackMoveWeapons.Index == 0) __name_InitAttackMoveWeapons = new("InitAttackMoveWeapons");
        var funcManaged = this.FindFunction(__name_InitAttackMoveWeapons, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bMirrored, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_NotifyGadgetEquip;
    /// <summary>
    /// Function: NotifyGadgetEquip
    /// </summary>
    public unsafe override void NotifyGadgetEquip(bool equip)
    {
        if (__name_NotifyGadgetEquip.Index == 0) __name_NotifyGadgetEquip = new("NotifyGadgetEquip");
        var funcManaged = this.FindFunction(__name_NotifyGadgetEquip, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(equip, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_OverrideChangeRunningModeStance;
    /// <summary>
    /// Function: OverrideChangeRunningModeStance
    /// </summary>
    public unsafe override bool OverrideChangeRunningModeStance()
    {
        if (__name_OverrideChangeRunningModeStance.Index == 0) __name_OverrideChangeRunningModeStance = new("OverrideChangeRunningModeStance");
        var funcManaged = this.FindFunction(__name_OverrideChangeRunningModeStance, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_OverrideChangeWalkingModeStance;
    /// <summary>
    /// Function: OverrideChangeWalkingModeStance
    /// </summary>
    public unsafe override bool OverrideChangeWalkingModeStance()
    {
        if (__name_OverrideChangeWalkingModeStance.Index == 0) __name_OverrideChangeWalkingModeStance = new("OverrideChangeWalkingModeStance");
        var funcManaged = this.FindFunction(__name_OverrideChangeWalkingModeStance, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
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

    private static BmSDK.FName __name_GetSlideEndMovementStance;
    /// <summary>
    /// Function: GetSlideEndMovementStance
    /// </summary>
    public unsafe override BmSDK.FName GetSlideEndMovementStance()
    {
        if (__name_GetSlideEndMovementStance.Index == 0) __name_GetSlideEndMovementStance = new("GetSlideEndMovementStance");
        var funcManaged = this.FindFunction(__name_GetSlideEndMovementStance, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetStrikeMovementStance;
    /// <summary>
    /// Function: GetStrikeMovementStance
    /// </summary>
    public unsafe override BmSDK.FName GetStrikeMovementStance()
    {
        if (__name_GetStrikeMovementStance.Index == 0) __name_GetStrikeMovementStance = new("GetStrikeMovementStance");
        var funcManaged = this.FindFunction(__name_GetStrikeMovementStance, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetQuickStrikeDamageType;
    /// <summary>
    /// Function: GetQuickStrikeDamageType
    /// </summary>
    public unsafe override BmSDK.Class GetQuickStrikeDamageType()
    {
        if (__name_GetQuickStrikeDamageType.Index == 0) __name_GetQuickStrikeDamageType = new("GetQuickStrikeDamageType");
        var funcManaged = this.FindFunction(__name_GetQuickStrikeDamageType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetQuickStrikeType;
    /// <summary>
    /// Function: GetQuickStrikeType
    /// </summary>
    public unsafe override BmSDK.Class GetQuickStrikeType()
    {
        if (__name_GetQuickStrikeType.Index == 0) __name_GetQuickStrikeType = new("GetQuickStrikeType");
        var funcManaged = this.FindFunction(__name_GetQuickStrikeType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetHeavyStrikeType;
    /// <summary>
    /// Function: GetHeavyStrikeType
    /// </summary>
    public unsafe override BmSDK.Class GetHeavyStrikeType()
    {
        if (__name_GetHeavyStrikeType.Index == 0) __name_GetHeavyStrikeType = new("GetHeavyStrikeType");
        var funcManaged = this.FindFunction(__name_GetHeavyStrikeType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetHeavyStrikeDamageType;
    /// <summary>
    /// Function: GetHeavyStrikeDamageType
    /// </summary>
    public unsafe override BmSDK.Class GetHeavyStrikeDamageType()
    {
        if (__name_GetHeavyStrikeDamageType.Index == 0) __name_GetHeavyStrikeDamageType = new("GetHeavyStrikeDamageType");
        var funcManaged = this.FindFunction(__name_GetHeavyStrikeDamageType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CounterHitClay;
    /// <summary>
    /// Function: CounterHitClay
    /// </summary>
    public unsafe virtual void CounterHitClay()
    {
        if (__fn_CounterHitClay?.IsValid != true) __fn_CounterHitClay = this.FindFunction("CounterHitClay", true);
        var funcManaged = __fn_CounterHitClay;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_EndSword;
    /// <summary>
    /// Function: EndSword
    /// </summary>
    public unsafe virtual void EndSword()
    {
        if (__fn_EndSword?.IsValid != true) __fn_EndSword = this.FindFunction("EndSword", true);
        var funcManaged = __fn_EndSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartSword;
    /// <summary>
    /// Function: StartSword
    /// </summary>
    public unsafe virtual void StartSword()
    {
        if (__fn_StartSword?.IsValid != true) __fn_StartSword = this.FindFunction("StartSword", true);
        var funcManaged = __fn_StartSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetCinematicModeMovementStance;
    /// <summary>
    /// Function: GetCinematicModeMovementStance
    /// </summary>
    public unsafe override BmSDK.FName GetCinematicModeMovementStance()
    {
        if (__name_GetCinematicModeMovementStance.Index == 0) __name_GetCinematicModeMovementStance = new("GetCinematicModeMovementStance");
        var funcManaged = this.FindFunction(__name_GetCinematicModeMovementStance, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.FName>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetRunningStrikeClass;
    /// <summary>
    /// Function: GetRunningStrikeClass
    /// </summary>
    public unsafe override BmSDK.Class GetRunningStrikeClass()
    {
        if (__name_GetRunningStrikeClass.Index == 0) __name_GetRunningStrikeClass = new("GetRunningStrikeClass");
        var funcManaged = this.FindFunction(__name_GetRunningStrikeClass, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetStunMove;
    /// <summary>
    /// Function: GetStunMove
    /// </summary>
    public unsafe override BmSDK.Class GetStunMove()
    {
        if (__name_GetStunMove.Index == 0) __name_GetStunMove = new("GetStunMove");
        var funcManaged = this.FindFunction(__name_GetStunMove, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SetIsValidCombatant;
    /// <summary>
    /// Function: SetIsValidCombatant
    /// </summary>
    public unsafe override void SetIsValidCombatant(bool bNewValue)
    {
        if (__name_SetIsValidCombatant.Index == 0) __name_SetIsValidCombatant = new("SetIsValidCombatant");
        var funcManaged = this.FindFunction(__name_SetIsValidCombatant, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bNewValue, paramsPtr + 0);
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

    private static BmSDK.FName __name_PlayDying;
    /// <summary>
    /// Function: PlayDying
    /// </summary>
    public unsafe override void PlayDying(BmSDK.Class DamageType, System.Numerics.Vector3 HitLoc)
    {
        if (__name_PlayDying.Index == 0) __name_PlayDying = new("PlayDying");
        var funcManaged = this.FindFunction(__name_PlayDying, false);
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(HitLoc, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForSwordHits;
    /// <summary>
    /// Function: CheckForSwordHits
    /// </summary>
    public unsafe virtual void CheckForSwordHits()
    {
        if (__fn_CheckForSwordHits?.IsValid != true) __fn_CheckForSwordHits = this.FindFunction("CheckForSwordHits", true);
        var funcManaged = __fn_CheckForSwordHits;
        byte* paramsPtr = stackalloc byte[44];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HurtDrone;
    /// <summary>
    /// Function: HurtDrone
    /// </summary>
    public unsafe virtual void HurtDrone(BmSDK.BmScript.RPawnVillainClayfaceDrone TestDrone)
    {
        if (__fn_HurtDrone?.IsValid != true) __fn_HurtDrone = this.FindFunction("HurtDrone", true);
        var funcManaged = __fn_HurtDrone;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(TestDrone, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_MultiHitRestart;
    /// <summary>
    /// Function: MultiHitRestart
    /// </summary>
    public unsafe virtual void MultiHitRestart()
    {
        if (__fn_MultiHitRestart?.IsValid != true) __fn_MultiHitRestart = this.FindFunction("MultiHitRestart", true);
        var funcManaged = __fn_MultiHitRestart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SliceClayface;
    /// <summary>
    /// Function: SliceClayface
    /// </summary>
    public unsafe virtual void SliceClayface()
    {
        if (__fn_SliceClayface?.IsValid != true) __fn_SliceClayface = this.FindFunction("SliceClayface", true);
        var funcManaged = __fn_SliceClayface;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PostBeginPlay;
    /// <summary>
    /// Function: PostBeginPlay
    /// </summary>
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GetSword;
    /// <summary>
    /// Function: GetSword
    /// </summary>
    public unsafe virtual void GetSword()
    {
        if (__fn_GetSword?.IsValid != true) __fn_GetSword = this.FindFunction("GetSword", true);
        var funcManaged = __fn_GetSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ForceGadgetUpdate;
    /// <summary>
    /// Function: ForceGadgetUpdate
    /// </summary>
    public unsafe virtual void ForceGadgetUpdate()
    {
        if (__fn_ForceGadgetUpdate?.IsValid != true) __fn_ForceGadgetUpdate = this.FindFunction("ForceGadgetUpdate", true);
        var funcManaged = __fn_ForceGadgetUpdate;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PossessedBy;
    /// <summary>
    /// Function: PossessedBy
    /// </summary>
    public unsafe override void PossessedBy(BmSDK.Engine.Controller C, bool bVehicleTransition)
    {
        if (__name_PossessedBy.Index == 0) __name_PossessedBy = new("PossessedBy");
        var funcManaged = this.FindFunction(__name_PossessedBy, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(C, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bVehicleTransition, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetPlayerConfig;
    /// <summary>
    /// Function: GetPlayerConfig
    /// </summary>
    public unsafe override BmSDK.BmGame.RAddContentPlayerCharacter GetPlayerConfig(out BmSDK.BmGame.RAddContentPlayerCharacterMesh MeshData)
    {
        if (__name_GetPlayerConfig.Index == 0) __name_GetPlayerConfig = new("GetPlayerConfig");
        var funcManaged = this.FindFunction(__name_GetPlayerConfig, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        MeshData = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAddContentPlayerCharacterMesh>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAddContentPlayerCharacter>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_CounterClass;
    /// <summary>
    /// Function: CounterClass
    /// </summary>
    public unsafe override BmSDK.Class CounterClass()
    {
        if (__name_CounterClass.Index == 0) __name_CounterClass = new("CounterClass");
        var funcManaged = this.FindFunction(__name_CounterClass, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    /// <summary>
    /// ComponentProperty: Sword
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent Sword
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 6124); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 6124); }
    }

    /// <summary>
    /// BoolProperty: bSwordOn
    /// </summary>
    public unsafe bool bSwordOn
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 6128) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 6128); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 6128); }
    }

    /// <summary>
    /// BoolProperty: UseSwordStance
    /// </summary>
    public unsafe bool UseSwordStance
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 6128) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 6128); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 6128); }
    }

    /// <summary>
    /// ObjectProperty: DamageProxy3
    /// </summary>
    public unsafe BmSDK.BmGame.RBMCombatDamageProxy DamageProxy3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RBMCombatDamageProxy>(Ptr + 6132); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 6132); }
    }

    /// <summary>
    /// ByteProperty: LastStrikeDir
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnPlayerCombat.StrikeDamageDirection LastStrikeDir
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnPlayerCombat.StrikeDamageDirection>(Ptr + 6136); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 6136); }
    }

    /// <summary>
    /// StructProperty: LastSwordPoint
    /// </summary>
    public unsafe ref System.Numerics.Vector3 LastSwordPoint
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 6140);

    /// <summary>
    /// IntProperty: SlicingClayfaceStage
    /// </summary>
    public unsafe int SlicingClayfaceStage
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 6152); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 6152); }
    }

    /// <summary>
    /// ObjectProperty: BatmanSwordWeapon
    /// </summary>
    public unsafe BmSDK.BmScript.RBMWeaponBatmanSword BatmanSwordWeapon
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMWeaponBatmanSword>(Ptr + 6156); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 6156); }
    }
}
