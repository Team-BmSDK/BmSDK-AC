#pragma warning disable CS0108
#pragma warning disable CS1591

namespace BmSDK.BmScript;

/// <summary>
/// Class: RCwGrappleGun<br/>
/// (size = 4948)
/// (flags = 8388658)
/// </summary>
public partial class RCwGrappleGun : BmSDK.BmGame.RCwGrappleGunBase, BmSDK.IGameObject
{
    static BmSDK.Class s_staticClass = null;
    public static BmSDK.Class StaticClass()
    {
        if (s_staticClass is null)
        {
            s_staticClass = StaticFindObjectChecked<Class>(null, null, "BmScript.RCwGrappleGun", false);
            s_staticClass.AddToRoot();
        }
        return s_staticClass;
    }

    /// <summary>
    /// Gets the class default object as RCwGrappleGun.
    /// </summary>
    public static RCwGrappleGun DefaultObject => (RCwGrappleGun)StaticClass().DefaultObject;

    internal RCwGrappleGun() { }

    /// <summary>
    /// Constructs a new RCwGrappleGun
    /// </summary>
    public RCwGrappleGun(System.Numerics.Vector3 Location = default, BmSDK.Rotator Rotation = default, BmSDK.Engine.Actor Template = null, BmSDK.GameObject Owner = null, BmSDK.GameObject Instigator = null, BmSDK.Engine.Level Level = null) { BmSDK.Framework.MarshalUtil.InitNewWrapper(this, () => BmSDK.Framework.Game.SpawnActorInternal(StaticClass(), default, Location, Rotation, Template, Owner, Instigator, Level)); }

    /// <summary>
    /// Constructs a new wrapper instance from the given object pointer.
    /// </summary>
    protected RCwGrappleGun(nint ptr) : base(ptr) { }

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Framework.IScriptComponent)"/>
    public void AttachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => ((GameObject)this).AttachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.AttachScriptComponent(Type)"/>
    public TComponent AttachScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>, new()
        => (TComponent)((GameObject)this).AttachScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.HasScriptComponent(Framework.IScriptComponent)"/>
    public bool HasScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => ((GameObject)this).HasScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.HasScriptComponent(Type)"/>
    public bool HasScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => ((GameObject)this).HasScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponent(Type)"/>
    public TComponent GetScriptComponent<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => (TComponent)((GameObject)this).GetScriptComponent(typeof(TComponent));

    /// <inheritdoc cref="GameObject.GetScriptComponents(Type)"/>
    public System.Collections.Generic.IReadOnlyList<TComponent> GetScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => ((GameObject)this).GetScriptComponents(typeof(TComponent)).Cast<TComponent>().ToList();

    /// <inheritdoc cref="GameObject.DetachScriptComponent(Framework.IScriptComponent)"/>
    public void DetachScriptComponent<TComponent>(TComponent component)
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => ((GameObject)this).DetachScriptComponent((Framework.IScriptComponent)component);

    /// <inheritdoc cref="GameObject.DetachScriptComponents(Type)"/>
    public void DetachScriptComponents<TComponent>()
        where TComponent : class, Framework.IScriptComponent<RCwGrappleGun>
        => ((GameObject)this).DetachScriptComponents(typeof(TComponent));

    private static BmSDK.FName __name_CanAimGrapple;
    /// <summary>
    /// Function: CanAimGrapple
    /// </summary>
    public unsafe override bool CanAimGrapple()
    {
        if (__name_CanAimGrapple.Index == 0) __name_CanAimGrapple = new("CanAimGrapple");
        var funcManaged = this.FindFunction(__name_CanAimGrapple, false);
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_RecalculatePath;
    /// <summary>
    /// Function: RecalculatePath
    /// </summary>
    public unsafe virtual void RecalculatePath()
    {
        if (__fn_RecalculatePath?.IsValid != true) __fn_RecalculatePath = this.FindFunction("RecalculatePath", true);
        var funcManaged = __fn_RecalculatePath;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_IsWallClimbMove;
    /// <summary>
    /// Function: IsWallClimbMove
    /// </summary>
    public unsafe override bool IsWallClimbMove(BmSDK.BmGame.RSpecialMoveConfig Config)
    {
        if (__name_IsWallClimbMove.Index == 0) __name_IsWallClimbMove = new("IsWallClimbMove");
        var funcManaged = this.FindFunction(__name_IsWallClimbMove, false);
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Config, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 4);
    }

    private static BmSDK.FName __name_FindGrapplePointMultipleCones;
    /// <summary>
    /// Function: FindGrapplePointMultipleCones
    /// </summary>
    public unsafe override BmSDK.BmGame.RGrapplePoint FindGrapplePointMultipleCones(out BmSDK.TArray<BmSDK.BmGame.RGrappleGun.FGrappleConeDefinition> Cones, float MinAngle)
    {
        if (__name_FindGrapplePointMultipleCones.Index == 0) __name_FindGrapplePointMultipleCones = new("FindGrapplePointMultipleCones");
        var funcManaged = this.FindFunction(__name_FindGrapplePointMultipleCones, false);
        byte* paramsPtr = stackalloc byte[92];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinAngle, paramsPtr + 12);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Cones = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RGrappleGun.FGrappleConeDefinition>>(paramsPtr + 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmGame.RGrapplePoint>(paramsPtr + 16);
    }

    private static BmSDK.Function __fn_ModifyCone;
    /// <summary>
    /// Function: ModifyCone
    /// </summary>
    public unsafe virtual void ModifyCone(out BmSDK.TArray<BmSDK.BmGame.RGrappleGun.FGrappleConeDefinition> Cones, float MinAngle, System.Numerics.Vector3 CameraLocation, BmSDK.Rotator CameraRotation, System.Numerics.Vector3 PlayerLocation, bool bZoomed, float OverrideMaxDistance = default, BmSDK.FString Desc = default)
    {
        if (__fn_ModifyCone?.IsValid != true) __fn_ModifyCone = this.FindFunction("ModifyCone", true);
        var funcManaged = __fn_ModifyCone;
        byte* paramsPtr = stackalloc byte[76];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(MinAngle, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CameraLocation, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CameraRotation, paramsPtr + 28);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(PlayerLocation, paramsPtr + 40);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bZoomed, paramsPtr + 52);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OverrideMaxDistance, paramsPtr + 56);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(Desc, paramsPtr + 60);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        Cones = BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.TArray<BmSDK.BmGame.RGrappleGun.FGrappleConeDefinition>>(paramsPtr + 0);
        return;
    }

    private static BmSDK.Function __fn_ResetAutoSwing;
    /// <summary>
    /// Function: ResetAutoSwing
    /// </summary>
    public unsafe virtual void ResetAutoSwing()
    {
        if (__fn_ResetAutoSwing?.IsValid != true) __fn_ResetAutoSwing = this.FindFunction("ResetAutoSwing", true);
        var funcManaged = __fn_ResetAutoSwing;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_StartAutoSwing;
    /// <summary>
    /// Function: StartAutoSwing
    /// </summary>
    public unsafe virtual void StartAutoSwing(bool bTriggeredFromEdge = default)
    {
        if (__fn_StartAutoSwing?.IsValid != true) __fn_StartAutoSwing = this.FindFunction("StartAutoSwing", true);
        var funcManaged = __fn_StartAutoSwing;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bTriggeredFromEdge, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_ScriptTick;
    /// <summary>
    /// Function: ScriptTick
    /// </summary>
    public unsafe override void ScriptTick(float DeltaTime)
    {
        if (__name_ScriptTick.Index == 0) __name_ScriptTick = new("ScriptTick");
        var funcManaged = this.FindFunction(__name_ScriptTick, false);
        byte* paramsPtr = stackalloc byte[12];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(DeltaTime, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_DrawClimbRoute;
    /// <summary>
    /// Function: DrawClimbRoute
    /// </summary>
    public unsafe override void DrawClimbRoute(bool bPersistent = default)
    {
        if (__name_DrawClimbRoute.Index == 0) __name_DrawClimbRoute = new("DrawClimbRoute");
        var funcManaged = this.FindFunction(__name_DrawClimbRoute, false);
        byte* paramsPtr = stackalloc byte[344];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bPersistent, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_CheckForSwingEdge;
    /// <summary>
    /// Function: CheckForSwingEdge
    /// </summary>
    public unsafe virtual void CheckForSwingEdge()
    {
        if (__fn_CheckForSwingEdge?.IsValid != true) __fn_CheckForSwingEdge = this.FindFunction("CheckForSwingEdge", true);
        var funcManaged = __fn_CheckForSwingEdge;
        byte* paramsPtr = stackalloc byte[196];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DrawDebugInfo;
    /// <summary>
    /// Function: DrawDebugInfo
    /// </summary>
    public unsafe virtual void DrawDebugInfo()
    {
        if (__fn_DrawDebugInfo?.IsValid != true) __fn_DrawDebugInfo = this.FindFunction("DrawDebugInfo", true);
        var funcManaged = __fn_DrawDebugInfo;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_ClearDebugInfo;
    /// <summary>
    /// Function: ClearDebugInfo
    /// </summary>
    public unsafe virtual void ClearDebugInfo()
    {
        if (__fn_ClearDebugInfo?.IsValid != true) __fn_ClearDebugInfo = this.FindFunction("ClearDebugInfo", true);
        var funcManaged = __fn_ClearDebugInfo;
        byte* paramsPtr = stackalloc byte[0];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_DumpTargetInfo;
    /// <summary>
    /// Function: DumpTargetInfo
    /// </summary>
    public unsafe virtual void DumpTargetInfo()
    {
        if (__fn_DumpTargetInfo?.IsValid != true) __fn_DumpTargetInfo = this.FindFunction("DumpTargetInfo", true);
        var funcManaged = __fn_DumpTargetInfo;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.FName __name_GetIdealSwingParameters;
    /// <summary>
    /// Function: GetIdealSwingParameters
    /// </summary>
    public unsafe override void GetIdealSwingParameters(System.Numerics.Vector3 StartLocation, System.Numerics.Vector3 EndLocation, System.Numerics.Vector3 WallLocation, out float IdealSwingTime, out float IdealSwingLength)
    {
        if (__name_GetIdealSwingParameters.Index == 0) __name_GetIdealSwingParameters = new("GetIdealSwingParameters");
        var funcManaged = this.FindFunction(__name_GetIdealSwingParameters, false);
        byte* paramsPtr = stackalloc byte[48];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndLocation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WallLocation, paramsPtr + 24);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        IdealSwingTime = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 36);
        IdealSwingLength = BmSDK.Framework.MarshalUtil.ToManaged<float>(paramsPtr + 40);
        return;
    }

    private static BmSDK.Function __fn_GetAerialWhipConfig;
    /// <summary>
    /// Function: GetAerialWhipConfig
    /// </summary>
    public unsafe virtual BmSDK.BmScript.RSpecialMoveConfig_CwAerialWhipPounce GetAerialWhipConfig(System.Numerics.Vector3 StartLocation, System.Numerics.Vector3 EndLocation, System.Numerics.Vector3 WallLocation, BmSDK.BmGame.RPawnPlayerCatwomanBase.ESwingDirection SwingDirection = default, bool bGetSafeMove = default)
    {
        if (__fn_GetAerialWhipConfig?.IsValid != true) __fn_GetAerialWhipConfig = this.FindFunction("GetAerialWhipConfig", true);
        var funcManaged = __fn_GetAerialWhipConfig;
        byte* paramsPtr = stackalloc byte[72];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(StartLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(EndLocation, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(WallLocation, paramsPtr + 24);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(SwingDirection, paramsPtr + 36);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bGetSafeMove, paramsPtr + 40);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<BmSDK.BmScript.RSpecialMoveConfig_CwAerialWhipPounce>(paramsPtr + 44);
    }

    private static BmSDK.Function __fn_TriggerAerialWhipPounce;
    /// <summary>
    /// Function: TriggerAerialWhipPounce
    /// </summary>
    public unsafe virtual bool TriggerAerialWhipPounce()
    {
        if (__fn_TriggerAerialWhipPounce?.IsValid != true) __fn_TriggerAerialWhipPounce = this.FindFunction("TriggerAerialWhipPounce", true);
        var funcManaged = __fn_TriggerAerialWhipPounce;
        byte* paramsPtr = stackalloc byte[132];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.Function __fn_TriggerAerialAutoWhipPounce;
    /// <summary>
    /// Function: TriggerAerialAutoWhipPounce
    /// </summary>
    public unsafe virtual bool TriggerAerialAutoWhipPounce()
    {
        if (__fn_TriggerAerialAutoWhipPounce?.IsValid != true) __fn_TriggerAerialAutoWhipPounce = this.FindFunction("TriggerAerialAutoWhipPounce", true);
        var funcManaged = __fn_TriggerAerialAutoWhipPounce;
        byte* paramsPtr = stackalloc byte[16];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_StartWallClimbCamera;
    /// <summary>
    /// Function: StartWallClimbCamera
    /// </summary>
    public unsafe override void StartWallClimbCamera(System.Numerics.Vector3 CurrentLandLocation, int FirstClimbPointIndex = default, bool bEstimatedLandPoint = default, bool bFromSwing = default)
    {
        if (__name_StartWallClimbCamera.Index == 0) __name_StartWallClimbCamera = new("StartWallClimbCamera");
        var funcManaged = this.FindFunction(__name_StartWallClimbCamera, false);
        byte* paramsPtr = stackalloc byte[24];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(CurrentLandLocation, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(FirstClimbPointIndex, paramsPtr + 12);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bEstimatedLandPoint, paramsPtr + 16);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bFromSwing, paramsPtr + 20);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerClawClimb;
    /// <summary>
    /// Function: TriggerClawClimb
    /// </summary>
    public unsafe virtual void TriggerClawClimb(bool bForceClawClimb)
    {
        if (__fn_TriggerClawClimb?.IsValid != true) __fn_TriggerClawClimb = this.FindFunction("TriggerClawClimb", true);
        var funcManaged = __fn_TriggerClawClimb;
        byte* paramsPtr = stackalloc byte[4];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceClawClimb, paramsPtr + 0);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TriggerPounce;
    /// <summary>
    /// Function: TriggerPounce
    /// </summary>
    public unsafe virtual void TriggerPounce()
    {
        if (__fn_TriggerPounce?.IsValid != true) __fn_TriggerPounce = this.FindFunction("TriggerPounce", true);
        var funcManaged = __fn_TriggerPounce;
        byte* paramsPtr = stackalloc byte[116];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return;
    }

    private static BmSDK.Function __fn_TryAerialSwingMove;
    /// <summary>
    /// Function: TryAerialSwingMove
    /// </summary>
    public unsafe virtual bool TryAerialSwingMove()
    {
        if (__fn_TryAerialSwingMove?.IsValid != true) __fn_TryAerialSwingMove = this.FindFunction("TryAerialSwingMove", true);
        var funcManaged = __fn_TryAerialSwingMove;
        byte* paramsPtr = stackalloc byte[8];
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 0);
    }

    private static BmSDK.FName __name_Grapple;
    /// <summary>
    /// Function: Grapple
    /// </summary>
    public unsafe override bool Grapple(BmSDK.BmGame.RSpecialMoveConfig OverrideGrappleMove = default, bool bForceSucced = default)
    {
        if (__name_Grapple.Index == 0) __name_Grapple = new("Grapple");
        var funcManaged = this.FindFunction(__name_Grapple, false);
        byte* paramsPtr = stackalloc byte[1180];
        BmSDK.Framework.MarshalUtil.ToUnmanaged(OverrideGrappleMove, paramsPtr + 0);
        BmSDK.Framework.MarshalUtil.ToUnmanaged(bForceSucced, paramsPtr + 4);
        BmSDK.Framework.GameFunctions.ProcessEvent(Ptr, funcManaged.Ptr, (nint)paramsPtr, 0);
        return BmSDK.Framework.MarshalUtil.ToManaged<bool>(paramsPtr + 8);
    }

    /// <summary>
    /// IntProperty: FrameCount
    /// </summary>
    public unsafe int FrameCount
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4916); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4916); }
    }

    /// <summary>
    /// StructProperty: DirectPounceDetectShift
    /// </summary>
    public unsafe ref System.Numerics.Vector3 DirectPounceDetectShift
        => ref BmSDK.Framework.MarshalUtil.AsRef<System.Numerics.Vector3>(Ptr + 4920);

    /// <summary>
    /// BoolProperty: bDebugDirectPounceFeatureDetection
    /// </summary>
    public unsafe bool bDebugDirectPounceFeatureDetection
    {
        get { return (BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4932) & 1) != 0; }
        set { var currentMask = BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4932); var newMask = value ? (currentMask | 1) : (currentMask & ~1); BmSDK.Framework.MarshalUtil.ToUnmanaged<int>(newMask, Ptr + 4932); }
    }

    /// <summary>
    /// FloatProperty: ShortJumpOffPitchDown
    /// </summary>
    public unsafe float ShortJumpOffPitchDown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4936); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4936); }
    }

    /// <summary>
    /// FloatProperty: ShortJumpOffRelativePitchDown
    /// </summary>
    public unsafe float ShortJumpOffRelativePitchDown
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<float>(Ptr + 4940); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4940); }
    }

    /// <summary>
    /// IntProperty: MaximumClimb
    /// </summary>
    public unsafe int MaximumClimb
    {
        get { return BmSDK.Framework.MarshalUtil.ToManaged<int>(Ptr + 4944); }
        set { BmSDK.Framework.MarshalUtil.ToUnmanaged(value, Ptr + 4944); }
    }
}
