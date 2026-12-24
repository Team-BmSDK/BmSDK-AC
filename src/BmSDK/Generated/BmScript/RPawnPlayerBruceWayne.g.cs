namespace BmSDK.BmScript;

public partial class RPawnPlayerBruceWayne : BmSDK.BmGame.RPawnPlayer, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RPawnPlayerBruceWayne", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RPawnPlayerBruceWayne.
    /// </summary>
    public static RPawnPlayerBruceWayne DefaultObject => (RPawnPlayerBruceWayne)StaticClass().DefaultObject;

    internal RPawnPlayerBruceWayne() { }

    /// <summary>
    /// Constructs a new RPawnPlayerBruceWayne
    /// </summary>
    public RPawnPlayerBruceWayne(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RPawnPlayerBruceWayne(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RPawnPlayerBruceWayne>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_AddDefaultInventory;
    public unsafe override void AddDefaultInventory()
    {
        if (__name_AddDefaultInventory.Index == 0) __name_AddDefaultInventory = new("AddDefaultInventory");
        var funcManaged = this.FindFunction(__name_AddDefaultInventory, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_FakeUnarmedCombatThugRef;
    public unsafe virtual BmSDK.Engine.AnimSet FakeUnarmedCombatThugRef()
    {
        if (__fn_FakeUnarmedCombatThugRef?.IsValid != true) __fn_FakeUnarmedCombatThugRef = this.FindFunction("FakeUnarmedCombatThugRef", true);
        var funcManaged = __fn_FakeUnarmedCombatThugRef;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_FakeUnarmedCombatThugRefHolder;
    public unsafe virtual BmSDK.BmGame.RCharacterBioCue FakeUnarmedCombatThugRefHolder()
    {
        if (__fn_FakeUnarmedCombatThugRefHolder?.IsValid != true) __fn_FakeUnarmedCombatThugRefHolder = this.FindFunction("FakeUnarmedCombatThugRefHolder", true);
        var funcManaged = __fn_FakeUnarmedCombatThugRefHolder;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RCharacterBioCue>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_FindContactName;
    public unsafe override BmSDK.Engine.AkEvent FindContactName(BmSDK.BmGame.RAnimNotify_Footstep.EFoot Foot, BmSDK.BmGame.RAnimNotify_Footstep.EContactType Contact)
    {
        if (__name_FindContactName.Index == 0) __name_FindContactName = new("FindContactName");
        var funcManaged = this.FindFunction(__name_FindContactName, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Foot, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Contact, paramsPtr + 1);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AkEvent>(paramsPtr + 4);
    }

    private static BmSDK.Function __fn_ModifyExistingPoses;
    public unsafe virtual void ModifyExistingPoses(BmSDK.BmGame.RWeaponConfig WeaponConfig)
    {
        if (__fn_ModifyExistingPoses?.IsValid != true) __fn_ModifyExistingPoses = this.FindFunction("ModifyExistingPoses", true);
        var funcManaged = __fn_ModifyExistingPoses;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponConfig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetupWirePoses;
    public unsafe virtual void SetupWirePoses(BmSDK.BmGame.RPoseConfig PoseConfig)
    {
        if (__fn_SetupWirePoses?.IsValid != true) __fn_SetupWirePoses = this.FindFunction("SetupWirePoses", true);
        var funcManaged = __fn_SetupWirePoses;
        byte* paramsPtr = stackalloc byte[684];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PoseConfig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddResonatorMovesToWeaponConfig;
    public unsafe virtual void AddResonatorMovesToWeaponConfig(BmSDK.BmGame.RWeaponConfig WeaponConfig)
    {
        if (__fn_AddResonatorMovesToWeaponConfig?.IsValid != true) __fn_AddResonatorMovesToWeaponConfig = this.FindFunction("AddResonatorMovesToWeaponConfig", true);
        var funcManaged = __fn_AddResonatorMovesToWeaponConfig;
        byte* paramsPtr = stackalloc byte[960];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponConfig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_AddBatmanMovesToWeaponConfig;
    public unsafe virtual void AddBatmanMovesToWeaponConfig(BmSDK.BmGame.RWeaponConfig WeaponConfig)
    {
        if (__fn_AddBatmanMovesToWeaponConfig?.IsValid != true) __fn_AddBatmanMovesToWeaponConfig = this.FindFunction("AddBatmanMovesToWeaponConfig", true);
        var funcManaged = __fn_AddBatmanMovesToWeaponConfig;
        byte* paramsPtr = stackalloc byte[1028];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponConfig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_AddMovementMovesToWeaponConfig;
    public unsafe override void AddMovementMovesToWeaponConfig(BmSDK.BmGame.RWeaponConfig WeaponConfig)
    {
        if (__name_AddMovementMovesToWeaponConfig.Index == 0) __name_AddMovementMovesToWeaponConfig = new("AddMovementMovesToWeaponConfig");
        var funcManaged = this.FindFunction(__name_AddMovementMovesToWeaponConfig, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WeaponConfig, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_HideCuffs;
    public unsafe virtual void HideCuffs()
    {
        if (__fn_HideCuffs?.IsValid != true) __fn_HideCuffs = this.FindFunction("HideCuffs", true);
        var funcManaged = __fn_HideCuffs;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_BreakLegChains;
    public unsafe virtual void BreakLegChains()
    {
        if (__fn_BreakLegChains?.IsValid != true) __fn_BreakLegChains = this.FindFunction("BreakLegChains", true);
        var funcManaged = __fn_BreakLegChains;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_SetupCustomPhysics;
    public unsafe override void SetupCustomPhysics()
    {
        if (__name_SetupCustomPhysics.Index == 0) __name_SetupCustomPhysics = new("SetupCustomPhysics");
        var funcManaged = this.FindFunction(__name_SetupCustomPhysics, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_FindAndPlayOverrideDeathAnim;
    public unsafe override bool FindAndPlayOverrideDeathAnim(BmSDK.Class DamageType)
    {
        if (__name_FindAndPlayOverrideDeathAnim.Index == 0) __name_FindAndPlayOverrideDeathAnim = new("FindAndPlayOverrideDeathAnim");
        var funcManaged = this.FindFunction(__name_FindAndPlayOverrideDeathAnim, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DamageType, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_GetQuickStrikeType;
    public unsafe override BmSDK.Class GetQuickStrikeType()
    {
        if (__name_GetQuickStrikeType.Index == 0) __name_GetQuickStrikeType = new("GetQuickStrikeType");
        var funcManaged = this.FindFunction(__name_GetQuickStrikeType, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Class>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_EndCounterCam;
    public unsafe virtual void EndCounterCam()
    {
        if (__fn_EndCounterCam?.IsValid != true) __fn_EndCounterCam = this.FindFunction("EndCounterCam", true);
        var funcManaged = __fn_EndCounterCam;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SlowStart;
    public unsafe virtual void SlowStart()
    {
        if (__fn_SlowStart?.IsValid != true) __fn_SlowStart = this.FindFunction("SlowStart", true);
        var funcManaged = __fn_SlowStart;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_PlayHandbuffBreakCamera;
    public unsafe override void PlayHandbuffBreakCamera(System.Numerics.Vector3 Loc, BmSDK.Rotator Rot)
    {
        if (__name_PlayHandbuffBreakCamera.Index == 0) __name_PlayHandbuffBreakCamera = new("PlayHandbuffBreakCamera");
        var funcManaged = this.FindFunction(__name_PlayHandbuffBreakCamera, false);
        byte* paramsPtr = stackalloc byte[88];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Loc, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Rot, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SlowMoStopEvent;
    public unsafe virtual void SlowMoStopEvent()
    {
        if (__fn_SlowMoStopEvent?.IsValid != true) __fn_SlowMoStopEvent = this.FindFunction("SlowMoStopEvent", true);
        var funcManaged = __fn_SlowMoStopEvent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SlowMoStartEvent;
    public unsafe virtual void SlowMoStartEvent()
    {
        if (__fn_SlowMoStartEvent?.IsValid != true) __fn_SlowMoStartEvent = this.FindFunction("SlowMoStartEvent", true);
        var funcManaged = __fn_SlowMoStartEvent;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetAfterCombatAnimset;
    public unsafe override BmSDK.Engine.AnimSet GetAfterCombatAnimset()
    {
        if (__name_GetAfterCombatAnimset.Index == 0) __name_GetAfterCombatAnimset = new("GetAfterCombatAnimset");
        var funcManaged = this.FindFunction(__name_GetAfterCombatAnimset, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimSet>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SleavesUp;
    public unsafe virtual void SleavesUp(bool bOnOrOff)
    {
        if (__fn_SleavesUp?.IsValid != true) __fn_SleavesUp = this.FindFunction("SleavesUp", true);
        var funcManaged = __fn_SleavesUp;
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bOnOrOff, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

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

    private static BmSDK.FName __name_PostBeginPlay;
    public unsafe override void PostBeginPlay()
    {
        if (__name_PostBeginPlay.Index == 0) __name_PostBeginPlay = new("PostBeginPlay");
        var funcManaged = this.FindFunction(__name_PostBeginPlay, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent ChainsMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 5956); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 5956); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent BrokenChainsMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 5960); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 5960); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent HandCuffsMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 5964); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 5964); }
    }

    public unsafe BmSDK.Engine.SkeletalMeshComponent BrokenHandCuffsMesh
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 5968); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 5968); }
    }

    public unsafe int NumCuffStrikesSinceKO
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 5972); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 5972); }
    }

    public unsafe bool bCanTakeDamage
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 5976) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 5976); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 5976); }
    }

    public unsafe ref System.Numerics.Vector3 OldLocation
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 5980);

    public unsafe int TeleportCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 5992); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 5992); }
    }
}
