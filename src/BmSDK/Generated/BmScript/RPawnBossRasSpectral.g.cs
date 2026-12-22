#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RPawnBossRasSpectral<br/>
/// (size = 4044)
/// (flags = 10485814)
/// </summary>
public partial class RPawnBossRasSpectral : BmSDK.BmScript.RPawnBossRasScriptBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnBossRasSpectral", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnBossRasSpectral.
    /// </summary>
    public static RPawnBossRasSpectral DefaultObject => (RPawnBossRasSpectral)StaticClass().DefaultObject;

    internal RPawnBossRasSpectral() { }

    /// <summary>
    /// Constructs a new RPawnBossRasSpectral
    /// </summary>
    public RPawnBossRasSpectral(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnBossRasSpectral(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnBossRasSpectral>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_GetCombatAimingConfig;
    /// <summary>
    /// Function: GetCombatAimingConfig
    /// </summary>
    public unsafe override BmSDK.BmGame.RAimingConfig GetCombatAimingConfig()
    {
        if (__name_GetCombatAimingConfig.Index == 0) __name_GetCombatAimingConfig = new("GetCombatAimingConfig");
        var funcManaged = this.FindFunction(__name_GetCombatAimingConfig, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RAimingConfig>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_SpawnChopAttackBarrier;
    /// <summary>
    /// Function: SpawnChopAttackBarrier
    /// </summary>
    public unsafe override void SpawnChopAttackBarrier(System.Numerics.Vector3 SwordLoc, BmSDK.Rotator SwordRot)
    {
        if (__name_SpawnChopAttackBarrier.Index == 0) __name_SpawnChopAttackBarrier = new("SpawnChopAttackBarrier");
        var funcManaged = this.FindFunction(__name_SpawnChopAttackBarrier, false);
        byte* paramsPtr = stackalloc byte[28];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SwordLoc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SwordRot, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DeactivateWaistBlendFX;
    /// <summary>
    /// Function: DeactivateWaistBlendFX
    /// </summary>
    public unsafe override void DeactivateWaistBlendFX()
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
    public unsafe override void ActivateWaistBlendFX()
    {
        if (__name_ActivateWaistBlendFX.Index == 0) __name_ActivateWaistBlendFX = new("ActivateWaistBlendFX");
        var funcManaged = this.FindFunction(__name_ActivateWaistBlendFX, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearShurikans;
    /// <summary>
    /// Function: ClearShurikans
    /// </summary>
    public unsafe virtual void ClearShurikans()
    {
        if (__fn_ClearShurikans?.IsValid != true) __fn_ClearShurikans = this.FindFunction("ClearShurikans", true);
        var funcManaged = __fn_ClearShurikans;
        byte* paramsPtr = stackalloc byte[4];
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

    private static BmSDK.Function __fn_CreateSpectralWeaponConfig;
    /// <summary>
    /// Function: CreateSpectralWeaponConfig
    /// </summary>
    public unsafe virtual BmSDK.BmGame.RWeaponConfig CreateSpectralWeaponConfig(BmSDK.GameObject NewOwner)
    {
        if (__fn_CreateSpectralWeaponConfig?.IsValid != true) __fn_CreateSpectralWeaponConfig = this.FindFunction("CreateSpectralWeaponConfig", true);
        var funcManaged = __fn_CreateSpectralWeaponConfig;
        byte* paramsPtr = stackalloc byte[900];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(NewOwner, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RWeaponConfig>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_Holster;
    /// <summary>
    /// Function: Holster
    /// </summary>
    public unsafe virtual void Holster()
    {
        if (__fn_Holster?.IsValid != true) __fn_Holster = this.FindFunction("Holster", true);
        var funcManaged = __fn_Holster;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_GrabSword;
    /// <summary>
    /// Function: GrabSword
    /// </summary>
    public unsafe virtual void GrabSword()
    {
        if (__fn_GrabSword?.IsValid != true) __fn_GrabSword = this.FindFunction("GrabSword", true);
        var funcManaged = __fn_GrabSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetVisibilityFx;
    /// <summary>
    /// Function: SetVisibilityFx
    /// </summary>
    public unsafe virtual void SetVisibilityFx(float Param)
    {
        if (__fn_SetVisibilityFx?.IsValid != true) __fn_SetVisibilityFx = this.FindFunction("SetVisibilityFx", true);
        var funcManaged = __fn_SetVisibilityFx;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Param, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateVisibilityFx;
    /// <summary>
    /// Function: UpdateVisibilityFx
    /// </summary>
    public unsafe virtual void UpdateVisibilityFx(float DeltaTime)
    {
        if (__fn_UpdateVisibilityFx?.IsValid != true) __fn_UpdateVisibilityFx = this.FindFunction("UpdateVisibilityFx", true);
        var funcManaged = __fn_UpdateVisibilityFx;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartDisappear;
    /// <summary>
    /// Function: StartDisappear
    /// </summary>
    public unsafe virtual void StartDisappear()
    {
        if (__fn_StartDisappear?.IsValid != true) __fn_StartDisappear = this.FindFunction("StartDisappear", true);
        var funcManaged = __fn_StartDisappear;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateFacing;
    /// <summary>
    /// Function: UpdateFacing
    /// </summary>
    public unsafe virtual void UpdateFacing(float DeltaTime)
    {
        if (__fn_UpdateFacing?.IsValid != true) __fn_UpdateFacing = this.FindFunction("UpdateFacing", true);
        var funcManaged = __fn_UpdateFacing;
        byte* paramsPtr = stackalloc byte[40];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_OpenEyes;
    /// <summary>
    /// Function: OpenEyes
    /// </summary>
    public unsafe virtual void OpenEyes()
    {
        if (__fn_OpenEyes?.IsValid != true) __fn_OpenEyes = this.FindFunction("OpenEyes", true);
        var funcManaged = __fn_OpenEyes;
        byte* paramsPtr = stackalloc byte[0];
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

    private static BmSDK.Function __fn_TryDemonBlastAttack;
    /// <summary>
    /// Function: TryDemonBlastAttack
    /// </summary>
    public unsafe virtual void TryDemonBlastAttack()
    {
        if (__fn_TryDemonBlastAttack?.IsValid != true) __fn_TryDemonBlastAttack = this.FindFunction("TryDemonBlastAttack", true);
        var funcManaged = __fn_TryDemonBlastAttack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryChopAttack;
    /// <summary>
    /// Function: TryChopAttack
    /// </summary>
    public unsafe virtual void TryChopAttack()
    {
        if (__fn_TryChopAttack?.IsValid != true) __fn_TryChopAttack = this.FindFunction("TryChopAttack", true);
        var funcManaged = __fn_TryChopAttack;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ThrowSFX;
    /// <summary>
    /// Function: ThrowSFX
    /// </summary>
    public unsafe virtual void ThrowSFX()
    {
        if (__fn_ThrowSFX?.IsValid != true) __fn_ThrowSFX = this.FindFunction("ThrowSFX", true);
        var funcManaged = __fn_ThrowSFX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ChopSFX;
    /// <summary>
    /// Function: ChopSFX
    /// </summary>
    public unsafe virtual void ChopSFX()
    {
        if (__fn_ChopSFX?.IsValid != true) __fn_ChopSFX = this.FindFunction("ChopSFX", true);
        var funcManaged = __fn_ChopSFX;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwordLift;
    /// <summary>
    /// Function: SwordLift
    /// </summary>
    public unsafe virtual void SwordLift()
    {
        if (__fn_SwordLift?.IsValid != true) __fn_SwordLift = this.FindFunction("SwordLift", true);
        var funcManaged = __fn_SwordLift;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwordContact;
    /// <summary>
    /// Function: SwordContact
    /// </summary>
    public unsafe virtual void SwordContact()
    {
        if (__fn_SwordContact?.IsValid != true) __fn_SwordContact = this.FindFunction("SwordContact", true);
        var funcManaged = __fn_SwordContact;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReleaseShurikanRight;
    /// <summary>
    /// Function: ReleaseShurikanRight
    /// </summary>
    public unsafe virtual void ReleaseShurikanRight()
    {
        if (__fn_ReleaseShurikanRight?.IsValid != true) __fn_ReleaseShurikanRight = this.FindFunction("ReleaseShurikanRight", true);
        var funcManaged = __fn_ReleaseShurikanRight;
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnShurikanRight;
    /// <summary>
    /// Function: SpawnShurikanRight
    /// </summary>
    public unsafe virtual void SpawnShurikanRight()
    {
        if (__fn_SpawnShurikanRight?.IsValid != true) __fn_SpawnShurikanRight = this.FindFunction("SpawnShurikanRight", true);
        var funcManaged = __fn_SpawnShurikanRight;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ReleaseShurikanLeft;
    /// <summary>
    /// Function: ReleaseShurikanLeft
    /// </summary>
    public unsafe virtual void ReleaseShurikanLeft()
    {
        if (__fn_ReleaseShurikanLeft?.IsValid != true) __fn_ReleaseShurikanLeft = this.FindFunction("ReleaseShurikanLeft", true);
        var funcManaged = __fn_ReleaseShurikanLeft;
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SpawnShurikanLeft;
    /// <summary>
    /// Function: SpawnShurikanLeft
    /// </summary>
    public unsafe virtual void SpawnShurikanLeft()
    {
        if (__fn_SpawnShurikanLeft?.IsValid != true) __fn_SpawnShurikanLeft = this.FindFunction("SpawnShurikanLeft", true);
        var funcManaged = __fn_SpawnShurikanLeft;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryQueueNextThrow;
    /// <summary>
    /// Function: TryQueueNextThrow
    /// </summary>
    public unsafe virtual void TryQueueNextThrow()
    {
        if (__fn_TryQueueNextThrow?.IsValid != true) __fn_TryQueueNextThrow = this.FindFunction("TryQueueNextThrow", true);
        var funcManaged = __fn_TryQueueNextThrow;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetSwordRotation;
    /// <summary>
    /// Function: GetSwordRotation
    /// </summary>
    public unsafe override BmSDK.Rotator GetSwordRotation()
    {
        if (__name_GetSwordRotation.Index == 0) __name_GetSwordRotation = new("GetSwordRotation");
        var funcManaged = this.FindFunction(__name_GetSwordRotation, false);
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Rotator>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_GetSwordLocation;
    /// <summary>
    /// Function: GetSwordLocation
    /// </summary>
    public unsafe override System.Numerics.Vector3 GetSwordLocation()
    {
        if (__name_GetSwordLocation.Index == 0) __name_GetSwordLocation = new("GetSwordLocation");
        var funcManaged = this.FindFunction(__name_GetSwordLocation, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<System.Numerics.Vector3>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_CreateSword;
    /// <summary>
    /// Function: CreateSword
    /// </summary>
    public unsafe virtual void CreateSword()
    {
        if (__fn_CreateSword?.IsValid != true) __fn_CreateSword = this.FindFunction("CreateSword", true);
        var funcManaged = __fn_CreateSword;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetHealth;
    /// <summary>
    /// Function: SetHealth
    /// </summary>
    public unsafe override void SetHealth()
    {
        if (__name_SetHealth.Index == 0) __name_SetHealth = new("SetHealth");
        var funcManaged = this.FindFunction(__name_SetHealth, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// ObjectProperty: RealRas
    /// </summary>
    public unsafe BmSDK.BmGame.RPawnBossRasBase RealRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RPawnBossRasBase>(Ptr + 3896); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3896); }
    }

    /// <summary>
    /// IntProperty: CurrBlast
    /// </summary>
    public unsafe int CurrBlast
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 3900); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3900); }
    }

    /// <summary>
    /// ObjectProperty: Sword
    /// </summary>
    public unsafe BmSDK.BmScript.RBMWeaponRasSword Sword
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RBMWeaponRasSword>(Ptr + 3904); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3904); }
    }

    /// <summary>
    /// FloatProperty: MeshScale
    /// </summary>
    public unsafe float MeshScale
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3908); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3908); }
    }

    /// <summary>
    /// FloatProperty: MeshOffset
    /// </summary>
    public unsafe float MeshOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3912); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3912); }
    }

    /// <summary>
    /// FloatProperty: OffsetToRas
    /// </summary>
    public unsafe float OffsetToRas
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3916); }
    }

    /// <summary>
    /// FloatProperty: LeftShSpeed
    /// </summary>
    public unsafe float LeftShSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3920); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3920); }
    }

    /// <summary>
    /// FloatProperty: LeftShTurnSpeed
    /// </summary>
    public unsafe float LeftShTurnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3924); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3924); }
    }

    /// <summary>
    /// FloatProperty: LeftShThrowDirMod
    /// </summary>
    public unsafe float LeftShThrowDirMod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3928); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3928); }
    }

    /// <summary>
    /// FloatProperty: LeftShTargetLocMod
    /// </summary>
    public unsafe float LeftShTargetLocMod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3932); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3932); }
    }

    /// <summary>
    /// FloatProperty: RightShSpeed
    /// </summary>
    public unsafe float RightShSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3936); }
    }

    /// <summary>
    /// FloatProperty: RightShTurnSpeed
    /// </summary>
    public unsafe float RightShTurnSpeed
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3940); }
    }

    /// <summary>
    /// FloatProperty: RightShThrowDirMod
    /// </summary>
    public unsafe float RightShThrowDirMod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3944); }
    }

    /// <summary>
    /// FloatProperty: RightShTargetLocMod
    /// </summary>
    public unsafe float RightShTargetLocMod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3948); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3948); }
    }

    /// <summary>
    /// FloatProperty: ShLandOffset
    /// </summary>
    public unsafe float ShLandOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3952); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3952); }
    }

    /// <summary>
    /// FloatProperty: ShGroupTargetDistOffset
    /// </summary>
    public unsafe float ShGroupTargetDistOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3956); }
    }

    /// <summary>
    /// FloatProperty: ShGroupTargetLeftOffset
    /// </summary>
    public unsafe float ShGroupTargetLeftOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3960); }
    }

    /// <summary>
    /// FloatProperty: ShGroupTargetRightOffset
    /// </summary>
    public unsafe float ShGroupTargetRightOffset
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 3964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3964); }
    }

    /// <summary>
    /// ArrayProperty: AttachedShurikanLeftList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RRasDemonBlast> AttachedShurikanLeftList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RRasDemonBlast>>(Ptr + 3968); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3968); }
    }

    /// <summary>
    /// ArrayProperty: AttachedShurikanRightList
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.BmScript.RRasDemonBlast> AttachedShurikanRightList
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmScript.RRasDemonBlast>>(Ptr + 3980); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3980); }
    }

    /// <summary>
    /// ComponentProperty: WaistBlendFXComp
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent WaistBlendFXComp
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3992); }
    }

    /// <summary>
    /// ComponentProperty: EyeFxLeft
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent EyeFxLeft
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 3996); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 3996); }
    }

    /// <summary>
    /// ComponentProperty: EyeFxRight
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent EyeFxRight
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 4000); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4000); }
    }

    /// <summary>
    /// ObjectProperty: WaistBlendFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystem WaistBlendFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystem>(Ptr + 4004); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4004); }
    }

    /// <summary>
    /// FloatProperty: VisibilityVal
    /// </summary>
    public unsafe float VisibilityVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4008); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4008); }
    }

    /// <summary>
    /// FloatProperty: TargetVisibilityVal
    /// </summary>
    public unsafe float TargetVisibilityVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4012); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4012); }
    }

    /// <summary>
    /// ObjectProperty: MaterialHair
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant MaterialHair
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 4016); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4016); }
    }

    /// <summary>
    /// ObjectProperty: MaterialFace
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant MaterialFace
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 4020); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4020); }
    }

    /// <summary>
    /// ObjectProperty: MaterialBody
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant MaterialBody
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 4024); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4024); }
    }

    /// <summary>
    /// ObjectProperty: MaterialFins
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant MaterialFins
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 4028); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4028); }
    }

    /// <summary>
    /// ObjectProperty: MaterialTrousers
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant MaterialTrousers
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 4032); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4032); }
    }

    /// <summary>
    /// BoolProperty: bCreateMic
    /// </summary>
    public unsafe bool bCreateMic
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4036) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4036); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 4036); }
    }

    /// <summary>
    /// BoolProperty: bSwordInHand
    /// </summary>
    public unsafe bool bSwordInHand
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4036) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4036); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 4036); }
    }

    /// <summary>
    /// BoolProperty: bFadeDone
    /// </summary>
    public unsafe bool bFadeDone
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4036) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4036); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 4036); }
    }

    /// <summary>
    /// FloatProperty: LastYawDelta
    /// </summary>
    public unsafe float LastYawDelta
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4040); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4040); }
    }
}
