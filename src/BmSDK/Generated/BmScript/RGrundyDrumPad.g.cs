#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RGrundyDrumPad<br/>
/// (size = 764)
/// (flags = 8389138)
/// </summary>
public partial class RGrundyDrumPad : BmSDK.BmGame.RGrundyDrumPadBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RGrundyDrumPad", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RGrundyDrumPad.
    /// </summary>
    public static RGrundyDrumPad DefaultObject => (RGrundyDrumPad)StaticClass().DefaultObject;

    internal RGrundyDrumPad() { }

    /// <summary>
    /// Constructs a new RGrundyDrumPad
    /// </summary>
    public RGrundyDrumPad(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RGrundyDrumPad(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RGrundyDrumPad>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.Function __fn_SetInvestigateData;
    /// <summary>
    /// Function: SetInvestigateData
    /// </summary>
    public unsafe virtual void SetInvestigateData()
    {
        if (__fn_SetInvestigateData?.IsValid != true) __fn_SetInvestigateData = this.FindFunction("SetInvestigateData", true);
        var funcManaged = __fn_SetInvestigateData;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearInvestigateData;
    /// <summary>
    /// Function: ClearInvestigateData
    /// </summary>
    public unsafe virtual void ClearInvestigateData()
    {
        if (__fn_ClearInvestigateData?.IsValid != true) __fn_ClearInvestigateData = this.FindFunction("ClearInvestigateData", true);
        var funcManaged = __fn_ClearInvestigateData;
        byte* paramsPtr = stackalloc byte[8];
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

    private static BmSDK.Function __fn_UpdateGodRay;
    /// <summary>
    /// Function: UpdateGodRay
    /// </summary>
    public unsafe virtual void UpdateGodRay(float DeltaTime)
    {
        if (__fn_UpdateGodRay?.IsValid != true) __fn_UpdateGodRay = this.FindFunction("UpdateGodRay", true);
        var funcManaged = __fn_UpdateGodRay;
        byte* paramsPtr = stackalloc byte[32];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_UpdateAnim;
    /// <summary>
    /// Function: UpdateAnim
    /// </summary>
    public unsafe virtual void UpdateAnim()
    {
        if (__fn_UpdateAnim?.IsValid != true) __fn_UpdateAnim = this.FindFunction("UpdateAnim", true);
        var funcManaged = __fn_UpdateAnim;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_IsPlayingAnim;
    /// <summary>
    /// Function: IsPlayingAnim
    /// </summary>
    public unsafe virtual bool IsPlayingAnim()
    {
        if (__fn_IsPlayingAnim?.IsValid != true) __fn_IsPlayingAnim = this.FindFunction("IsPlayingAnim", true);
        var funcManaged = __fn_IsPlayingAnim;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_HitByExplosion;
    /// <summary>
    /// Function: HitByExplosion
    /// </summary>
    public unsafe override void HitByExplosion()
    {
        if (__name_HitByExplosion.Index == 0) __name_HitByExplosion = new("HitByExplosion");
        var funcManaged = this.FindFunction(__name_HitByExplosion, false);
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_LidShouldBeOpen;
    /// <summary>
    /// Function: LidShouldBeOpen
    /// </summary>
    public unsafe virtual bool LidShouldBeOpen()
    {
        if (__fn_LidShouldBeOpen?.IsValid != true) __fn_LidShouldBeOpen = this.FindFunction("LidShouldBeOpen", true);
        var funcManaged = __fn_LidShouldBeOpen;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_SwitchToCurrentDamageState;
    /// <summary>
    /// Function: SwitchToCurrentDamageState
    /// </summary>
    public unsafe virtual void SwitchToCurrentDamageState()
    {
        if (__fn_SwitchToCurrentDamageState?.IsValid != true) __fn_SwitchToCurrentDamageState = this.FindFunction("SwitchToCurrentDamageState", true);
        var funcManaged = __fn_SwitchToCurrentDamageState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToNextDamageState;
    /// <summary>
    /// Function: SwitchToNextDamageState
    /// </summary>
    public unsafe virtual void SwitchToNextDamageState()
    {
        if (__fn_SwitchToNextDamageState?.IsValid != true) __fn_SwitchToNextDamageState = this.FindFunction("SwitchToNextDamageState", true);
        var funcManaged = __fn_SwitchToNextDamageState;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SwitchToDamageState;
    /// <summary>
    /// Function: SwitchToDamageState
    /// </summary>
    public unsafe virtual void SwitchToDamageState(int stateNum)
    {
        if (__fn_SwitchToDamageState?.IsValid != true) __fn_SwitchToDamageState = this.FindFunction("SwitchToDamageState", true);
        var funcManaged = __fn_SwitchToDamageState;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(stateNum, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetLightState;
    /// <summary>
    /// Function: SetLightState
    /// </summary>
    public unsafe virtual void SetLightState(BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates newLightState, bool ForceChange = default)
    {
        if (__fn_SetLightState?.IsValid != true) __fn_SetLightState = this.FindFunction("SetLightState", true);
        var funcManaged = __fn_SetLightState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(newLightState, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(ForceChange, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetBlownUp;
    /// <summary>
    /// Function: SetBlownUp
    /// </summary>
    public unsafe virtual void SetBlownUp(bool isBlownUp, bool playExplodeFX)
    {
        if (__fn_SetBlownUp?.IsValid != true) __fn_SetBlownUp = this.FindFunction("SetBlownUp", true);
        var funcManaged = __fn_SetBlownUp;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(isBlownUp, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(playExplodeFX, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_SetSmokeState;
    /// <summary>
    /// Function: SetSmokeState
    /// </summary>
    public unsafe virtual void SetSmokeState(bool bEnabled)
    {
        if (__fn_SetSmokeState?.IsValid != true) __fn_SetSmokeState = this.FindFunction("SetSmokeState", true);
        var funcManaged = __fn_SetSmokeState;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEnabled, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_Initialise;
    /// <summary>
    /// Function: Initialise
    /// </summary>
    public unsafe virtual void Initialise(BmSDK.BmScript.RPawnBossGrundy Grund)
    {
        if (__fn_Initialise?.IsValid != true) __fn_Initialise = this.FindFunction("Initialise", true);
        var funcManaged = __fn_Initialise;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Grund, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    /// <summary>
    /// Struct: FdamageStateAnimNamesSet
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 12)]
    public partial record struct FdamageStateAnimNamesSet
    {
        /// <summary>
        /// ArrayProperty: AnimNames
        /// </summary>
        public unsafe BmSDK.TArray<BmSDK.FName> AnimNames
        {
            get { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.FName>>(Ptr + 0); }; }
            set { fixed (void* thisPtr = &this) { IntPtr Ptr = (IntPtr)thisPtr; BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 0); }; }
        }
    }

    /// <summary>
    /// Enum: eDrumPadAnims
    /// </summary>
    public enum eDrumPadAnims : byte
    {
        eDPA_Closed_Idle = 0,
        eDPA_Open = 1,
        eDPA_Open_Idle = 2,
        eDPA_Close = 3,
        eDPA_MAX = 4,
    }

    /// <summary>
    /// Enum: eDrumPadLightStates
    /// </summary>
    public enum eDrumPadLightStates : byte
    {
        eDPLS_Idle = 0,
        eDPLS_Charging = 1,
        eDPLS_Firing = 2,
        eDPLS_BlownUp = 3,
        eDPLS_MAX = 4,
    }

    /// <summary>
    /// ObjectProperty: Grundy
    /// </summary>
    public unsafe BmSDK.BmScript.RPawnBossGrundy Grundy
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RPawnBossGrundy>(Ptr + 508); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 508); }
    }

    /// <summary>
    /// FloatProperty: previousGlowVal
    /// </summary>
    public unsafe float previousGlowVal
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 512); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 512); }
    }

    /// <summary>
    /// BoolProperty: bPreviouslyBlownUp
    /// </summary>
    public unsafe bool bPreviouslyBlownUp
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 516); }
    }

    /// <summary>
    /// BoolProperty: bBlownUp
    /// </summary>
    public unsafe bool bBlownUp
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516) & 2) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516); var newMask = value ? (currentMask | 2) : (currentMask & ~2); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 516); }
    }

    /// <summary>
    /// BoolProperty: bPlayingTransitionAnim
    /// </summary>
    public unsafe bool bPlayingTransitionAnim
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516) & 4) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516); var newMask = value ? (currentMask | 4) : (currentMask & ~4); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 516); }
    }

    /// <summary>
    /// BoolProperty: bLidOpen
    /// </summary>
    public unsafe bool bLidOpen
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516) & 8) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 516); var newMask = value ? (currentMask | 8) : (currentMask & ~8); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 516); }
    }

    /// <summary>
    /// IntProperty: padGroup
    /// </summary>
    public unsafe int padGroup
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 520); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 520); }
    }

    /// <summary>
    /// ObjectProperty: Light
    /// </summary>
    public unsafe BmSDK.Engine.PointLightToggleable Light
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.PointLightToggleable>(Ptr + 524); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 524); }
    }

    /// <summary>
    /// ObjectProperty: GodRay
    /// </summary>
    public unsafe BmSDK.Engine.StaticMeshActor GodRay
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.StaticMeshActor>(Ptr + 528); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 528); }
    }

    /// <summary>
    /// ArrayProperty: godRayMaterialConstants
    /// </summary>
    public unsafe BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant> godRayMaterialConstants
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.Engine.MaterialInstanceConstant>>(Ptr + 532); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 532); }
    }

    /// <summary>
    /// InlineArray{StructProperty}: LightColours
    /// </summary>
    public InlineArray<BmSDK.GameObject.FLinearColor> LightColours => new(4, Ptr + 544, 16, this);

    /// <summary>
    /// StructProperty: LightColours
    /// </summary>
    public unsafe ref BmSDK.GameObject.FLinearColor LightColours_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FLinearColor>(Ptr + 544);
    /// <summary>
    /// StructProperty: LightColours
    /// </summary>
    public unsafe ref BmSDK.GameObject.FLinearColor LightColours_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FLinearColor>(Ptr + 560);
    /// <summary>
    /// StructProperty: LightColours
    /// </summary>
    public unsafe ref BmSDK.GameObject.FLinearColor LightColours_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FLinearColor>(Ptr + 576);
    /// <summary>
    /// StructProperty: LightColours
    /// </summary>
    public unsafe ref BmSDK.GameObject.FLinearColor LightColours_3
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FLinearColor>(Ptr + 592);

    /// <summary>
    /// StructProperty: currentLightColour
    /// </summary>
    public unsafe ref BmSDK.GameObject.FLinearColor currentLightColour
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.GameObject.FLinearColor>(Ptr + 608);

    /// <summary>
    /// InlineArray{FloatProperty}: ballGlowValues
    /// </summary>
    public InlineArray<float> ballGlowValues => new(4, Ptr + 624, 4, this);

    /// <summary>
    /// FloatProperty: ballGlowValues
    /// </summary>
    public unsafe float ballGlowValues_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 624); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 624); }
    }
    /// <summary>
    /// FloatProperty: ballGlowValues
    /// </summary>
    public unsafe float ballGlowValues_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 628); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 628); }
    }
    /// <summary>
    /// FloatProperty: ballGlowValues
    /// </summary>
    public unsafe float ballGlowValues_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 632); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 632); }
    }
    /// <summary>
    /// FloatProperty: ballGlowValues
    /// </summary>
    public unsafe float ballGlowValues_3
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 636); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 636); }
    }

    /// <summary>
    /// FloatProperty: godRayFadeTime
    /// </summary>
    public unsafe float godRayFadeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 640); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 640); }
    }

    /// <summary>
    /// IntProperty: currentDamageState
    /// </summary>
    public unsafe int currentDamageState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 644); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 644); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: damageStateMeshes
    /// </summary>
    public InlineArray<BmSDK.Engine.SkeletalMeshComponent> damageStateMeshes => new(3, Ptr + 648, 4, this);

    /// <summary>
    /// ComponentProperty: damageStateMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent damageStateMeshes_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 648); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 648); }
    }
    /// <summary>
    /// ComponentProperty: damageStateMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent damageStateMeshes_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 652); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 652); }
    }
    /// <summary>
    /// ComponentProperty: damageStateMeshes
    /// </summary>
    public unsafe BmSDK.Engine.SkeletalMeshComponent damageStateMeshes_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.SkeletalMeshComponent>(Ptr + 656); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 656); }
    }

    /// <summary>
    /// InlineArray{ObjectProperty}: damageStateUnderMeshes
    /// </summary>
    public InlineArray<BmSDK.BmGame.RStaticMeshToggleable> damageStateUnderMeshes => new(2, Ptr + 660, 4, this);

    /// <summary>
    /// ObjectProperty: damageStateUnderMeshes
    /// </summary>
    public unsafe BmSDK.BmGame.RStaticMeshToggleable damageStateUnderMeshes_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RStaticMeshToggleable>(Ptr + 660); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 660); }
    }
    /// <summary>
    /// ObjectProperty: damageStateUnderMeshes
    /// </summary>
    public unsafe BmSDK.BmGame.RStaticMeshToggleable damageStateUnderMeshes_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RStaticMeshToggleable>(Ptr + 664); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 664); }
    }

    /// <summary>
    /// InlineArray{StructProperty}: damageStateAnimNames
    /// </summary>
    public InlineArray<BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet> damageStateAnimNames => new(3, Ptr + 668, 12, this);

    /// <summary>
    /// StructProperty: damageStateAnimNames
    /// </summary>
    public unsafe ref BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet damageStateAnimNames_0
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet>(Ptr + 668);
    /// <summary>
    /// StructProperty: damageStateAnimNames
    /// </summary>
    public unsafe ref BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet damageStateAnimNames_1
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet>(Ptr + 680);
    /// <summary>
    /// StructProperty: damageStateAnimNames
    /// </summary>
    public unsafe ref BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet damageStateAnimNames_2
        => ref BmSDK.Framework.MarshalUtil.AsRef<BmSDK.BmScript.RGrundyDrumPad.FdamageStateAnimNamesSet>(Ptr + 692);

    /// <summary>
    /// ObjectProperty: AnimNode
    /// </summary>
    public unsafe BmSDK.Engine.AnimNodeSequence AnimNode
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.AnimNodeSequence>(Ptr + 704); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 704); }
    }

    /// <summary>
    /// ComponentProperty: beamLightFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent beamLightFX
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 708); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 708); }
    }

    /// <summary>
    /// InlineArray{ComponentProperty}: SmokeFX
    /// </summary>
    public InlineArray<BmSDK.Engine.ParticleSystemComponent> SmokeFX => new(3, Ptr + 712, 4, this);

    /// <summary>
    /// ComponentProperty: SmokeFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent SmokeFX_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 712); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 712); }
    }
    /// <summary>
    /// ComponentProperty: SmokeFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent SmokeFX_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 716); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 716); }
    }
    /// <summary>
    /// ComponentProperty: SmokeFX
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent SmokeFX_2
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 720); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 720); }
    }

    /// <summary>
    /// ObjectProperty: underPadSparks
    /// </summary>
    public unsafe BmSDK.Engine.Emitter underPadSparks
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.Emitter>(Ptr + 724); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 724); }
    }

    /// <summary>
    /// ByteProperty: lightState
    /// </summary>
    public unsafe BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates lightState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates>(Ptr + 728); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 728); }
    }

    /// <summary>
    /// ByteProperty: prevLightState
    /// </summary>
    public unsafe BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates prevLightState
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RGrundyDrumPad.eDrumPadLightStates>(Ptr + 729); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 729); }
    }

    /// <summary>
    /// FloatProperty: stateChangeTime
    /// </summary>
    public unsafe float stateChangeTime
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 732); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 732); }
    }

    /// <summary>
    /// ComponentProperty: ExplodeFx
    /// </summary>
    public unsafe BmSDK.Engine.ParticleSystemComponent ExplodeFx
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.ParticleSystemComponent>(Ptr + 736); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 736); }
    }

    /// <summary>
    /// InlineArray{ObjectProperty}: ballMaterials
    /// </summary>
    public InlineArray<BmSDK.Engine.MaterialInstanceConstant> ballMaterials => new(2, Ptr + 740, 4, this);

    /// <summary>
    /// ObjectProperty: ballMaterials
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant ballMaterials_0
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 740); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 740); }
    }
    /// <summary>
    /// ObjectProperty: ballMaterials
    /// </summary>
    public unsafe BmSDK.Engine.MaterialInstanceConstant ballMaterials_1
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.Engine.MaterialInstanceConstant>(Ptr + 744); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 744); }
    }

    /// <summary>
    /// FloatProperty: godRayPulseAlpha
    /// </summary>
    public unsafe float godRayPulseAlpha
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 748); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 748); }
    }

    /// <summary>
    /// FloatProperty: godRayPulseTimer
    /// </summary>
    public unsafe float godRayPulseTimer
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 752); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 752); }
    }

    /// <summary>
    /// FloatProperty: godRayPulsePeriod
    /// </summary>
    public unsafe float godRayPulsePeriod
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 756); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 756); }
    }

    /// <summary>
    /// FloatProperty: godRayPulseAlphaMin
    /// </summary>
    public unsafe float godRayPulseAlphaMin
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 760); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 760); }
    }
}
